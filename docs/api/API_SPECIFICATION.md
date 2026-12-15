# API_SPECIFICATION.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

## 1. Quy ước

- Base: `/api/v1`, JSON, HTTPS. Xác thực `Authorization: Bearer <token>` (OPEN-004).
- Response: `{ "success", "message", "data", "errors": [{ "field", "message" }] }`.
- Danh sách: `?page=1&pageSize=20&search=&sort=`; `pageSize` tối đa 100.
- Mã lỗi: 400 dữ liệu sai, 401, 403, 404, 409 trùng hoặc `RowVersion` cũ, 422 vi phạm nghiệp vụ, 503 AI không sẵn sàng.
- Mọi endpoint kiểm tra quyền và phạm vi dữ liệu ở Backend.

## 2. Endpoint

CRUD chuẩn gồm `GET /x`, `GET /x/{id}`, `POST /x`, `PUT /x/{id}`, `DELETE /x/{id}` (xóa mềm).

| Nhóm | Endpoint | Quyền |
|---|---|---|
| Auth | `POST /auth/login`, `/auth/refresh`, `/auth/logout`; `GET /auth/me` | Tất cả |
| Quản trị | `GET`, `POST /users`; `PUT /users/{id}`; `POST /users/{id}/reset-password`; `GET /roles`, `/permissions`; `PUT /roles/{id}/permissions` | Quyền `users.manage` |
| Danh mục | CRUD `/departments`, `/majors`, `/semesters`, `/cohorts`, `/rooms` | Đọc: đã đăng nhập; ghi: ACT-02 |
| Đào tạo | CRUD `/courses` (kèm danh sách điều kiện), `/cohorts` | Đọc: đã đăng nhập; ghi: `curriculum.write` (cohorts: `org.write`) |
| Đào tạo | `GET`, `POST /curriculums`; `PUT`, `DELETE /curriculums/{id}` (chỉ bản nháp); `POST /curriculums/{id}/approve`, `/new-version` | Đọc: đã đăng nhập; ghi: `curriculum.write` |
| Phòng học | CRUD `/room-types` (loại phòng); `GET`, `POST /rooms`, `PUT`, `DELETE /rooms/{id}` (kèm thiết bị) | Đọc: đã đăng nhập; ghi: `facility.write` (room-types: `org.write`) |
| Lớp học phần | `GET`, `POST /course-sections`; `PUT`, `DELETE /course-sections/{id}`; `POST /course-sections/{id}/status` | Đọc: đã đăng nhập; ghi: `planning.write` |
| Kế hoạch | CRUD `/teaching-plans` | Đọc: đã đăng nhập; ghi: `planning.write` |
| Con người | `GET`, `POST /students`; `PUT`, `DELETE /students/{id}`; `GET /students/linkable-users`; tương tự `/lecturers` | Đọc: `people.read`; ghi/liên kết: `people.write` |
| Con người | CRUD `/classes` (lớp hành chính) | Đọc: đã đăng nhập; ghi: `org.write` |
| Đăng ký | CRUD `/registration-periods`; `GET /registration-periods/{id}/statistics`; `GET /course-registrations` | `registration.write` |
| Đăng ký | `GET /me/registration-context`, `GET /me/available-sections`, `GET /me/registrations`, `POST /course-registrations`, `POST /course-registrations/{id}/switch`, `DELETE /course-registrations/{id}` | ACT-05 |
| Kết quả | `GET`, `PUT /course-sections/{id}/results`; `POST /course-sections/{id}/results/publish` | `registration.write` (tạm thời) |
| Thời khóa biểu | `GET`, `PUT /periods` (khung giờ) | Đọc: đã đăng nhập; ghi: `timetable.write` |
| Thời khóa biểu | `GET`, `POST /timetables`; `GET`, `DELETE /timetables/{id}`; `POST`, `PUT`, `DELETE /timetables/{id}/entries`; `GET /timetables/{id}/history` | Bản đã công bố: mọi người; bản nháp, đã duyệt: `timetable.write` hoặc `timetable.approve` |
| Thời khóa biểu | `POST /timetables/{id}/approve`, `/reopen`, `/publish` | `timetable.approve` |
| Lịch | `GET /me/timetable` | ACT-04, ACT-05 (chờ đăng ký học phần) |
| Tư vấn | `GET`, `POST /students/{id}/advising-notes` | ACT-06 |
| Hệ thống | `GET`, `PUT /settings`; `GET /audit-logs` | ACT-01 |
| Giảng viên | `GET`, `PUT /me/availability` | ACT-04 |
| Thống kê | `GET /reports/enrollment`, `/registrations`, `/workload` | ACT-02, ACT-03 |
| Xếp lịch | `POST /timetables/runs`, `GET /timetables/runs/{id}`, `POST /timetables/runs/{id}/apply` | ACT-02 |
| Xếp lịch | `PUT /timetables/{id}/entries/{entryId}`, `POST /timetables/{id}/approve`, `/publish` | ACT-02 (người duyệt cần chốt) |
| Điểm | `GET`, `PUT /course-sections/{id}/grades`; `POST .../grades/submit`, `/publish` | Nhập: ACT-04; công bố: ACT-02 |
| Tiến độ | `GET /students/{id}/progress`, `/recommendations` | Chính người học, ACT-06, ACT-02 |
| Chatbot | `POST /chat/messages`, `GET /chat/conversations` | Đã đăng nhập |
| Phân tích | `GET /analytics/rooms`, `/lecturers`, `/timetables`, `/results` | ACT-02, ACT-03 |

## 3. Ví dụ đăng ký

`POST /api/v1/course-registrations` với `{ "courseSectionId": 12 }`. Người học lấy từ token, không nhận `studentId` từ client.
Lỗi 422 trả `errors[].message` là một trong: chưa đạt tiên quyết, vượt tín chỉ, trùng lịch, lớp đã đủ, ngoài thời hạn.

Đợt đăng ký hệ chính quy dùng mặc định 14 tín chỉ tối thiểu và 25 tín chỉ tối đa khi tạo mới nếu không truyền giá trị khác. `OpenAt` và `CloseAt` là thời điểm UTC. Việc thêm từng học phần kiểm tra ngay giới hạn tối đa; mức tối thiểu được lưu trong cấu hình và chờ bước xác nhận/đóng đợt theo OPEN-024.

## 4. API nội bộ Backend → AI

Không mở ra ngoài; xác thực bằng khóa dịch vụ trong header `X-Service-Key`.

| Endpoint | Nội dung |
|---|---|
| `POST /internal/scheduling/runs`, `GET .../{id}` | Tác vụ xếp lịch |
| `POST /internal/recommendation` | Gợi ý lộ trình |
| `POST /internal/chat` | Trả lời, danh sách nguồn, tool cần gọi |
| `POST /internal/analytics/{report}` | Tính chỉ số |
| `GET /health` | Kiểm tra sống |
