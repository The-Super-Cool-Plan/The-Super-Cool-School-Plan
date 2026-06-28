FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
EXPOSE 8082
EXPOSE 8083

ENV ASPNETCORE_URLS=http://+:8080

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["TSCSP.Core/TSCSP.Core.csproj", "TSCSP.Core/"]
RUN dotnet restore "TSCSP.Core/TSCSP.Core.csproj"
COPY . .
WORKDIR "/src/TSCSP.Core"
RUN dotnet build "TSCSP.Core.csproj" -c $configuration -o /app/build

FROM build AS publish
RUN addgroup -S appgroup \
	&& adduser -S appuser -G appgroup
ARG configuration=Release
RUN dotnet publish "TSCSP.Core.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
COPY --from=publish /etc/passwd /etc/passwd
USER appuser
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TSCSP.Core.dll"]
