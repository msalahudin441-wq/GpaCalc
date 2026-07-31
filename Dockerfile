# Use official .NET 10 SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["PractiseWebsite.csproj", "./"]
RUN dotnet restore "PractiseWebsite.csproj"

# Copy everything else and build release
COPY . .
RUN dotnet publish "PractiseWebsite.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Generate final runtime image with .NET 10 ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PractiseWebsite.dll"]