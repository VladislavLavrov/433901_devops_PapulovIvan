
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore "Calculator14.csproj"

RUN dotnet publish "Calculator14.csproj" -c Release -o /app/publish

FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5014

ENV ASPNETCORE_URLS=http://+:5014

ENTRYPOINT ["dotnet", "Calculator14.dll"]
