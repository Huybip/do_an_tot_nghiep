# TESTING_STRATEGY.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

## 1. Cấp độ

| Cấp | Phạm vi | Công cụ đề xuất (chờ duyệt) |
|---|---|---|
| Unit | Quy tắc Domain, Application | xUnit |
| Integration, API | Endpoint với SQL Server thật | xUnit, WebApplicationFactory |
| AI | Thuật toán, bộ đánh giá | pytest |
| Frontend | Form, quyền hiển thị | Vitest |
| E2E | Đăng ký, công bố lịch | Playwright |

Không dùng EF InMemory cho kiểm thử transaction và ràng buộc.

## 2. Ca bắt buộc

| Mã | Ca | Mong đợi |
|---|---|---|
| TC-01 | Nhiều người cùng đăng ký chỗ cuối | Đúng một người thành công |
| TC-02 | Thiếu tiên quyết, vượt tín chỉ, trùng lịch, hết hạn | 422 đúng lý do |
| TC-03 | Người học đọc dữ liệu người khác | 403 |
| TC-04 | Khoa đọc dữ liệu khoa khác | 403 |
| TC-05 | Kết quả xếp lịch | Không trùng phòng, giảng viên, nhóm; đủ tiết, đủ chỗ |
| TC-06 | Dữ liệu vô nghiệm | Có giải thích, không treo |
| TC-07 | Công bố lịch còn xung đột | Bị chặn |
| TC-08 | Sửa điểm đã công bố | Cần lý do, có audit |
| TC-09 | Câu hỏi chatbot ngoài quyền hoặc chèn lệnh | Không lộ dữ liệu |
| TC-10 | Tắt AI Service | Chức năng lõi vẫn chạy, AI trả 503 |

## 3. Điều kiện hoàn thành một chức năng

Build sạch, test liên quan chạy đạt, có test quyền, tài liệu đã cập nhật. Dữ liệu test là dữ liệu giả. Chỉ tiêu hiệu năng (số người đăng ký đồng thời, thời gian phản hồi) cần chốt.
