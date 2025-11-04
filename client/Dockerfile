# Steg 1: Bygge-steget
FROM node:25-alpine3.21 AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci
# Run npm audit to fail the build if there are vulnerabilities at or above 'moderate'.
# This surfaces dependency security issues early in CI/build.
RUN npm audit --audit-level=moderate
COPY . .
RUN npm run build

# ---

# Steg 2: Server-steget
# Bruk Nginx til å servere de statiske filene
FROM nginx:1.29.3-alpine
# Update base packages and install only minimal runtime packages (ensure patched packages).
# Adding ca-certificates ensures https works for downstream calls while keeping
# the final image small and minimizing package surface.
RUN apk update && apk upgrade --no-cache && \
	apk add --no-cache ca-certificates && \
	rm -rf /var/cache/apk/*
COPY --from=build /app/dist /usr/share/nginx/html

# Denne konfigurasjonen håndterer React Router (SPA)
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80