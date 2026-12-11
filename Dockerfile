FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SmartQueue.Api/SmartQueue.Api.csproj", "SmartQueue.Api/"]
COPY ["SmartQueue.Application/SmartQueue.Application.csproj", "SmartQueue.Application/"]
COPY ["SmartQueue.Domain/SmartQueue.Domain.csproj", "SmartQueue.Domain/"]
COPY ["SmartQueue.Infrastructure/SmartQueue.Infrastructure.csproj", "SmartQueue.Infrastructure/"]
RUN dotnet restore "SmartQueue.Api/SmartQueue.Api.csproj"

COPY . .
WORKDIR "/src/SmartQueue.Api"
RUN dotnet publish "SmartQueue.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartQueue.Api.dll"]