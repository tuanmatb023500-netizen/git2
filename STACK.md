# Technical Stack — ShopViet

| Lớp hệ thống | Công nghệ sử dụng | Vai trò trong dự án |
| :--- | :--- | :--- |
| **Framework Web** | ASP.NET Core 8 MVC (C# 12) | Routing, Controllers, Dependency Injection, Middleware |
| **ORM & Data Access** | Entity Framework Core 8 + ADO.NET | Truy vấn LINQ & Transaction SQL trừ/hoàn tồn kho |
| **Cơ sở dữ liệu** | Microsoft SQL Server | Lưu trữ 9 bảng quan hệ có ràng buộc PK/FK |
| **Giao diện (UI)** | Razor Views (SSR) + Bootstrap 5 + Vanilla JS | Responsive UI, Modal tương tác, Polling chuông thông báo |
| **Bảo mật** | Cookie Authentication + `[Authorize(Roles)]` | Phân quyền RBAC 4 vai trò, `NoStore` chống cache |
| **Kiểm thử** | xUnit (`QLCuaHangQuanAo.Tests`) | 5/5 Unit Test tự động PASS |
