# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["EnhanzerAPI.csproj", "./"]
RUN dotnet restore "EnhanzerAPI.csproj"

COPY . .
RUN dotnet build "EnhanzerAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EnhanzerAPI.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnhanzerAPI.dll"]
