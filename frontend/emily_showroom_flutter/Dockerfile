FROM ghcr.io/cirruslabs/flutter:3.41.4 AS build
WORKDIR /app

ARG APP_ENV=prod
ARG API_BASE_URL=/api
ARG SHOW_DEMO_CREDENTIALS=false
ARG DEMO_ADMIN_EMAIL=admin@emilyshowroom.com
ARG DEMO_ADMIN_PASSWORD=Admin123!
ARG DEMO_CUSTOMER_EMAIL=lucia@client.com
ARG DEMO_CUSTOMER_PASSWORD=Client123!

COPY pubspec.yaml pubspec.lock ./
RUN flutter config --enable-web
RUN flutter pub get

COPY . .
RUN flutter build web --release \
    --dart-define=APP_ENV=${APP_ENV} \
    --dart-define=API_BASE_URL=${API_BASE_URL} \
    --dart-define=SHOW_DEMO_CREDENTIALS=${SHOW_DEMO_CREDENTIALS} \
    --dart-define=DEMO_ADMIN_EMAIL=${DEMO_ADMIN_EMAIL} \
    --dart-define=DEMO_ADMIN_PASSWORD=${DEMO_ADMIN_PASSWORD} \
    --dart-define=DEMO_CUSTOMER_EMAIL=${DEMO_CUSTOMER_EMAIL} \
    --dart-define=DEMO_CUSTOMER_PASSWORD=${DEMO_CUSTOMER_PASSWORD}

FROM nginx:1.27-alpine AS final
COPY nginx/default.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/build/web /usr/share/nginx/html

EXPOSE 80
