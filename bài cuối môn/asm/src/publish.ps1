# Script xuất bản bản dựng Production (Publish Release)
Write-Host "=== Bắt đầu xuất bản dự án Quản Lý Cửa Hàng Quần Áo (.NET 8) ===" -ForegroundColor Cyan

$publishDir = "../publish"
if (Test-Path $publishDir) {
    Remove-Item -Recurse -Force $publishDir
}

dotnet publish QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj -c Release -o $publishDir

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n=== Xuất bản THÀNH CÔNG! Thư mục đầu ra: asm/publish ===" -ForegroundColor Green
    Write-Host "Bạn có thể nén thư mục 'publish' và upload lên VPS hoặc dùng Docker." -ForegroundColor Yellow
} else {
    Write-Host "`n=== Xuất bản THẤT BẠI. Vui lòng kiểm tra lỗi bên trên! ===" -ForegroundColor Red
}
