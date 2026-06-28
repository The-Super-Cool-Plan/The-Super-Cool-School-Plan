# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# syntax=docker/dockerfile:1.4
#RUN --mount=type=secret,id=_env,dst=/tmp/env \
	#export $(cat /tmp/env | xargs) && \
	#echo "APP_UID=$APP_UID" && \
	#echo "APP_GID=$APP_GID" && \
	#groupadd -g $APP_GID appgroup && \
	#useradd -u $APP_UID -g appgroup -s /bin/bash -m appuser

# This stage is used to build the service project
#FROM mcr.microsoft.com/dotnet/sdk:10.0 AS with-node
#RUN apt-get update
#RUN apt-get install curl
#RUN curl -sL https://deb.nodesource.com/setup_20.x | bash
#RUN apt-get -y install nodejs

# This stage is used to build the service project
FROM with-node AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["The-Super-Cool-School-Plan.Server/The-Super-Cool-School-Plan.Server.csproj", "The-Super-Cool-School-Plan.Server/"]
#COPY ["the-super-cool-school-plan.client/the-super-cool-school-plan.client.esproj", "the-super-cool-school-plan.client/"]
RUN dotnet restore "./The-Super-Cool-School-Plan.Server/The-Super-Cool-School-Plan.Server.csproj"
COPY . .
WORKDIR "/src/The-Super-Cool-School-Plan.Server"
RUN dotnet build "./The-Super-Cool-School-Plan.Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
RUN addgroup -S appgroup \
	&& adduser -S appuser -G appgroup
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./The-Super-Cool-School-Plan.Server.csproj" \
-c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
COPY --from=publish /etc/passwd /etc/passwd
USER appuser
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "The-Super-Cool-School-Plan.Server.dll"]


