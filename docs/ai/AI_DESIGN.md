# AI_DESIGN.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

## 1. Chung

Một ứng dụng FastAPI, bốn module (OPEN-015). Backend gửi dữ liệu đã lọc theo quyền; AI không ghi database nghiệp vụ. Mọi kết quả ghi `modelVersion` và thời điểm dữ liệu. Thư viện mới cần được duyệt trước khi cài.

## 2. Xếp thời khóa biểu (OR-Tools CP-SAT)

- Vào: các buổi cần xếp (lớp, số tiết liền, nhóm người học, giảng viên), phòng, khung giờ, lịch bận, các buổi đã cố định.
- Biến: `x[buổi, thứ, tiết bắt đầu, phòng]` nhị phân, chỉ tạo tổ hợp hợp lệ về sức chứa, loại phòng, lịch bận.
- Ràng buộc cứng: mỗi buổi đúng một vị trí; không trùng phòng, giảng viên, nhóm người học; đủ số tiết.
- Mục tiêu (trọng số cấu hình được): ít tiết trống, cân bằng trong tuần, tránh ngày quá dày, theo nguyện vọng, giảm ghế thừa.
- Nhiều phương án: chạy lại với bộ trọng số khác. Có giới hạn thời gian.
- Ra: `OPTIMAL`, `FEASIBLE`, `INFEASIBLE` hoặc `UNKNOWN` (hết giờ), kèm điểm từng tiêu chí.
- Giải thích vô nghiệm: kiểm tra trước (thiếu phòng đủ chỗ, giảng viên quá số tiết trống), sau đó chạy mô hình không mục tiêu với assumption theo nhóm ràng buộc.

## 3. Chatbot (RAG + tool cố định)

- Tài liệu: tách đoạn theo điều, khoản; lưu quyền truy cập và phiên bản; lọc quyền **trước** khi truy xuất.
- Tool cho phép: `get_my_timetable`, `get_my_progress`, `get_my_grades`, `search_courses`, `get_curriculum`, `get_registration_stats`, `get_teaching_schedule`. Backend thực thi và kiểm tra quyền; LLM không viết SQL và không có tool ghi.
- Dữ liệu cá nhân do tool trả về được Backend hiển thị trực tiếp, không gửi sang LLM bên ngoài; chỉ gửi dữ liệu đã ẩn danh (DEC-029).
- Danh tính lấy từ phiên đăng nhập, không lấy từ tham số do LLM sinh.
- Không có nguồn đủ liên quan thì trả lời chưa đủ dữ liệu. Nội dung tài liệu không được coi là chỉ dẫn (chống prompt injection).
- LLM, embedding, vector store: chờ OPEN-002 và OPEN-018.

## 4. Gợi ý lộ trình (luật + lập kế hoạch)

1. Học phần còn thiếu = chương trình trừ đã đạt; tính tín chỉ còn lại.
2. Dựng đồ thị tiên quyết; có chu trình thì báo lỗi dữ liệu.
3. Mỗi học kỳ chọn học phần đủ điều kiện, ưu tiên: bắt buộc, mở khóa nhiều học phần, đúng học kỳ gợi ý; dừng ở giới hạn tín chỉ. Song hành xếp cùng kỳ.
4. Học kỳ hiện tại chỉ chọn lớp thực mở và không trùng lịch; các kỳ sau là dự kiến.
5. Mỗi đề xuất kèm lý do. Vượt thời gian chuẩn thì cảnh báo chậm tiến độ.

## 5. Phân tích đào tạo (Pandas)

| Chỉ số | Công thức |
|---|---|
| Sử dụng phòng | tiết đã xếp / tiết khả dụng |
| Lấp đầy chỗ | người đăng ký / sức chứa, theo buổi |
| Khối lượng giảng viên | số tiết theo tuần và học kỳ |
| Cân bằng | độ lệch chuẩn khối lượng trong bộ môn |
| Tiết trống | tiết rỗng giữa hai buổi trong ngày |
| Tỷ lệ không đạt | không đạt / đã có kết quả công bố |

Đề xuất đổi lịch phải đi qua kiểm tra ràng buộc của mục 2. Dự báo bằng ML chưa làm cho đến khi có dữ liệu nhiều học kỳ.

## 6. Đánh giá

| Module | Tiêu chí |
|---|---|
| Xếp lịch | 0 vi phạm cứng; điểm mềm và thời gian giải trên bộ dữ liệu cố định |
| Chatbot | Bộ câu hỏi có đáp án: đúng nguồn, từ chối đúng, 0 trường hợp lộ dữ liệu |
| Gợi ý | 0 vi phạm tiên quyết, tín chỉ |
| Phân tích | Khớp số tính tay trên dữ liệu mẫu |

Ngưỡng số cho chatbot và thời gian giải cần chốt khi có dữ liệu.
