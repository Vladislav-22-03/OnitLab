FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Onit lab2/Onit lab2.csproj", "Onit lab2/"]
RUN dotnet restore "Onit lab2/Onit lab2.csproj"

COPY . .
WORKDIR "/src/Onit lab2"
RUN dotnet build "Onit lab2.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Onit lab2.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Onit lab2.dll"]