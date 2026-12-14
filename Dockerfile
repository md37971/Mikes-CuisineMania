FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RestaurantProjectBalzor/RestaurantProjectBalzor.csproj", "RestaurantProjectBalzor/"]
RUN dotnet restore "RestaurantProjectBalzor/RestaurantProjectBalzor.csproj"
COPY . .
RUN dotnet publish "RestaurantProjectBalzor/RestaurantProjectBalzor.csproj" -c Release -o /app/publish --no-restore

FROM nginx:1.30.9-alpine AS final
COPY nginx-clean.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80
