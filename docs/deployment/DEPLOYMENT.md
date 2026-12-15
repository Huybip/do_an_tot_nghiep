# DEPLOYMENT.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

Chưa có mã nguồn nên các lệnh dưới đây **chưa được chạy thử**.

## 1. Yêu cầu

.NET SDK 11.0.100 (DEC-012), SQL Server Express, Node.js LTS, Python (phiên bản chốt theo thư viện AI), Git.

## 2. Cấu hình

| Biến | Dùng cho |
|---|---|
| `ConnectionStrings__Default` | Backend |
| `Jwt__SigningKey` | Backend |
| `AiService__BaseUrl`, `AiService__Key` | Backend |
| `SERVICE_KEY`, `LLM_API_KEY` | AI |
| `VITE_API_BASE_URL` | Frontend (nếu dùng Vite) |

Secret đặt bằng `dotnet user-secrets` khi phát triển, biến môi trường khi triển khai. Chỉ commit `.env.example`.

## 3. Chạy khi phát triển

Lần đầu, tại thư mục gốc: `powershell -ExecutionPolicy Bypass -File setup.ps1`.
Frontend và AI chưa có mã nguồn.

```bash
dotnet ef database update -p Server/src/SAMS.AI.Infrastructure -s Server/src/SAMS.AI.API
dotnet run --project Server/src/SAMS.AI.API
cd Client && npm ci && npm run dev
cd AI && python -m venv .venv && .venv\Scripts\activate && pip install -r requirements.txt && uvicorn app.main:app --port 8000
```

## 4. Triển khai

1. Chạy test.
2. Sao lưu database.
3. Sinh script `dotnet ef migrations script --idempotent`, xem lại rồi chạy.
4. Publish Backend, build Frontend, khởi động AI.
5. Kiểm tra `/health`, đăng nhập, một luồng đọc dữ liệu.

Rollback: chạy lại bản build trước; nếu schema không tương thích thì khôi phục bản sao lưu.

## 5. Vận hành

- SQL Server Express không có SQL Server Agent: đặt lịch sao lưu bằng Windows Task Scheduler và `sqlcmd`; thử khôi phục định kỳ.
- Cổng AI và SQL không mở ra Internet.
- Docker Compose chỉ dùng cho phát triển (DEC-020), chưa soạn.
