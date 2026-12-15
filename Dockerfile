# Bygger React-appen och .NET-API:t till en enda app.

# 1. Bygg React
FROM node:24-alpine AS frontend
WORKDIR /frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# 2. Bygg .NET-API:t
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY PolestarArenden.slnx dotnet-tools.json ./
COPY src/ src/
RUN dotnet publish src/PolestarArenden.Api/PolestarArenden.Api.csproj -c Release -o /app

# 3. Kör appen
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend /app ./
COPY --from=frontend /frontend/dist ./wwwroot
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "PolestarArenden.Api.dll"]
