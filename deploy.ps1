param(
    [string]$PortainerUrl = "http://192.168.0.200:9000",
    [int]$EndpointId = 3,
    [string]$StackName = "funselector",
    [string]$ApiKey = $env:PORTAINER_API_KEY,
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

if (-not $ApiKey) {
    Write-Host "Missing Portainer API key." -ForegroundColor Red
    Write-Host "Create one in Portainer: My account -> Access tokens -> Add access token,"
    Write-Host "then either run:  `$env:PORTAINER_API_KEY = 'ptr_...' ; .\deploy.ps1"
    Write-Host "or persist it:    setx PORTAINER_API_KEY `"ptr_...`"  (new terminal required)"
    exit 1
}

$headers = @{ "X-API-Key" = $ApiKey }
$tar = Join-Path $PSScriptRoot "funselector.tar"

function Show-ApiError {
    param($ErrorRecord)
    $response = $ErrorRecord.Exception.Response
    if ($response) {
        try {
            $reader = New-Object IO.StreamReader($response.GetResponseStream())
            Write-Host "Portainer response: $($reader.ReadToEnd())" -ForegroundColor Red
        } catch {}
    }
}

if (-not $SkipBuild) {
    Write-Host "[1/4] Building linux/arm64 image..." -ForegroundColor Cyan
    docker buildx build --platform linux/arm64 -t funselector:latest --output "type=docker,dest=$tar" $PSScriptRoot
    if ($LASTEXITCODE -ne 0) { throw "Docker build failed." }
} else {
    Write-Host "[1/4] Skipping build, using existing $tar" -ForegroundColor Yellow
    if (-not (Test-Path $tar)) { throw "$tar not found - run without -SkipBuild first." }
}

Write-Host "[2/4] Uploading image to Portainer ($PortainerUrl)..." -ForegroundColor Cyan
try {
    Invoke-RestMethod -Method Post -Uri "$PortainerUrl/api/endpoints/$EndpointId/docker/images/load" `
        -Headers $headers -InFile $tar -ContentType "application/x-tar" | Out-Null
} catch {
    Show-ApiError $_
    throw
}

Write-Host "[3/4] Redeploying stack '$StackName'..." -ForegroundColor Cyan
$compose = [IO.File]::ReadAllText((Join-Path $PSScriptRoot "docker-compose.yml"))
try {
    $stacks = Invoke-RestMethod -Method Get -Uri "$PortainerUrl/api/stacks" -Headers $headers
    $stack = $stacks | Where-Object { $_.Name -eq $StackName -and $_.EndpointId -eq $EndpointId }

    if ($null -eq $stack) {
        $body = @{ name = $StackName; stackFileContent = $compose; env = @() } | ConvertTo-Json
        Invoke-RestMethod -Method Post -Uri "$PortainerUrl/api/stacks/create/standalone/string?endpointId=$EndpointId" `
            -Headers $headers -Body $body -ContentType "application/json" | Out-Null
        Write-Host "Stack created."
    } else {
        $body = @{ stackFileContent = $compose; env = @(); prune = $false; pullImage = $false } | ConvertTo-Json
        Invoke-RestMethod -Method Put -Uri "$PortainerUrl/api/stacks/$($stack.Id)?endpointId=$EndpointId" `
            -Headers $headers -Body $body -ContentType "application/json" | Out-Null
        Write-Host "Stack updated."
    }
} catch {
    Show-ApiError $_
    throw
}

Write-Host "[4/4] Pruning dangling images on the Pi..." -ForegroundColor Cyan
try {
    $filters = [uri]::EscapeDataString('{"dangling":["true"]}')
    Invoke-RestMethod -Method Post -Uri "$PortainerUrl/api/endpoints/$EndpointId/docker/images/prune?filters=$filters" `
        -Headers $headers | Out-Null
} catch {
    Write-Host "Prune failed (non-fatal), continuing." -ForegroundColor Yellow
}

Write-Host "Done! App: http://192.168.0.200:8080" -ForegroundColor Green
