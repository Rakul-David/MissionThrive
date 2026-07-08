# syntax=docker/dockerfile:1
# Build context: the `frontend/` directory.

# ---------- Build stage ----------
FROM node:22-alpine AS build
WORKDIR /app

# Install dependencies from the lockfile first for better layer caching.
COPY package.json package-lock.json ./
RUN npm ci

# Build the production Angular bundle.
COPY . .
RUN npm run build

# ---------- Runtime stage ----------
FROM nginx:1.27-alpine AS final

# SPA + reverse-proxy configuration.
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Angular's application builder emits to dist/<project>/browser.
COPY --from=build /app/dist/arise-portal/browser /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -qO- http://localhost/ >/dev/null 2>&1 || exit 1

CMD ["nginx", "-g", "daemon off;"]
