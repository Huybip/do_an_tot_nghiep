# DECISION_REGISTER.md – SAMS AI

Chỉ ghi quyết định đã được xác nhận. Đề xuất nằm ở `OPEN_QUESTIONS.md`.

| Decision ID | Nội dung | Trạng thái |
|---|---|---|
| DEC-001 | Thiết kế lại SAMS AI từ đầu, không mặc định kế thừa kiến trúc cũ | Confirmed |
| DEC-002 | ASP.NET Core Web API cho Backend | Confirmed |
| DEC-003 | C# cho Backend | Confirmed |
| DEC-004 | .NET 8 | Superseded (DEC-012) |
| DEC-005 | Entity Framework Core | Confirmed |
| DEC-006 | ReactJS cho Frontend | Confirmed |
| DEC-007 | TypeScript cho Frontend | Confirmed |
| DEC-008 | TailwindCSS | Confirmed |
| DEC-009 | Ant Design | Confirmed |
| DEC-010 | Microsoft SQL Server Express | Confirmed |
| DEC-011 | Modular Monolith: Domain, Application, Infrastructure, API | Confirmed |
| DEC-012 | Dùng .NET 11 (thay DEC-004) | Confirmed |
| DEC-013 | Hoãn chọn Vector Database đến đợt Chatbot | Confirmed |
| DEC-014 | Chưa dùng Redis | Confirmed |
| DEC-015 | JWT kèm refresh token có thu hồi | Confirmed |
| DEC-016 | RBAC với permission cấu hình được | Confirmed |
| DEC-017 | Gắn phạm vi đơn vị vào việc gán vai trò | Confirmed |
| DEC-018 | REST nội bộ; tác vụ dài trả mã tác vụ | Confirmed |
| DEC-019 | Hangfire cho tác vụ nền | Confirmed |
| DEC-020 | Docker Compose cho môi trường phát triển | Confirmed |
| DEC-021 | Log có cấu trúc, chưa làm monitoring | Confirmed |
| DEC-022 | Duyệt DB_CONVENTIONS.md | Confirmed |
| DEC-023 | Giữ tên DS_CHUC_NANG.md | Confirmed |
| DEC-024 | Hoãn tài chính, tuyển sinh, thông báo | Confirmed |
| DEC-025 | Dữ liệu cho cả bốn hệ, quy trình chính quy trước | Confirmed |
| DEC-026 | Một dịch vụ FastAPI chia module | Confirmed |
| DEC-027 | Mã SAMS-NN.MM, thêm MOD-16 và MOD-17 | Confirmed |
| DEC-028 | Gợi ý bằng luật và lập kế hoạch trước | Confirmed |
| DEC-029 | LLM bên ngoài, chỉ gửi tài liệu công khai và dữ liệu đã ẩn danh | Confirmed |
| DEC-030 | Tạm áp dụng cấu hình đăng ký cho hệ chính quy: tối thiểu 14, tối đa 25 tín chỉ; tiên quyết yêu cầu kết quả đạt; cho hủy/điều chỉnh đến hết đợt | Confirmed (2026-12-15) |

DEC-012 đến DEC-029 do người phụ trách dự án xác nhận ngày 2026-12-11, tương ứng OPEN-001 đến OPEN-018.

## Định hướng đã chấp nhận, chưa có mã quyết định

- AI Backend dùng Python + FastAPI.

## Cách thêm quyết định

Cấp mã DEC tiếp theo, ghi ngày, người xác nhận và OPEN-ID liên quan. Quyết định bị thay thế chuyển sang `Superseded`, không xóa.
