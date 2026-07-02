FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src

COPY FunSelector/FunSelector.csproj FunSelector/
RUN dotnet restore FunSelector/FunSelector.csproj -a $TARGETARCH

COPY . .
RUN dotnet publish FunSelector/FunSelector.csproj -c Release -a $TARGETARCH --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "FunSelector.dll"]
