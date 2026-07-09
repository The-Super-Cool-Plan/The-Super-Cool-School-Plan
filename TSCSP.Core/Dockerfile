# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
USER $APP_UID
WORKDIR /app

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS build
ARG BUILD_CONFIGURATION=Release
RUN apt-get update && apt-get upgrade -y \
	&& apt install -y \
	dos2unix\
	python3\
	dotnet-sdk-10.0
WORKDIR /src
COPY ["TSCSP.Core/TSCSP.Core.csproj", "TSCSP.Core/"]
COPY ["src/**/*.csproj", "**/"]
COPY ["ContextCollector/ContextCollector.csproj", "ContextCollector/"]
RUN dotnet restore "./TSCSP.Core/TSCSP.Core.csproj"
COPY . .
WORKDIR "/src/TSCSP.Core"
RUN dotnet build "./TSCSP.Core.csproj" -c $BUILD_CONFIGURATION -o /app/build

#FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
#ARG BUILD_CONFIGURATION=Release
#WORKDIR /src
#
### Copy the entire solution
##COPY . .
#
## Copy ONLY the project folder
#COPY TSCSP.Core/ ./TSCSP.Core/
#
## Restore using the correct path
#RUN dotnet restore "TSCSP.Core/TSCSP.Core.csproj"
#
## Build using the correct path
#RUN dotnet build "TSCSP.Core/TSCSP.Core.csproj" -c $BUILD_CONFIGURATION -o /app/build


## This stage is used to publish the service project to be copied to the final stage
#FROM build AS publish
#ARG BUILD_CONFIGURATION=Release
#RUN dotnet publish "./TSCSP.Core.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TSCSP.Core.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "TSCSP.Core.dll"]
