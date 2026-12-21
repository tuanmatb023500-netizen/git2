FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.Models/QLCuaHangQuanAo.Models.csproj", "src/QLCuaHangQuanAo.Models/"]
COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.DAL/QLCuaHangQuanAo.DAL.csproj", "src/QLCuaHangQuanAo.DAL/"]
COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj", "src/QLCuaHangQuanAo.Web/"]

RUN dotnet restore "src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj"

COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.Models/", "src/QLCuaHangQuanAo.Models/"]
COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.DAL/", "src/QLCuaHangQuanAo.DAL/"]
COPY ["bài cuối môn/asm/src/QLCuaHangQuanAo.Web/", "src/QLCuaHangQuanAo.Web/"]

RUN dotnet publish "src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

RUN mkdir -p /app/App_Data /app/wwwroot/images/products /app/wwwroot/images/catalog

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "QLCuaHangQuanAo.Web.dll"]
