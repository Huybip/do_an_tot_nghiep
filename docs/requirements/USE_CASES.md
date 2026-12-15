# USE_CASES.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

Actor: ACT-01 đến ACT-08 theo `REQUIREMENTS.md`. Mã chức năng theo `DS_CHUC_NANG.md`.

## 1. Danh sách

| UC | Tên | Actor | Chức năng |
|---|---|---|---|
| UC-01 | Đăng nhập | Tất cả | SAMS-02.01 |
| UC-02 | Quản lý tài khoản và phân quyền | ACT-01 | SAMS-02.02, 02.03 |
| UC-03 | Quản lý danh mục đào tạo | ACT-02 | SAMS-01.01–01.03, 07.01, 07.02 |
| UC-04 | Quản lý người học, giảng viên | ACT-02, ACT-03 | SAMS-03.01–04.03 |
| UC-05 | Quản lý chương trình và học phần | ACT-02 | SAMS-05.01–06.03 |
| UC-06 | Mở lớp học phần | ACT-02, ACT-03 | SAMS-08.01–08.03, 16.01 |
| UC-07 | Xếp thời khóa biểu | ACT-02 | SAMS-10.01–10.03, 17.01, 17.02 |
| UC-08 | Đăng ký học phần | ACT-05 | SAMS-09.01–09.04 |
| UC-09 | Nhập và công bố điểm | ACT-04, ACT-02 | SAMS-11.01–11.03 |
| UC-10 | Xem tiến độ, gợi ý lộ trình | ACT-05, ACT-06 | SAMS-12.01, 17.03 |
| UC-11 | Hỏi chatbot | Tất cả | SAMS-17.04, 17.05 |
| UC-12 | Báo cáo và phân tích | ACT-02, ACT-03 | SAMS-14.01–14.03, 17.06, 17.07, 09.05 |
| UC-13 | Xem lịch học, lịch dạy | ACT-04, ACT-05 | SAMS-10.04 |
| UC-14 | Theo dõi tiến độ, ghi nhận tư vấn | ACT-06 | SAMS-12.02, 13.01 |
| UC-15 | Cấu hình hệ thống, xem audit | ACT-01 | SAMS-15.01, 15.02 |
| UC-16 | Quản lý phòng và thiết bị | ACT-02 | SAMS-16.01–16.03 |

UC-01 đến UC-05, UC-13 đến UC-16 và phần xem báo cáo là CRUD hoặc tra cứu chuẩn: kiểm tra quyền, kiểm tra dữ liệu, ghi audit.

## 2. Luồng chính

### UC-06 Mở lớp học phần
- Tiền điều kiện: có học kỳ và học phần.
- Luồng: chọn học kỳ, học phần → nhập sĩ số tối đa, giảng viên → lưu ở trạng thái `Planned` → mở đăng ký (`Open`).
- Ngoại lệ: giảng viên ngoài chuyên môn thì cảnh báo; hủy lớp đã có người đăng ký phải nhập lý do.

### UC-07 Xếp thời khóa biểu
- Tiền điều kiện: lớp, giảng viên, phòng, khung giờ đã đủ dữ liệu.
- Luồng: chọn học kỳ và ràng buộc → tạo tác vụ → AI trả các phương án → so sánh, chỉnh sửa → Backend kiểm tra ràng buộc cứng → duyệt → công bố.
- Ngoại lệ: không có lời giải thì hiển thị nhóm ràng buộc xung đột; AI lỗi thì vẫn xếp tay được.

### UC-08 Đăng ký học phần
- Tiền điều kiện: đợt đăng ký đang mở cho người học.
- Luồng: xem lớp được phép → chọn lớp → kiểm tra điều kiện, giới hạn tín chỉ, sĩ số, trùng lịch → giữ chỗ trong transaction → xác nhận.
- Ngoại lệ: không đạt kiểm tra thì trả đúng lý do; hết chỗ thì từ chối; hủy chỉ trong thời hạn.

### UC-09 Nhập và công bố điểm
- Luồng: giảng viên nhập điểm lớp được phân công → nộp → phòng đào tạo duyệt → công bố → tính tín chỉ tích lũy.
- Ngoại lệ: sửa điểm đã công bố cần lý do và ghi audit.

### UC-10 Gợi ý lộ trình
- Luồng: lấy chương trình, kết quả, lớp mở → lọc theo điều kiện → xếp theo học kỳ → hiển thị kèm lý do.
- Ngoại lệ: thiếu dữ liệu thì nói rõ; không tự đăng ký thay người học.

### UC-11 Hỏi chatbot
- Luồng: gửi câu hỏi → kiểm tra quyền → truy xuất tài liệu hoặc gọi tool → trả lời kèm nguồn → lưu hội thoại.
- Ngoại lệ: không có nguồn thì trả lời là chưa đủ dữ liệu; yêu cầu ngoài quyền thì từ chối.
