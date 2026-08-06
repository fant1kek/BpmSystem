# Шаг 1: Сборка Angular приложения
FROM node:20 AS build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build -- --configuration=production

# Шаг 2: Раздача через Nginx
FROM nginx:alpine
COPY --from=build /app/dist/bpm-system-client/browser /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
