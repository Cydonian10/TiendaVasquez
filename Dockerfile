# syntax=docker/dockerfile:1
FROM node:24-bookworm-slim AS assets
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci
COPY Styles/ ./Styles/
COPY Presentation/ ./Presentation/
COPY wwwroot/ ./wwwroot/
RUN npm run css:build && npm run tienda:build && npm run dashboard:build

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS publish
WORKDIR /src
COPY TiendaVasquez.csproj ./
RUN dotnet restore
COPY . .
COPY --from=assets /src/wwwroot/ ./wwwroot/
RUN dotnet publish --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -m 0700 -o app -g app /home/app/.aspnet/DataProtection-Keys
WORKDIR /app
COPY --from=publish /app/publish/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "TiendaVasquez.dll"]
