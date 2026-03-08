FROM mcr.microsoft.com/dotnet/sdk:5.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /source
COPY ["aspnet-core/src/Template.Web.Host", "aspnet-core/src/Template.Web.Host"]
COPY ["aspnet-core/src/Template.Web.Core", "aspnet-core/src/Template.Web.Core"]
COPY ["aspnet-core/src/Template.Application", "aspnet-core/src/Template.Application"]
COPY ["aspnet-core/src/Template.Core", "aspnet-core/src/Template.Core"]
COPY ["aspnet-core/src/Template.EntityFrameworkCore", "aspnet-core/src/Template.EntityFrameworkCore"]
COPY ["aspnet-core/src/Template.EntityFrameworkCore", "aspnet-core/src/Template.EntityFrameworkCore"]
COPY ["aspnet-core/nuget.config", "aspnet-core/src/nuget.config"]
COPY ["packages", "packages"]

# RUN dotnet tool install --global dotnet-ef
# RUN export PATH="$PATH:/root/.dotnet/tools"
# RUN dotnet ef database update

WORKDIR "/source/aspnet-core/src/Template.Web.Host"
RUN dotnet restore

FROM build AS publish
WORKDIR "/source/aspnet-core/src/Template.Web.Host"
RUN dotnet publish "Template.Web.Host.csproj" -c Release -o /app/publish


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet" ,"Tracking.Web.Host.dll", "--launch-profile", "Docker", "--environment=Staging"]
 
