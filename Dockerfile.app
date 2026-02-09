FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

USER $APP_UID
WORKDIR /app
EXPOSE 8080

# create version file
ARG GIT_COMMIT=unknown
ARG GIT_TAG=unknown
ARG TIMESTAMP=0001-01-01
ENV RELEASE_FILE_PATH=/app/release.txt
RUN echo $GIT_COMMIT,$GIT_TAG,$TIMESTAMP > $RELEASE_FILE_PATH

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["App/App.csproj", "App/"]
COPY ["Management/Management.csproj", "Management/"]
COPY ["Persistence/Persistence.csproj", "Persistence/"]
COPY ["Client/Client.csproj", "Client/"]
COPY ["Core/Core.csproj", "Core/"]

RUN dotnet restore -a $TARGETARCH "App/App.csproj"

COPY App/ App/
COPY Management/ Management/
COPY Persistence/ Persistence/
COPY Client/ Client/
COPY Core/ Core/

WORKDIR "/src/App"
RUN dotnet build "App.csproj" -a $TARGETARCH -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG TARGETARCH
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "App.csproj" -a $TARGETARCH -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
RUN ls -la /app

ENTRYPOINT ["dotnet", "App.dll"]
