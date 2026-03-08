#FROM mcr.microsoft.com/dotnet/core/aspnet:2.2-stretch-slim
#
#WORKDIR /app
#COPY . .
#
#ENTRYPOINT ["dotnet", "Template.Web.Host.dll"]


# Stage 1 - Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# نسخ ملفات المشاريع فقط
COPY aspnet-core/src/Template.Web.Host/Template.Web.Host.csproj aspnet-core/src/Template.Web.Host/
COPY aspnet-core/src/Template.Web.Core/Template.Web.Core.csproj aspnet-core/src/Template.Web.Core/
COPY aspnet-core/src/Template.Application/Template.Application.csproj aspnet-core/src/Template.Application/
COPY aspnet-core/src/Template.Core/Template.Core.csproj aspnet-core/src/Template.Core/
COPY aspnet-core/src/Template.EntityFrameworkCore/Template.EntityFrameworkCore.csproj aspnet-core/src/Template.EntityFrameworkCore/
COPY aspnet-core/nuget.config aspnet-core/nuget.config
COPY packages packages

# Restore
RUN dotnet restore aspnet-core/src/Template.Web.Host/Template.Web.Host.csproj

# نسخ باقي الملفات بعد restore
COPY . .

WORKDIR /app/aspnet-core/src/Template.Web.Host
RUN dotnet publish -c Release -o /app/publish

# Stage 2 - Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "Template.Web.Host.dll"]

