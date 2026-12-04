FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Lw6.AgeService/Lw6.AgeService.csproj Lw6.AgeService/
COPY Lw6.AgeServiceApi/Lw6.AgeServiceApi.csproj Lw6.AgeServiceApi/
RUN dotnet restore Lw6.AgeServiceApi/Lw6.AgeServiceApi.csproj
COPY Lw6.AgeService/ Lw6.AgeService/
COPY Lw6.AgeServiceApi/ Lw6.AgeServiceApi/
RUN dotnet publish Lw6.AgeServiceApi/Lw6.AgeServiceApi.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "Lw6.AgeServiceApi.dll"]
