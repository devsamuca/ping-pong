FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /App

COPY PingPong.slnx .
COPY PingPong.Api/ PingPong.Api/
COPY PingPong.Test/ PingPong.Test/

RUN dotnet test PingPong.Test -c Release

RUN dotnet publish -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /App
COPY --from=build /App/out .
ENTRYPOINT ["dotnet", "PingPong.Api.dll"]