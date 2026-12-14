FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RestaurantProjectBalzor.csproj", "./"]
RUN dotnet restore "RestaurantProjectBalzor.csproj"
COPY . .
RUN dotnet publish "RestaurantProjectBalzor.csproj" -c Release -o /app/publish

FROM nginx:1.30.9-alpine AS final
WORKDIR /usr/share/nginx/html
COPY nginx-clean.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot .
EXPOSE 80