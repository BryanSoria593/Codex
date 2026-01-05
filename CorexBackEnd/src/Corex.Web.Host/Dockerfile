FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/Corex.Web.Host/Corex.Web.Host.csproj", "src/Corex.Web.Host/"]
COPY ["src/Corex.Web.Core/Corex.Web.Core.csproj", "src/Corex.Web.Core/"]
COPY ["src/Corex.Application/Corex.Application.csproj", "src/Corex.Application/"]
COPY ["src/Corex.Core/Corex.Core.csproj", "src/Corex.Core/"]
COPY ["src/Corex.EntityFrameworkCore/Corex.EntityFrameworkCore.csproj", "src/Corex.EntityFrameworkCore/"]
WORKDIR "/src/src/Corex.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/Corex.Web.Host", "src/Corex.Web.Host"]
COPY ["src/Corex.Web.Core", "src/Corex.Web.Core"]
COPY ["src/Corex.Application", "src/Corex.Application"]
COPY ["src/Corex.Core", "src/Corex.Core"]
COPY ["src/Corex.EntityFrameworkCore", "src/Corex.EntityFrameworkCore"]
WORKDIR "/src/src/Corex.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "Corex.Web.Host.dll"]
