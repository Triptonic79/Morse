FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Morse.Core/Morse.Core.csproj Morse.Core/
COPY Morse.Core.Business/Morse.Core.Business.csproj Morse.Core.Business/
COPY Morse.Business/Morse.Business.csproj Morse.Business/
COPY Morse.Infrastructure/Morse.Infrastructure.csproj Morse.Infrastructure/
COPY Morse.Api/Morse.Api.csproj Morse.Api/
COPY Morse.Sync/Morse.Sync.csproj Morse.Sync/

RUN dotnet restore Morse.Sync/Morse.Sync.csproj

COPY . .
RUN dotnet publish Morse.Sync/Morse.Sync.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Morse.Sync.dll"]
