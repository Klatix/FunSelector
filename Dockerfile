FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src

COPY NatanielHub/NatanielHub.csproj NatanielHub/
RUN dotnet restore NatanielHub/NatanielHub.csproj -a $TARGETARCH

COPY . .
RUN dotnet publish NatanielHub/NatanielHub.csproj -c Release -a $TARGETARCH --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "NatanielHub.dll"]
