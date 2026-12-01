FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SmartParkingApi/SmartParkingApi.csproj SmartParkingApi/
RUN dotnet restore SmartParkingApi/SmartParkingApi.csproj
COPY SmartParkingApi/ SmartParkingApi/
RUN dotnet publish SmartParkingApi/SmartParkingApi.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "SmartParkingApi.dll"]
