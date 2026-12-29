FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dependencies
WORKDIR /app
COPY . .
RUN ["dotnet", "restore", "./ASPNet_Get_API.csproj"]

FROM dependencies AS build
RUN ["dotnet", "build", "./ASPNet_Get_API.csproj", "--configuration", "Release", "--no-restore"]