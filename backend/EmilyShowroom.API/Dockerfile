FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY EmilyShowroom.sln ./
COPY backend/EmilyShowroom.API/EmilyShowroom.API.csproj backend/EmilyShowroom.API/
COPY backend/EmilyShowroom.Application/EmilyShowroom.Application.csproj backend/EmilyShowroom.Application/
COPY backend/EmilyShowroom.Domain/EmilyShowroom.Domain.csproj backend/EmilyShowroom.Domain/
COPY backend/EmilyShowroom.Infrastructure/EmilyShowroom.Infrastructure.csproj backend/EmilyShowroom.Infrastructure/

RUN dotnet restore EmilyShowroom.sln

COPY . .
RUN dotnet publish backend/EmilyShowroom.API/EmilyShowroom.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

RUN apt-get update \
	&& apt-get install -y --no-install-recommends curl \
	&& rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "EmilyShowroom.API.dll"]