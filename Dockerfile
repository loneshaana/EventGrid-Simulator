FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/EventGrid.Simulator.Web/EventGrid.Simulator.Web.csproj", "EventGrid.Simulator.Web/"]
COPY ["src/EventGrid.Simulator.Core/EventGrid.Simulator.Core.csproj", "EventGrid.Simulator.Core/"]
COPY ["src/EventGrid.Simulator.Storage/EventGrid.Simulator.Storage.csproj", "EventGrid.Simulator.Storage/"]

# Restore dependencies
RUN dotnet restore "EventGrid.Simulator.Web/EventGrid.Simulator.Web.csproj"

# Copy source code
COPY src/ .

# Build
RUN dotnet build "EventGrid.Simulator.Web/EventGrid.Simulator.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EventGrid.Simulator.Web/EventGrid.Simulator.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EventGrid.Simulator.Web.dll"]
