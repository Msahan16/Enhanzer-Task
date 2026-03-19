# Build stage
FROM node:22-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .
RUN npm run build

# Production stage
FROM node:22-alpine
WORKDIR /app

# Install serve to serve the static files
RUN npm install -g serve

COPY --from=build /app/dist ./dist

EXPOSE 4200

CMD ["serve", "-s", "dist/enhanzer-ui", "-l", "4200"]
