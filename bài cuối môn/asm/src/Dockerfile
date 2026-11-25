# Multi-stage Dockerfile cho ứng dụng Quản lý cửa hàng quần áo (.NET 8)
# STAGE 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj và restore dependencies
COPY QLCuaHangQuanAo.sln ./
COPY QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj QLCuaHangQuanAo.Web/
COPY QLCuaHangQuanAo.DAL/QLCuaHangQuanAo.DAL.csproj QLCuaHangQuanAo.DAL/
COPY QLCuaHangQuanAo.Models/QLCuaHangQuanAo.Models.csproj QLCuaHangQuanAo.Models/
COPY QLCuaHangQuanAo.Tests/QLCuaHangQuanAo.Tests.csproj QLCuaHangQuanAo.Tests/

RUN dotnet restore QLCuaHangQuanAo.sln

# Copy toàn bộ mã nguồn và build publish
COPY . ./
RUN dotnet publish QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj -c Release -o /app/publish

# STAGE 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Cấu hình biến môi trường
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5000
ENTRYPOINT ["dotnet", "QLCuaHangQuanAo.Web.dll"]
