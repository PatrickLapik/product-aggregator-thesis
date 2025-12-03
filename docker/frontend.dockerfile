FROM node:24-alpine

WORKDIR /frontend

COPY frontend/package*.json ./

RUN npm i

COPY frontend/ ./
