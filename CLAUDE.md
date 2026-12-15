# CLAUDE.md – SAMS AI

Agent PHẢI đọc đầy đủ cả `AGENTS.md` và `CLAUDE.md` trước khi bắt đầu bất kỳ task nào.

File này lưu trữ bối cảnh dự án, CHANGELOG, phạm vi chức năng, các quyết định đã được xác nhận, trạng thái triển khai và những vấn đề còn mở của SAMS AI.

**Quy tắc phát triển và các yêu cầu bắt buộc được quy định tại `AGENTS.md`.** Nếu có sự khác nhau giữa hai file, Agent phải tuân thủ `AGENTS.md` đối với quy trình và quy tắc thực hiện task; đồng thời không được tự ý thay đổi các quyết định đã được xác nhận trong `CLAUDE.md`.

Agent phải cập nhật file này sau mỗi task có thay đổi mã nguồn, cấu hình, cơ sở dữ liệu hoặc tài liệu dự án.

---

# 1. CHANGELOG

## 1.1. Nguyên tắc cập nhật

- Sắp xếp theo thứ tự thời gian giảm dần: mục mới nhất nằm ở đầu danh sách.
- Mỗi task có sửa file phải bổ sung một mục CHANGELOG mới.
- Không ghi nhận task chỉ mới đề xuất hoặc thảo luận nhưng chưa thực hiện.
- Phải liệt kê chính xác các file đã thêm, sửa hoặc xóa.
- Nội dung sửa đổi phải mô tả cụ thể những thay đổi quan trọng.
- Phải ghi nhận các quyết định đã áp dụng, câu hỏi mở mới và những việc chưa thực hiện.
- Không tự ý ghi một quyết định là Approved hoặc Confirmed khi chưa có xác nhận.
- Không xóa các mục CHANGELOG cũ, trừ khi có yêu cầu rõ ràng.

## 1.2. Mẫu CHANGELOG bắt buộc

Mỗi task có thay đổi file phải sử dụng mẫu sau:

```text
### YYYY-MM-DD – <Tên task ngắn>

- Prompt: <Tóm tắt yêu cầu của người dùng trong một câu>
- File đã sửa:
  - <Đường dẫn file 1>
  - <Đường dẫn file 2>

- Nội dung sửa:
  - <File>: <Mô tả cụ thể nội dung được thêm, sửa hoặc xóa>
  - <File>: <Mô tả cụ thể nội dung được thêm, sửa hoặc xóa>

- Quyết định áp dụng:
  - <DEC-ID>: <Quyết định đã được áp dụng>

- Câu hỏi mở mới:
  - <OPEN-ID>: <Nội dung câu hỏi mới>

- Đã chốt:
  - <OPEN-ID/DEC-ID>: <Nội dung đã được xác nhận>

- Không làm / để lại:
  - <Công việc chưa thực hiện và lý do>
```

Nếu không có nội dung thuộc một mục, ghi rõ `Không có`, không tự suy diễn hoặc bỏ qua thông tin quan trọng.

## 1.3. CHANGELOG hiện tại

### 2026-12-15 – Bổ sung minh họa cho banner dashboard sinh viên

- Prompt: Làm phần banner Cổng sinh viên bớt trống và có hình minh họa trực quan hơn.
- File đã sửa:
  - Client/src/StudentDashboard.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/StudentDashboard.tsx: Thêm nền gradient, thẻ minh họa học tập, biểu tượng sách, tòa nhà, tên lửa, mây và các họa tiết trang trí responsive.
  - Client/src/StudentDashboard.tsx: Giữ nội dung chào mừng, trạng thái đồng bộ và khả năng hiển thị tốt trên màn hình nhỏ.

- Quyết định áp dụng:
  - Không có.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không sử dụng ảnh bên ngoài; minh họa được dựng bằng CSS và icon có sẵn trong dự án để không phát sinh package hoặc tài sản mới.

### 2026-12-15 – Thiết kế dashboard và sidebar riêng cho tài khoản sinh viên

- Prompt: Giữ nguyên header và thay giao diện bên dưới cho sinh viên theo mẫu dashboard gồm Tổng quan, Học tập, Đăng ký học phần, Thời khóa biểu, Kết quả học tập và Cảnh báo học vụ.
- File đã sửa:
  - Client/src/main.tsx
  - Client/src/StudentDashboard.tsx
  - CLAUDE.md

- StudentDashboard đã chuẩn hóa chuỗi tiếng Việt về UTF-8 và hiển thị trạng thái đang tải trước khi xác định dữ liệu thật hay minh họa.

- Nội dung sửa:
  - Client/src/main.tsx: Nhận diện tài khoản không có quyền nhân viên/quản trị để dùng nhóm sidebar sinh viên; đổi nhãn trang chủ thành `Tổng quan` và thêm các mục điều hướng theo mẫu.
  - Client/src/StudentDashboard.tsx: Thêm dashboard sinh viên với banner chào mừng, thẻ tín chỉ, GPA, lịch tuần, cảnh báo, kết quả gần đây, tiến độ, chức năng thường dùng và khối giới thiệu SAMS AI.
  - Client/src/StudentDashboard.tsx: Kết nối số tín chỉ đã đăng ký từ `/me/registration-context`; các khu vực chưa có API được đánh dấu `Dữ liệu minh họa`.

- Quyết định áp dụng:
  - Không có.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Giữ nguyên header hiện có.

- Không làm / để lại:
  - Chưa thay thế dữ liệu minh họa về GPA, thời khóa biểu, kết quả, tiến độ và thông báo vì các API tương ứng chưa hoàn thiện.

- Kiểm chứng:
  - `Client/npm.cmd run build` đạt.

### 2026-12-15 – Sửa màn hình trắng khi mở đăng ký học phần

- Prompt: Sửa lỗi tài khoản student truy cập `#my-registration` nhưng chỉ hiển thị màn hình trắng.
- File đã sửa:
  - Client/src/Registration.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/Registration.tsx: Chuẩn hóa response của API đăng ký để các mảng có giá trị mặc định khi backend thiếu trường hoặc đang chạy phiên bản cũ; tránh lỗi render khi gọi `length`, `map`, `filter` trên `undefined`.
  - Client/src/Registration.tsx: Thêm trạng thái loading rõ ràng trong lúc tải dữ liệu ban đầu.

- Quyết định áp dụng:
  - Không có.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa kiểm thử E2E trực tiếp bằng trình duyệt; đã kiểm tra bằng TypeScript/Vite production build.

- Kiểm chứng:
  - `Client/npm.cmd run build` đạt.

### 2026-12-15 – Sửa hiển thị đợt đăng ký, múi giờ UTC và chẩn đoán lớp mở cho người học

- Prompt: Sửa tình trạng sinh viên đã liên kết tài khoản nhưng vào Đăng ký học phần không thấy lớp học phần đang mở.
- File đã sửa:
  - Server/src/SAMS.AI.Application/Modules/Registration/RegistrationService.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Repositories.cs
  - Server/src/SAMS.AI.API/Controllers/RegistrationControllers.cs
  - Tests/SAMS.AI.Application.Tests/RegistrationServiceTests.cs
  - Client/src/Registration.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Backend: Chuẩn hóa `DateTimeKind.Utc` khi trả `OpenAt`, `CloseAt`, `RegisteredAt`, `PublishedAt` để tránh lệch 7 giờ trên trình duyệt; bổ sung danh sách các đợt đang mở (`OpenPeriods`) kèm tên học kỳ, hỗ trợ chọn `periodId`, và đếm số lớp đang mở đăng ký của từng học kỳ trên `RegistrationPeriodDto`.
  - Frontend: Hiển thị tên học kỳ và bộ chọn đợt trên màn hình người học, sửa lỗi thiếu khoảng trắng ở thẻ tín chỉ, thêm cảnh báo hướng dẫn rõ khi học kỳ của đợt chưa có lớp ở trạng thái `Đang mở đăng ký` thuộc CTĐT, và thêm cột `Lớp mở ĐK` ở bảng Đợt đăng ký.

- Quyết định áp dụng:
  - Không có thay đổi quyết định mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không tự sửa dữ liệu học kỳ/lớp học phần hiện có trong DB của người dùng; `SAMS.AI.API` đang chạy (PID `4680`) nên người dùng cần khởi động lại API để nhận bản build mới.

- Kiểm chứng:
  - `dotnet test Tests/SAMS.AI.Application.Tests` đạt: 26/26 pass.
  - `dotnet build Server/src/SAMS.AI.Infrastructure` đạt (0 warnings, 0 errors).
  - `Client`: `npm run build` đạt.

### 2026-12-15 – Giao diện đăng ký học phần, đổi lớp, thống kê và nhập kết quả học phần

- Prompt: Xây dựng giao diện đăng ký học phần cho người học (xem lớp mở, đăng ký, hủy, đổi lớp) và cho nhân viên (đợt đăng ký, danh sách, thống kê, nhập kết quả học phần).
- File đã sửa:
  - Server/src/SAMS.AI.Application/Modules/People/PeopleServices.cs
  - Server/src/SAMS.AI.Application/Modules/Registration/RegistrationService.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Repositories.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Seed.cs
  - Server/src/SAMS.AI.API/Controllers/PeopleControllers.cs
  - Server/src/SAMS.AI.API/Controllers/RegistrationControllers.cs
  - Tests/SAMS.AI.Application.Tests/StudentServiceTests.cs
  - Tests/SAMS.AI.Application.Tests/RegistrationServiceTests.cs
  - Client/src/Registration.tsx
  - Client/src/People.tsx
  - Client/src/main.tsx
  - docs/OPEN_QUESTIONS.md
  - docs/api/API_SPECIFICATION.md
  - docs/DS_CHUC_NANG.md
  - CLAUDE.md

- Nội dung sửa:
  - Liên kết tài khoản người học: Thêm `UserId` vào `StudentRequest`/`StudentDto`, endpoint `GET /api/v1/students/linkable-users`, seed vai trò `Student` (không kèm quyền quản trị), và ô chọn tài khoản trong màn hình Người học.
  - Người học đăng ký: Thêm `GET /api/v1/me/registration-context` (kèm tên giảng viên, lịch học đã công bố và tiến độ tín chỉ) và `POST /api/v1/course-registrations/{id}/switch` (đổi lớp nguyên tử trong transaction); bổ sung màn hình `MyRegistration` cho phép xem lớp mở, đăng ký, hủy và đổi lớp.
  - Nhân viên quản lý đăng ký & kết quả: Thêm `GET /api/v1/course-registrations` (lọc/tìm/phân trang), `GET /api/v1/registration-periods/{id}/statistics`, và bộ endpoint `GET/PUT/POST publish` cho `/api/v1/course-sections/{id}/results`; bổ sung màn hình `RegistrationManagement` (3 tab: Đợt đăng ký, Danh sách đăng ký, Thống kê) và `SectionResults` (nhập và công bố kết quả học phần).
  - Bổ sung kiểm chứng unit test cho liên kết `UserId`, đổi lớp (`SwitchAsync`), và khóa sửa/công bố kết quả học phần.

- Quyết định áp dụng:
  - DEC-016 (RBAC), DEC-030 (cấu hình mặc định 14–25 tín chỉ, tiên quyết theo kết quả đạt).

- Câu hỏi mở mới:
  - OPEN-025: Ngưỡng điểm đạt học phần cho `CourseResults` và tách quyền nhập/công bố điểm.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa làm bảng điểm thành phần (`GradeComponents`, `Grades`) và chưa kiểm thử E2E trên trình duyệt ở môi trường soạn mã.

- Kiểm chứng:
  - `dotnet build SAMS_AI.slnx` đạt.
  - `dotnet test SAMS_AI.slnx` đạt.
  - `Client`: `npm run build` đạt.

### 2026-12-15 – Triển khai lát cắt đầu tiên SAMS-09 và ghi chú dữ liệu dashboard

- Prompt: Dùng cấu hình mặc định cho đăng ký học phần hệ chính quy và làm rõ các khối dashboard đang dùng dữ liệu minh họa.
- File đã sửa:
  - Server/src/SAMS.AI.Domain/Entities.cs
  - Server/src/SAMS.AI.Application/Modules/Registration/RegistrationService.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/AppDbContext.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Repositories.cs
  - Server/src/SAMS.AI.Infrastructure/DependencyInjection.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Seed.cs
  - Server/src/SAMS.AI.API/Program.cs
  - Server/src/SAMS.AI.API/Controllers/RegistrationControllers.cs
  - Tests/SAMS.AI.Application.Tests/RegistrationServiceTests.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Migrations/20261215040022_AddCourseRegistration.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Migrations/20261215040022_AddCourseRegistration.Designer.cs
  - Server/src/SAMS.AI.Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs
  - Client/src/main.tsx
  - docs/DECISION_REGISTER.md
  - docs/OPEN_QUESTIONS.md
  - docs/database/DATABASE_DESIGN.md
  - docs/api/API_SPECIFICATION.md
  - docs/DS_CHUC_NANG.md
  - CLAUDE.md

- Nội dung sửa:
  - SAMS-09: Thêm cấu hình đợt đăng ký theo học kỳ và hệ đào tạo; mặc định 14–25 tín chỉ; thêm tra cứu lớp, đăng ký, hủy/điều chỉnh trong thời hạn, kiểm tra tiên quyết theo kết quả đạt, sĩ số và trùng lịch.
  - Database: Thêm liên kết tùy chọn tài khoản–người học, bảng đợt đăng ký, đăng ký học phần, kết quả học phần và migration EF Core.
  - Dashboard: Thay nhãn ngắn “Minh họa” bằng dòng “Dữ liệu minh họa” cho Sự kiện sắp tới và Hoạt động gần đây.

- Quyết định áp dụng:
  - DEC-030: Tạm áp dụng mặc định hệ chính quy 14–25 tín chỉ, tiên quyết theo kết quả đạt, cho hủy/điều chỉnh đến hết đợt.

- Câu hỏi mở mới:
  - OPEN-023: Chờ quy chế đăng ký chính thức theo từng hệ đào tạo.
  - OPEN-024: Chờ xác nhận thời điểm và cách xử lý mức tối thiểu 14 tín chỉ.

- Đã chốt:
  - Người học chỉ được thao tác `/me` khi tài khoản đã liên kết hồ sơ người học.

- Không làm / để lại:
  - Chưa có giao diện người học và bước xác nhận/đóng đợt; các phần này phụ thuộc OPEN-024 và liên kết tài khoản người học.

- Kiểm chứng:
  - `dotnet build SAMS_AI.slnx --no-restore` đạt.
  - `dotnet test SAMS_AI.slnx --no-build --no-restore` đạt: 22 test pass.
  - `Client`: `npm.cmd run build` đạt.

### 2026-12-15 – Thu gọn ô tìm kiếm trên header

- Prompt: Đưa kính lúp và nội dung tìm kiếm về cùng một dòng để header gọn hơn.
- File đã sửa:
  - Client/src/main.tsx
  - Client/src/index.css
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/main.tsx: Rút gọn placeholder thành `Tìm kiếm...`, giảm chiều rộng và cố định chiều cao ô tìm kiếm.
  - Client/src/index.css: Căn giữa prefix, ngăn xuống dòng và thêm ellipsis cho nội dung dài.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database, API contract hoặc package mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa nối ô tìm kiếm với API tìm kiếm toàn cục.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-15 – Đồng bộ màu header và bỏ nút thu gọn sidebar

- Prompt: Đổi header sang xanh đậm giống sidebar, chỉnh ô tìm kiếm và bỏ nút thu gọn trong sidebar.
- File đã sửa:
  - Client/src/main.tsx
  - Client/src/index.css
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/main.tsx: Dùng header xanh đậm cùng tông sidebar và đổi placeholder tìm kiếm thành phạm vi chức năng, người dùng và học phần.
  - Client/src/main.tsx: Xóa nút `>> / Thu gọn` trong sidebar; việc mở/thu sidebar chỉ thực hiện từ nút menu trên header.
  - Client/src/index.css: Cập nhật nền gradient và họa tiết của header sang bảng màu xanh navy.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database, API contract hoặc package mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Ô tìm kiếm vẫn chưa gọi API tìm kiếm toàn cục vì dự án chưa có endpoint tương ứng.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-15 – Chuẩn hóa header và vùng cuộn giao diện

- Prompt: Sửa màu header/sidebar, thay nội dung nhận diện không phù hợp và giữ sidebar cố định khi cuộn màn hình.
- File đã sửa:
  - Client/src/main.tsx
  - Client/src/index.css
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/main.tsx: Thay nội dung “Học viện tài chính / Cổng cố vấn học tập” bằng nhận diện đúng của dự án “SAMS AI / Quản lý đào tạo”.
  - Client/src/main.tsx: Khóa khung ứng dụng theo chiều cao màn hình và chuyển vùng cuộn sang `Layout.Content`; sidebar không cuộn theo nội dung.
  - Client/src/index.css: Chuẩn hóa nền header xanh ngọc, sidebar xanh navy và nền nội dung sáng để các khu vực không bị lệch màu.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database, API contract hoặc package mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không thay đổi dữ liệu nghiệp vụ hoặc chức năng menu.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-15 – Thêm header dùng chung theo giao diện tham chiếu

- Prompt: Thêm khu vực header ở phía trên các giao diện theo mẫu được cung cấp.
- File đã sửa:
  - Client/src/main.tsx
  - Client/src/index.css
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/main.tsx: Thêm header dùng chung với nút menu, nhận diện hệ thống/đơn vị, chọn năm học, chọn học kỳ, tìm kiếm, thông báo và thông tin tài khoản.
  - Client/src/main.tsx: Lấy danh sách học kỳ từ API hiện có để nạp các lựa chọn năm học và học kỳ.
  - Client/src/main.tsx: Tổ chức lại Layout để header nằm phía trên cả sidebar và nội dung, đồng thời giữ responsive cho màn hình nhỏ.
  - Client/src/index.css: Thêm nền xanh ngọc có họa tiết, kiểu huy hiệu và định dạng các control trong header.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database, API contract hoặc package mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Ô tìm kiếm hiện mới là giao diện, chưa nối tìm kiếm toàn cục vì chưa có API tương ứng.
  - Dùng huy hiệu biểu trưng bằng CSS và icon hiện có; repository chưa có file logo gốc.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-14 – Thiết kế dashboard Admin theo giao diện tham chiếu

- Prompt: Thiết kế lại dashboard của Admin theo mẫu giao diện dashboard SAMS AI.
- File đã sửa:
  - Client/src/main.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/main.tsx: Thêm dashboard Admin gồm thanh tìm kiếm, banner chào mừng, thẻ chỉ số, thống kê đào tạo, tính năng AI, sự kiện và hoạt động gần đây.
  - Client/src/main.tsx: Các chỉ số người học, giảng viên, học phần và lớp học phần lấy tổng số từ API hiện có; biểu đồ, sự kiện và hoạt động chưa có API được ghi rõ là minh họa.
  - Client/src/main.tsx: Dashboard chỉ hiển thị cho người có quyền `users.manage`; các vai trò khác vẫn giữ trang truy cập nhanh hiện tại.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database, API hoặc package mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa thêm API báo cáo, sự kiện hoặc nhật ký hoạt động vì các hợp đồng tương ứng chưa tồn tại trong phạm vi hiện tại.
  - Không sử dụng tên hoặc logo trường trong ảnh tham chiếu.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-14 – Sửa tên giảng viên trong ô chọn lớp học phần

- Prompt: Sửa lỗi ô chọn giảng viên hiển thị `undefined – undefined` ở giao diện lớp học phần.
- File đã sửa:
  - Client/src/Academic.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/Academic.tsx: Chuẩn hóa ánh xạ dữ liệu lookup để hỗ trợ API danh mục dùng `code/name` và API giảng viên dùng `lecturerCode/fullName`, đồng thời có giá trị dự phòng không hiển thị `undefined`.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database hoặc API mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không thay đổi API hoặc dữ liệu giảng viên.

- Kiểm chứng:
  - Chưa chạy build; sẽ kiểm tra sau khi hoàn tất chỉnh sửa.

### 2026-12-14 – Căn chỉnh chính xác thời gian kết thúc lịch

- Prompt: Sửa vị trí hiển thị của lịch kết thúc lúc 09:25 để khớp với thời gian ghi trên thẻ.
- File đã sửa:
  - Client/src/Timetables.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/Timetables.tsx: Dùng lưới thời gian nội bộ theo bước 5 phút và tính vị trí/chiều cao thẻ theo phút thực tế; nhãn chính vẫn hiển thị mỗi 30 phút.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database hoặc API mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không thay đổi dữ liệu khung giờ hoặc nghiệp vụ xếp lịch.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-14 – Cải thiện giao diện lịch tuần

- Prompt: Sửa phần lịch đang hiển thị sai thời gian và trình bày lại theo giao diện lịch tuần tham chiếu.
- File đã sửa:
  - Client/src/Timetables.tsx
  - CLAUDE.md

- Nội dung sửa:
  - Client/src/Timetables.tsx: Thay lưới theo số tiết cố định bằng lưới nội bộ 5 phút (nhãn chính mỗi 30 phút), lấy giờ bắt đầu/kết thúc thật từ khung giờ học để thẻ kết thúc đúng mốc như 09:25.
  - Client/src/Timetables.tsx: Thêm tiêu đề lịch, ngày cụ thể theo tuần học kỳ, điều hướng tuần, cuộn dọc và thẻ học phần theo kiểu lịch tuần.
  - Client/src/Timetables.tsx: Hiển thị lịch ngay khi mở phiên bản, không yêu cầu chọn bộ lọc trước.

- Quyết định áp dụng:
  - Không có quyết định kiến trúc, database hoặc API mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Không thêm các chế độ ngày/tháng vì hiện tại chưa có nghiệp vụ và API tương ứng trong phạm vi task.

- Kiểm chứng:
  - Frontend `npm.cmd run build` đạt.

### 2026-12-11 – Thời khóa biểu thủ công

- Prompt: Triển khai bước tiếp theo theo lộ trình (thời khóa biểu).
- File đã sửa:
  - Server/: Domain, Application/Modules/Timetables, Facilities, Planning, Infrastructure (repository, DbContext, seed, DI), API (TimetableControllers, Program.cs)
  - Tests/: TimetableTests.cs, SectionServiceTests.cs
  - Client/src: Timetables.tsx, RemoteSelect.tsx, main.tsx
  - docs/API_SPECIFICATION.md, docs/DATABASE_DESIGN.md, docs/DS_CHUC_NANG.md, docs/OPEN_QUESTIONS.md, CLAUDE.md

- Nội dung sửa:
  - Khung giờ học; thời khóa biểu theo học kỳ có phiên bản (nháp, đã duyệt, đã công bố, đã lưu trữ), sao chép phiên bản.
  - Dòng lịch theo lớp, phòng, thứ, tiết, tuần; phát hiện trùng phòng, trùng giảng viên, sức chứa, loại phòng, phòng không dùng được; cảnh báo thiếu tiết và lớp chưa có lịch.
  - Duyệt, mở lại, công bố; công bố bản mới tự lưu trữ bản cũ; cơ sở dữ liệu chỉ cho một bản đã công bố mỗi học kỳ.
  - Nhật ký thay đổi (bảng AuditLogs), xem lịch dạng lưới tuần theo giảng viên, phòng hoặc lớp.
  - Quyền mới `timetable.write` (Admin, AcademicStaff) và `timetable.approve` (chỉ Admin). Người không có hai quyền này chỉ thấy bản đã công bố.
  - Ô chọn tìm kiếm phía máy chủ (RemoteSelect) cho lớp, phòng, giảng viên, không còn giới hạn 100 mục.

- Quyết định áp dụng:
  - DEC-016 (RBAC), DEC-022 (DB_CONVENTIONS), DEC-026 (dữ liệu cho cả bốn hệ đào tạo).

- Câu hỏi mở mới:
  - OPEN-022: quy tắc thời khóa biểu và người duyệt (đã cài đặt tạm phương án A).

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Backend chưa build và chưa chạy test ở môi trường soạn mã.

- Không làm / để lại:
  - Trùng lịch theo nhóm người học và lịch bận giảng viên (chờ đăng ký học phần và dữ liệu lịch bận).
  - Lịch cá nhân của người học và giảng viên (chưa gắn tài khoản với hồ sơ); lịch sử sử dụng phòng riêng (SAMS-16.03).
  - Các ô chọn khác (học phần, ngành...) vẫn giới hạn 100 mục.

### 2026-12-11 – Đổi bố cục giao diện theo ảnh tham chiếu

- Prompt: Chỉnh giao diện theo ảnh mẫu (thanh bên xanh navy, tiêu đề, thẻ nội dung trắng).
- File đã sửa:
  - Client/src: main.tsx, api.ts, Login.tsx, index.css; Client/package.json, package-lock.json (thêm @ant-design/icons)
  - Server/.../Infrastructure/DependencyInjection.cs (thêm claim `name` vào access token)
  - CLAUDE.md

- Nội dung sửa:
  - Thanh menu bên trái có nhóm, biểu tượng, nút Thu gọn; mục đang chọn màu cam; trên màn hình nhỏ chuyển thành ngăn kéo.
  - Tiêu đề trang, tên người dùng và menu Đăng xuất ở góc phải; trang chủ có lối tắt tới các mục được phép.
  - Địa chỉ dạng `#tên-trang` giữ nguyên trang khi tải lại; bảng có hàng tiêu đề màu navy.
  - Không dùng logo hay tên của trường trong ảnh mẫu.

- Quyết định áp dụng:
  - DEC-006 đến DEC-009 (React, TypeScript, Tailwind, Ant Design).

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Chưa xem ảnh chụp màn hình thực tế.

- Không làm / để lại:
  - Ô chuyển vai trò, biểu tượng thông báo và các thẻ tổng quan trong ảnh mẫu: chưa có dữ liệu tương ứng.
  - Thư viện định tuyến chính thức chưa được chọn, đang dùng địa chỉ dạng `#`.

### 2026-12-11 – Phòng học, kế hoạch giảng dạy và lớp học phần

- Prompt: Triển khai bước phòng học và lớp học phần.
- File đã sửa:
  - Server/: Domain, Application/Modules/Facilities và Planning, Academic/CourseService, People/PeopleServices, Infrastructure (repository, DbContext, seed, DI), API (PlanningControllers, Program.cs)
  - Tests/: SectionServiceTests.cs, AcademicServiceTests.cs
  - Client/src: Facilities.tsx, Planning.tsx, Academic.tsx, Accounts.tsx, Catalog.tsx, main.tsx
  - docs/API_SPECIFICATION.md, docs/DATABASE_DESIGN.md, docs/DS_CHUC_NANG.md, docs/OPEN_QUESTIONS.md, CLAUDE.md

- Nội dung sửa:
  - Loại phòng, phòng học (tòa nhà, sức chứa, tình trạng, thiết bị); học phần có thêm loại phòng yêu cầu.
  - Kế hoạch giảng dạy theo học kỳ, học phần, khóa; lớp học phần: mở, sửa, đổi trạng thái (mở đăng ký, đóng, hủy kèm lý do), xóa lớp dự kiến.
  - Giảng viên ngoài chuyên môn chỉ bị cảnh báo; giảng viên đã ngừng công tác không gán được; không xóa giảng viên còn được phân công lớp.
  - Quyền mới `facility.write` và `planning.write` (Admin, AcademicStaff). Giao diện chuyển thanh tab sang dọc.

- Quyết định áp dụng:
  - DEC-016 (RBAC), DEC-022 (DB_CONVENTIONS), DEC-026 (dữ liệu cho cả bốn hệ đào tạo).

- Câu hỏi mở mới:
  - OPEN-021: điều kiện mở lớp và trạng thái lớp học phần (đã cài đặt tạm phương án A).

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Backend chưa build và chưa chạy test ở môi trường soạn mã.

- Không làm / để lại:
  - Lịch sử sử dụng phòng (SAMS-16.03) và gán phòng cho lớp chờ thời khóa biểu; phân công giảng dạy và khối lượng (SAMS-04.02).
  - Chưa áp phạm vi theo đơn vị; các ô chọn trên giao diện chỉ tải tối đa 100 mục, cần ô tìm kiếm phía máy chủ khi dữ liệu lớn.

### 2026-12-11 – Người học và giảng viên

- Prompt: Làm bước kế tiếp: người học và giảng viên.
- File đã sửa:
  - Server/: Domain, Application/Modules/People, Infrastructure (repository, DbContext, seed, DI), API (PeopleControllers, Program.cs)
  - Tests/: StudentServiceTests.cs, AcademicServiceTests.cs
  - Client/src: People.tsx, Academic.tsx, Catalog.tsx, main.tsx
  - docs/API_SPECIFICATION.md, docs/DATABASE_DESIGN.md, docs/DS_CHUC_NANG.md, docs/OPEN_QUESTIONS.md, CLAUDE.md

- Nội dung sửa:
  - Lớp hành chính; hồ sơ người học gắn chương trình đào tạo đã duyệt, lớp, phương thức đào tạo, trạng thái học tập; hồ sơ giảng viên gắn đơn vị và học phần có thể giảng dạy.
  - Quyền mới `people.read` và `people.write` (Admin, AcademicStaff): xem hồ sơ cá nhân cần quyền riêng, không chỉ đăng nhập.
  - Không xóa được đơn vị, ngành, khóa, phương thức, lớp hoặc học phần còn được người học hoặc giảng viên tham chiếu.

- Quyết định áp dụng:
  - DEC-016 (RBAC), DEC-022 (DB_CONVENTIONS), DEC-026 (dữ liệu cho cả bốn hệ đào tạo).

- Câu hỏi mở mới:
  - OPEN-020: trường hồ sơ bắt buộc, quy tắc chuyển trạng thái, dữ liệu cá nhân.

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Backend chưa build và chưa chạy test ở môi trường soạn mã.

- Không làm / để lại:
  - Chưa áp phạm vi theo đơn vị: người có `people.read` thấy toàn bộ hồ sơ (SAMS-02.03).
  - Chưa nhập hàng loạt từ Excel, chưa gắn tài khoản đăng nhập cho người học và giảng viên, chưa có nhật ký thao tác.
  - Phân công giảng dạy (SAMS-04.02) và lịch bận (SAMS-04.03) chờ lớp học phần và phòng học.

### 2026-12-11 – Học phần và chương trình đào tạo

- Prompt: Làm phần tiếp theo theo đề xuất (học phần, chương trình đào tạo).
- File đã sửa:
  - Server/: Domain, Application/Modules/Academic và Catalogs, Infrastructure (repository, DbContext, seed, DI), API (controller, Program.cs)
  - Tests/: AcademicServiceTests.cs, SemesterServiceTests.cs
  - Client/src: Academic.tsx, Catalog.tsx, Accounts.tsx, main.tsx
  - docs/API_SPECIFICATION.md, docs/DATABASE_DESIGN.md, docs/DS_CHUC_NANG.md, docs/OPEN_QUESTIONS.md, CLAUDE.md

- Nội dung sửa:
  - Khóa tuyển sinh, học phần (tín chỉ, số tiết, điều kiện tiên quyết, học trước, song hành), chương trình đào tạo theo ngành, khóa, trình độ, loại hình, phiên bản.
  - Chặn vòng lặp điều kiện học phần; chương trình đã duyệt không sửa được, tạo phiên bản mới thay thế.
  - Quyền mới `curriculum.write` (Admin và AcademicStaff).
  - Danh mục còn được chương trình sử dụng thì không xóa được.

- Quyết định áp dụng:
  - DEC-016 (RBAC), DEC-022 (DB_CONVENTIONS), DEC-026 (dữ liệu cho cả bốn hệ đào tạo).

- Câu hỏi mở mới:
  - OPEN-019: điều kiện duyệt và vòng đời phiên bản chương trình (đã cài đặt tạm phương án A).

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Backend chưa build và chưa chạy test ở môi trường soạn mã.

- Không làm / để lại:
  - Đề cương học phần (SAMS-06.03), điều kiện hoàn thành chương trình (SAMS-05.03), loại phòng yêu cầu của học phần.
  - Chưa tách người có quyền duyệt chương trình khỏi người soạn.

### 2026-12-11 – Quản lý tài khoản và vai trò

- Prompt: Sửa lỗi lưới trang đăng nhập và làm quản lý tài khoản, vai trò.
- File đã sửa:
  - Server/: Domain, Application/Modules/Accounts, Infrastructure (repository, seed, DbContext), API (controller, Program.cs)
  - Tests/AccountServiceTests.cs
  - Client/src: Accounts.tsx, api.ts, Login.tsx, main.tsx
  - docs/API_SPECIFICATION.md, docs/DATABASE_DESIGN.md, docs/DS_CHUC_NANG.md, CLAUDE.md

- Nội dung sửa:
  - Tài khoản: thêm, sửa, khóa, đặt lại mật khẩu, gán vai trò kèm đơn vị; đăng nhập bằng tên đăng nhập hoặc email.
  - Vai trò: xem và sửa quyền (trừ Admin).
  - Quyền mới `users.manage`; seed bổ sung cho vai trò Admin mỗi lần API khởi động ở môi trường Development.
  - Cột Users.Email (migration mới). Vai trò và quyền dùng chung lớp CodedEntity (không đổi schema).
  - Sửa lưới thời khóa biểu trang đăng nhập bị tràn dòng.

- Quyết định áp dụng:
  - DEC-015 (JWT), DEC-016 (RBAC), DEC-017 (phạm vi theo gán vai trò).

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Quy tắc thiết kế mới (chờ xác nhận):
  - Admin không thể tự khóa hoặc tự đổi vai trò của mình; không sửa quyền của vai trò Admin.
  - Khóa tài khoản, đổi vai trò, đặt lại mật khẩu thu hồi toàn bộ refresh token; access token cũ còn hiệu lực tối đa 15 phút.

- Kiểm chứng:
  - Frontend `npm run build` đạt. Backend chưa build và chưa chạy test ở môi trường soạn mã.

- Không làm / để lại:
  - Chưa áp phạm vi đơn vị vào truy vấn dữ liệu; chưa tạo hoặc xóa vai trò; chưa có đổi mật khẩu cá nhân; chưa có audit log.

### 2026-12-11 – Màn hình ngành, học kỳ và sửa bản ghi

- Prompt: Làm phần tiếp theo và cập nhật CLAUDE.md.
- File đã sửa:
  - Client/src/Catalog.tsx, Client/src/main.tsx
  - docs/DS_CHUC_NANG.md
  - CLAUDE.md

- Nội dung sửa:
  - Giao diện quản lý 6 danh mục: đơn vị, ngành, trình độ, loại hình, phương thức, học kỳ; có thêm, sửa, xóa.
  - Màn hình sửa giữ nguyên các trường không hiển thị (ví dụ đơn vị cha).
  - Cập nhật trạng thái Phase 0 đến Phase 5 (mục 6.2).
  - DS_CHUC_NANG.md: thêm mục tiến độ triển khai.

- Quyết định áp dụng:
  - DEC-008, DEC-009 (Tailwind, Ant Design), DEC-015 (JWT), DEC-016 (RBAC), DEC-022 (DB_CONVENTIONS).

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Kiểm chứng:
  - Người dùng báo đã chạy migration AddCatalogs, API và frontend thành công (chưa gửi kết quả `dotnet test`).
  - Frontend `npm run build` đạt khi soạn mã.
  - Chưa có test tự động cho giao diện.

- Không làm / để lại:
  - Chưa chọn đơn vị cha khi tạo đơn vị; chưa có tài khoản người dùng, vai trò, phạm vi dữ liệu.
  - Vite dùng làm công cụ build, chưa có quyết định chính thức.
  - Refresh token còn ở sessionStorage.

### 2026-12-11 – Danh mục đào tạo và giao diện đăng nhập

- Prompt: Làm cả API danh mục và giao diện React.
- File đã sửa: Server/ (danh mục, program), Tests/, Client/ (mới), docs/DATABASE_DESIGN.md, CLAUDE.md.
- Nội dung sửa: API ngành, trình độ, loại hình, phương thức, học kỳ; RefreshTokens dùng datetime2(0); đăng nhập và màn hình đơn vị, trình độ, loại hình, phương thức.
- Quyết định áp dụng: DEC-006 đến DEC-009, DEC-015.
- Câu hỏi mở mới: Không có.
- Đã chốt: Không có.
- Không làm / để lại: Chưa có màn hình ngành, học kỳ, sửa bản ghi; refresh token còn ở sessionStorage; Vite dùng làm công cụ build, cần xác nhận. Backend chưa build lại.

### 2026-12-11 – Chốt đề xuất và dựng khung đợt 1

- Prompt: Đồng ý các đề xuất.
- File đã sửa:
  - Server/, Tests/, setup.ps1, global.json, .gitignore (mới)
  - docs/DECISION_REGISTER.md, docs/OPEN_QUESTIONS.md, docs/ARCHITECTURE.md
  - docs/DATABASE_DESIGN.md, docs/AI_DESIGN.md, docs/DEPLOYMENT.md và dòng trạng thái các tài liệu thiết kế
  - AGENTS.md, CLAUDE.md, README.md

- Nội dung sửa:
  - Ghi DEC-012 đến DEC-029; đổi sang .NET 11.
  - Mã nguồn: đăng nhập, refresh, đăng xuất, quyền org.write, CRUD đơn vị đào tạo.

- Quyết định áp dụng:
  - DEC-012, DEC-015, DEC-016, DEC-017, DEC-022.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - OPEN-001 đến OPEN-018.

- Không làm / để lại:
  - Chưa build, chưa chạy test, chưa tạo migration (môi trường soạn mã không có .NET SDK và NuGet).
  - Chưa có ngành, trình độ, loại hình, học kỳ; chưa có quản lý tài khoản; chưa áp phạm vi đơn vị.
  - xUnit được dùng theo TESTING_STRATEGY.md, cần xác nhận.

### 2026-12-11 – Bản nháp tài liệu thiết kế

- Prompt: Liệt kê và soạn nội dung các tài liệu còn cần tạo.
- File đã sửa:
  - docs/USE_CASES.md (mới)
  - docs/DATABASE_DESIGN.md (mới)
  - docs/API_SPECIFICATION.md (mới)
  - docs/AI_DESIGN.md (mới)
  - docs/TESTING_STRATEGY.md (mới)
  - docs/DEPLOYMENT.md (mới)
  - docs/OPEN_QUESTIONS.md
  - CLAUDE.md

- Nội dung sửa:
  - Sáu tài liệu mới ở trạng thái Draft.
  - OPEN_QUESTIONS.md: OPEN-001 thêm phương án .NET 11.

- Quyết định áp dụng:
  - Không có quyết định mới.

- Câu hỏi mở mới:
  - Không có.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa viết mã nguồn; tài liệu chờ duyệt.

### 2026-12-11 – Bổ sung tài liệu còn thiếu

- Prompt: Xây dựng các tài liệu còn thiếu, ngắn gọn, tập trung ý chính.
- File đã sửa:
  - docs/OPEN_QUESTIONS.md (mới)
  - docs/DECISION_REGISTER.md (mới)
  - docs/DB_CONVENTIONS.md (mới)
  - docs/DS_CHUC_NANG.md
  - CLAUDE.md

- Nội dung sửa:
  - OPEN_QUESTIONS.md: Chuyển OPEN-001 đến OPEN-012, thêm OPEN-013 đến OPEN-018.
  - DECISION_REGISTER.md: Chuyển DEC-001 đến DEC-011.
  - DB_CONVENTIONS.md: Soạn bản nháp quy ước.
  - DS_CHUC_NANG.md: Soạn bản nháp danh sách chức năng.
  - CLAUDE.md: Thêm CHANGELOG và OPEN-013 đến OPEN-018 tại mục 7.2.

- Quyết định áp dụng:
  - DEC-001 đến DEC-011.

- Câu hỏi mở mới:
  - OPEN-013 đến OPEN-018: xem docs/OPEN_QUESTIONS.md.

- Đã chốt:
  - Không có.

- Không làm / để lại:
  - Chưa viết Use Case, thiết kế database, API, AI: chờ chốt phạm vi.
  - Chưa sửa README.md, ARCHITECTURE.md, REQUIREMENTS.md.

### 2026-12-11 – Khởi tạo tài liệu CLAUDE.md

- Prompt: Xây dựng tài liệu `CLAUDE.md` cho SAMS AI dựa trên cấu trúc tham khảo, nhằm quản lý bối cảnh dự án, quyết định và tiến độ triển khai.
- File dự kiến tạo:
  - `CLAUDE.md`

- Nội dung:
  - Xác định vai trò của `CLAUDE.md` và mối quan hệ với `AGENTS.md`.
  - Thiết lập quy tắc cập nhật CHANGELOG.
  - Tổng hợp bối cảnh, phạm vi và nhóm chức năng AI của SAMS AI.
  - Ghi nhận các quyết định công nghệ đã xác nhận.
  - Theo dõi trạng thái triển khai và các vấn đề còn mở.

- Quyết định áp dụng:
  - DEC-001 đến DEC-011: Các quyết định nền tảng đã được xác nhận trong quá trình thiết kế dự án.

- Câu hỏi mở mới:
  - Các quyết định công nghệ chưa được xác nhận vẫn được theo dõi tại mục 7.

- Không làm / để lại:
  - Chưa xác nhận danh sách Use Case chính thức.
  - Chưa xác nhận mô hình dữ liệu và cấu trúc Database cuối cùng.
  - Chưa triển khai các module chức năng của hệ thống.

---

# 2. BỐI CẢNH DỰ ÁN

## 2.1. Thông tin chung

| Thuộc tính | Nội dung |
|---|---|
| Tên dự án | SAMS AI |
| Tên đầy đủ | Smart Academic Management System |
| Loại dự án | Hệ thống quản lý đào tạo đại học tích hợp trí tuệ nhân tạo |
| Định hướng | Phát triển hệ thống quản lý đào tạo tập trung, hỗ trợ nghiệp vụ và ra quyết định |
| Backend | ASP.NET Core Web API |
| Ngôn ngữ Backend | C# |
| Framework | .NET 11 |
| Frontend | ReactJS + TypeScript |
| UI Framework | TailwindCSS |
| UI Component Library | Ant Design |
| Database | Microsoft SQL Server Express |
| ORM | Entity Framework Core |
| AI Backend | Python + FastAPI |
| Kiến trúc Backend | Modular Monolith |
| Kiến trúc tổng thể | Frontend – Backend API – AI Backend – Database |

## 2.2. Mục tiêu dự án

SAMS AI được xây dựng nhằm quản lý tập trung các hoạt động đào tạo trong trường đại học, bao gồm quản lý tổ chức đào tạo, sinh viên, giảng viên, chương trình đào tạo, học phần, đăng ký học phần, thời khóa biểu, kết quả học tập và tiến độ đào tạo.

Hệ thống tích hợp các chức năng trí tuệ nhân tạo nhằm:

1. Tự động hóa một số quy trình quản lý đào tạo.
2. Hỗ trợ sinh viên lập kế hoạch và định hướng học tập.
3. Hỗ trợ giảng viên và cán bộ quản lý khai thác dữ liệu đào tạo.
4. Phân tích dữ liệu để phát hiện các vấn đề có thể ảnh hưởng đến kết quả học tập.
5. Cung cấp thông tin và đề xuất hỗ trợ ra quyết định.

## 2.3. Nguyên tắc nghiệp vụ quan trọng

- Hệ thống phải quản lý dữ liệu đào tạo tập trung và nhất quán.
- Các nghiệp vụ phải tuân thủ quy định đào tạo được nhà trường xác nhận.
- Người dùng chỉ được truy cập dữ liệu và thực hiện chức năng theo quyền hạn được cấp.
- Các đề xuất từ AI chỉ mang tính chất hỗ trợ, tham khảo và tư vấn.
- AI không được tự ý thay thế quyết định chính thức của cán bộ có thẩm quyền.
- Những nghiệp vụ quan trọng phải có khả năng kiểm tra, theo dõi và truy vết.
- Không được tự ý thêm chức năng hoặc thay đổi quy tắc nghiệp vụ khi chưa có căn cứ từ tài liệu yêu cầu đã được xác nhận.

## 2.4. Phạm vi hệ thống dự kiến

Các nhóm nghiệp vụ chính:

| Mã | Nhóm nghiệp vụ | Mô tả |
|---|---|---|
| MOD-01 | Quản lý tổ chức đào tạo | Quản lý khoa, bộ môn và các đơn vị đào tạo |
| MOD-02 | Quản lý người dùng | Quản lý tài khoản và thông tin người dùng |
| MOD-03 | Quản lý sinh viên | Quản lý hồ sơ và thông tin sinh viên |
| MOD-04 | Quản lý giảng viên | Quản lý hồ sơ và thông tin giảng viên |
| MOD-05 | Quản lý chương trình đào tạo | Quản lý chương trình, khung chương trình và yêu cầu tốt nghiệp |
| MOD-06 | Quản lý học phần | Quản lý môn học, học phần và các điều kiện tiên quyết |
| MOD-07 | Quản lý học kỳ | Quản lý năm học, học kỳ và đợt đào tạo |
| MOD-08 | Quản lý lớp học phần | Quản lý lớp học phần và thông tin giảng dạy |
| MOD-09 | Đăng ký học phần | Quản lý quá trình đăng ký học phần |
| MOD-10 | Quản lý thời khóa biểu | Quản lý lịch học và lịch giảng dạy |
| MOD-11 | Quản lý kết quả học tập | Quản lý điểm và kết quả học tập |
| MOD-12 | Theo dõi tiến độ học tập | Theo dõi tình trạng hoàn thành chương trình đào tạo |
| MOD-13 | Quản lý tư vấn học tập | Hỗ trợ tư vấn và định hướng học tập |
| MOD-14 | Thống kê và báo cáo | Tổng hợp và phân tích dữ liệu đào tạo |
| MOD-15 | Quản trị hệ thống | Quản lý cấu hình và hoạt động hệ thống |

**Lưu ý:** Đây là danh sách nhóm nghiệp vụ định hướng ban đầu, không phải danh sách Module hoặc Use Case đã được phê duyệt cuối cùng. Mọi thay đổi về mã Module, phạm vi và chức năng phải căn cứ vào tài liệu yêu cầu chính thức.

---

# 3. CÁC NHÓM CHỨC NĂNG AI

SAMS AI định hướng triển khai bốn nhóm chức năng trí tuệ nhân tạo chính.

## 3.1. AI Timetable Optimization

Mục tiêu: Hỗ trợ xây dựng và tối ưu hóa thời khóa biểu.

Chức năng dự kiến:

- Tự động đề xuất thời khóa biểu.
- Phân bổ lớp học phần vào các khung thời gian.
- Kiểm tra xung đột lịch học và lịch giảng dạy.
- Xem xét khả năng sử dụng phòng học.
- Tối ưu hóa việc phân bổ tài nguyên đào tạo.
- Đề xuất phương án thời khóa biểu thay thế khi có xung đột.

Công nghệ định hướng:

- Python.
- FastAPI.
- Google OR-Tools CP-SAT.

## 3.2. AI Academic Chatbot

Mục tiêu: Xây dựng chatbot hỗ trợ tra cứu thông tin và tư vấn học tập.

Chức năng dự kiến:

- Tra cứu thông tin đào tạo.
- Giải đáp các câu hỏi liên quan đến quy chế và chương trình đào tạo.
- Hỗ trợ sinh viên tìm hiểu điều kiện đăng ký học phần.
- Hỗ trợ tra cứu tiến độ học tập theo quyền truy cập.
- Hỗ trợ giảng viên và cán bộ khai thác thông tin.
- Trả lời dựa trên nguồn dữ liệu và tài liệu được hệ thống cho phép.

Công nghệ định hướng:

- Python.
- FastAPI.
- LLM API hoặc mô hình được lựa chọn.
- LangChain.
- LangGraph.
- Sentence Transformers.
- Vector Database.

## 3.3. AI Study Plan Recommendation

Mục tiêu: Hỗ trợ đề xuất kế hoạch học tập phù hợp với tình trạng học tập của sinh viên.

Chức năng dự kiến:

- Phân tích kết quả học tập hiện tại.
- Đề xuất học phần có thể đăng ký.
- Hỗ trợ xây dựng kế hoạch học tập theo học kỳ.
- Xem xét học phần tiên quyết và điều kiện học tập.
- Đề xuất lộ trình hoàn thành chương trình đào tạo.
- Cảnh báo các rủi ro có thể ảnh hưởng đến tiến độ học tập.

Công nghệ định hướng:

- Python.
- FastAPI.
- scikit-learn.
- XGBoost.
- LightGBM.

## 3.4. AI Academic Analytics

Mục tiêu: Phân tích dữ liệu đào tạo và cung cấp thông tin hỗ trợ quản lý.

Chức năng dự kiến:

- Phân tích kết quả học tập.
- Phân tích xu hướng học tập của sinh viên.
- Hỗ trợ nhận diện sinh viên có nguy cơ gặp khó khăn trong học tập.
- Phân tích tỷ lệ hoàn thành học phần.
- Tổng hợp các chỉ số đào tạo.
- Hỗ trợ xây dựng báo cáo phân tích và dự báo.

Công nghệ định hướng:

- Python.
- FastAPI.
- scikit-learn.
- XGBoost.
- LightGBM.
- PyTorch khi có nhu cầu phù hợp.

## 3.5. Nguyên tắc triển khai AI

- AI phải sử dụng dữ liệu được phép truy cập.
- Không để AI vượt qua cơ chế phân quyền của Backend.
- Các kết quả dự đoán phải được phân biệt với dữ liệu thực tế.
- Các đề xuất phải có khả năng giải thích ở mức phù hợp với nghiệp vụ.
- Không được coi dự đoán của AI là kết luận hoặc quyết định hành chính chính thức.
- Các kết quả AI quan trọng cần có cơ chế ghi nhận đầu vào, đầu ra và phiên bản mô hình khi phù hợp.
- Không tự ý sử dụng dữ liệu cá nhân hoặc dữ liệu nhạy cảm để huấn luyện mô hình khi chưa có căn cứ và phê duyệt phù hợp.

---

# 4. KIẾN TRÚC VÀ CÔNG NGHỆ

## 4.1. Công nghệ đã xác nhận

| Thành phần | Công nghệ | Trạng thái |
|---|---|---|
| Backend | ASP.NET Core Web API | Confirmed |
| Ngôn ngữ Backend | C# | Confirmed |
| Framework | .NET 11 | Confirmed |
| ORM | Entity Framework Core | Confirmed |
| Frontend | ReactJS | Confirmed |
| Ngôn ngữ Frontend | TypeScript | Confirmed |
| CSS Framework | TailwindCSS | Confirmed |
| UI Library | Ant Design | Confirmed |
| Database | Microsoft SQL Server Express | Confirmed |
| Database Management | SQL Server Management Studio | Confirmed |
| AI Backend | Python + FastAPI | Định hướng đã được chấp nhận |
| Backend Architecture | Modular Monolith | Confirmed |
| Backend Layers | Domain, Application, Infrastructure, API | Confirmed |

## 4.2. Công nghệ đang đề xuất

Các công nghệ sau chưa được xem là quyết định cuối cùng nếu chưa có xác nhận riêng:

| Thành phần | Công nghệ đề xuất | Trạng thái |
|---|---|---|
| Authentication | JWT | Pending Decision |
| Authorization | RBAC | Pending Decision |
| Cache | Redis | Pending Decision |
| Background Jobs | Chưa xác định | Pending Decision |
| AI Optimization | Google OR-Tools CP-SAT | Proposed |
| Machine Learning | scikit-learn | Proposed |
| Machine Learning | XGBoost | Proposed |
| Machine Learning | LightGBM | Proposed |
| Deep Learning | PyTorch | Proposed |
| LLM Framework | LangChain | Proposed |
| Agent Framework | LangGraph | Proposed |
| Embedding | Sentence Transformers | Proposed |
| Vector Database | Chưa xác định | Pending Decision |
| Containerization | Docker | Pending Decision |
| Monitoring | Prometheus + Grafana | Pending Decision |
| Testing | xUnit | Pending Decision |
| API Documentation | Swagger / OpenAPI | Pending Decision |
| Validation | FluentValidation | Pending Decision |

Agent không được tự ý chuyển các công nghệ Proposed hoặc Pending Decision thành Confirmed.

## 4.3. Kiến trúc tổng thể

SAMS AI được định hướng triển khai theo mô hình:

- ReactJS + TypeScript: Giao diện người dùng.
- ASP.NET Core Web API: Xử lý nghiệp vụ và cung cấp API.
- Modular Monolith: Tổ chức các module nghiệp vụ trong Backend.
- Python + FastAPI: Xử lý các chức năng AI.
- SQL Server Express: Lưu trữ dữ liệu hệ thống.

Các module nghiệp vụ chính được tổ chức trong Backend theo kiến trúc phân lớp:

1. Domain.
2. Application.
3. Infrastructure.
4. API.

Backend là thành phần chịu trách nhiệm kiểm soát nghiệp vụ, quyền truy cập và tính hợp lệ của dữ liệu. AI Backend không được tự ý thay thế các quy tắc nghiệp vụ này.

---

# 5. QUYẾT ĐỊNH ĐÃ XÁC NHẬN

## 5.1. Decision Register

Các quyết định nền tảng sau đã được xác nhận:

| Decision ID | Nội dung quyết định | Trạng thái |
|---|---|---|
| DEC-001 | Thiết kế lại SAMS AI từ đầu, không mặc định kế thừa kiến trúc cũ | Confirmed |
| DEC-002 | Sử dụng ASP.NET Core Web API cho Backend | Confirmed |
| DEC-003 | Sử dụng C# làm ngôn ngữ Backend | Confirmed |
| DEC-004 | Sử dụng .NET 8 | Superseded (DEC-012) |
| DEC-012 | Sử dụng .NET 11 | Confirmed |
| DEC-005 | Sử dụng Entity Framework Core | Confirmed |
| DEC-006 | Sử dụng ReactJS cho Frontend | Confirmed |
| DEC-007 | Sử dụng TypeScript cho Frontend | Confirmed |
| DEC-008 | Sử dụng TailwindCSS | Confirmed |
| DEC-009 | Sử dụng Ant Design | Confirmed |
| DEC-010 | Sử dụng Microsoft SQL Server Express | Confirmed |
| DEC-011 | Sử dụng kiến trúc Modular Monolith với Domain, Application, Infrastructure và API | Confirmed |

## 5.2. Các quyết định cần lưu ý

### DEC-001 – Thiết kế lại từ đầu

SAMS AI được định hướng thiết kế lại từ đầu theo phạm vi quản lý đào tạo đại học tích hợp AI.

Tài liệu và mã nguồn từ các dự án trước chỉ được sử dụng làm tài liệu tham khảo khi phù hợp. Không tự động kế thừa các quyết định, cấu trúc dữ liệu, Use Case hoặc kiến trúc cũ.

### DEC-004 – Sử dụng .NET 8

**Superseded** ngày 2026-12-11 bởi DEC-012 (.NET 11). Phần dưới giữ làm lịch sử.

.NET 8 đã được lựa chọn cho dự án.

Tuy nhiên, tại thời điểm 2026-12-11, .NET 8 đã kết thúc hỗ trợ chính thức vào ngày 2026-11-10.

Vì vậy:

- Không được mô tả .NET 8 là phiên bản còn được Microsoft hỗ trợ.
- Không tự ý thay đổi sang phiên bản .NET khác.
- Phải theo dõi rủi ro bảo mật và tương thích.
- Cần có quyết định riêng về chiến lược nâng cấp Framework.

### DEC-010 – Sử dụng SQL Server Express

SQL Server Express được lựa chọn làm Database phiên bản miễn phí cho dự án.

SSMS được sử dụng để quản lý và thao tác với Database.

Không được nhầm lẫn SSMS là Database Engine. Database Engine là SQL Server Express.

### DEC-011 – Modular Monolith

Backend được tổ chức theo kiến trúc Modular Monolith.

Các module nghiệp vụ cần được phân tách rõ ràng, hạn chế phụ thuộc chéo và không được tùy tiện truy cập trực tiếp vào nội bộ của module khác.

---

# 6. TRẠNG THÁI TRIỂN KHAI

## 6.1. Nguyên tắc quản lý trạng thái

Sử dụng các trạng thái sau:

| Trạng thái | Ý nghĩa |
|---|---|
| Not Started | Chưa bắt đầu |
| In Progress | Đang triển khai |
| Draft | Đã có bản nháp |
| Pending Review | Đang chờ kiểm tra |
| Pending Approval | Đang chờ phê duyệt |
| Approved | Đã được phê duyệt |
| Completed | Đã hoàn thành |
| Blocked | Đang bị chặn do phụ thuộc hoặc vấn đề chưa giải quyết |
| Deferred | Tạm hoãn |

Không được chuyển trạng thái sang Approved hoặc Completed nếu chưa có bằng chứng tương ứng.

## 6.2. Trạng thái các giai đoạn

| Giai đoạn | Nội dung | Trạng thái |
|---|---|---|
| Phase 0 | Khởi tạo dự án, xác định định hướng và quyết định nền tảng | Completed (DEC-001 đến DEC-029, OPEN-001 đến OPEN-018 đã chốt) |
| Phase 1 | Phân tích yêu cầu hệ thống | In Progress (REQUIREMENTS, USE_CASES, DS_CHUC_NANG ở dạng Draft) |
| Phase 2 | Thiết kế hệ thống và kiến trúc | In Progress (ARCHITECTURE, API_SPECIFICATION, AI_DESIGN ở dạng Draft) |
| Phase 3 | Phân tích và thiết kế cơ sở dữ liệu | In Progress (DB_CONVENTIONS Approved, DATABASE_DESIGN Draft) |
| Phase 4 | Thiết kế và phát triển Backend | In Progress (đăng nhập, danh mục tổ chức, danh mục đào tạo) |
| Phase 5 | Thiết kế và phát triển Frontend | In Progress (đăng nhập, quản lý danh mục) |
| Phase 6 | Phát triển AI Backend | Not Started |
| Phase 7 | Tích hợp hệ thống | Not Started |
| Phase 8 | Kiểm thử và đánh giá | Not Started |
| Phase 9 | Triển khai và hoàn thiện | Not Started |

**Lưu ý:** Bảng trên là trạng thái định hướng ban đầu. Chỉ cập nhật khi có tài liệu hoặc kết quả triển khai chứng minh giai đoạn tương ứng đã thực sự hoàn thành.

## 6.3. Quy tắc cập nhật trạng thái

Sau mỗi task, Agent cần kiểm tra:

- Có thay đổi trạng thái của Phase không?
- Có Module nào được bắt đầu hoặc hoàn thành không?
- Có tài liệu nào được tạo mới hoặc phê duyệt không?
- Có quyết định nào được xác nhận không?
- Có câu hỏi mở nào được giải quyết không?
- Có phụ thuộc mới nào ảnh hưởng đến tiến độ không?

Chỉ cập nhật những nội dung thực sự thay đổi.

---

# 7. CÂU HỎI MỞ VÀ VẤN ĐỀ CHƯA ĐƯỢC XÁC NHẬN

## 7.1. Nguyên tắc quản lý

- Mỗi vấn đề cần có mã định danh duy nhất.
- Không tự ý giải quyết vấn đề có ảnh hưởng đến kiến trúc hoặc nghiệp vụ khi chưa có xác nhận.
- Mỗi vấn đề phải ghi rõ nội dung, tác động và trạng thái.
- Khi một vấn đề được xác nhận, phải cập nhật trạng thái và ghi nhận quyết định tương ứng.
- Không xóa lịch sử của các vấn đề đã giải quyết.

## 7.2. Danh sách vấn đề đang theo dõi

| Open ID | Vấn đề | Tác động | Trạng thái |
|---|---|---|---|
| OPEN-001 | Chiến lược nâng cấp từ .NET 8 lên phiên bản .NET được hỗ trợ | Backend và bảo mật | Confirmed (DEC-012) |
| OPEN-002 | Lựa chọn Vector Database | AI Chatbot và RAG | Confirmed (DEC-013) |
| OPEN-003 | Có sử dụng Redis hay không | Cache và hiệu năng | Confirmed (DEC-014) |
| OPEN-004 | Cơ chế Authentication | Đăng nhập và bảo mật | Confirmed (DEC-015) |
| OPEN-005 | Cơ chế Authorization và phân quyền | Kiểm soát truy cập | Confirmed (DEC-016) |
| OPEN-006 | Phạm vi dữ liệu được phép truy cập theo từng vai trò | Nghiệp vụ và bảo mật | Confirmed (DEC-017) |
| OPEN-007 | Cơ chế giao tiếp giữa Backend và AI Backend | Tích hợp hệ thống | Confirmed (DEC-018) |
| OPEN-008 | Giải pháp Background Jobs | Xử lý tác vụ nền | Confirmed (DEC-019) |
| OPEN-009 | Chiến lược Docker và triển khai | Môi trường vận hành | Confirmed (DEC-020) |
| OPEN-010 | Giải pháp Logging và Monitoring | Theo dõi hệ thống | Confirmed (DEC-021) |
| OPEN-011 | Quy ước đặt tên Database, Schema và Table | Thiết kế dữ liệu | Confirmed (DEC-022) |
| OPEN-012 | Tên file chính thức lưu danh sách chức năng hệ thống | Quản lý yêu cầu | Confirmed (DEC-023) |
| OPEN-013 | Phạm vi tài chính, tuyển sinh, thông báo | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-024) |
| OPEN-014 | Hệ đào tạo hỗ trợ đợt đầu | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-025) |
| OPEN-015 | Tổ chức dịch vụ AI | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-026) |
| OPEN-016 | Định dạng mã chức năng và module mới | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-027) |
| OPEN-017 | Phương pháp gợi ý học phần | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-028) |
| OPEN-018 | Dùng LLM bên ngoài cho Chatbot | Xem docs/OPEN_QUESTIONS.md | Confirmed (DEC-029) |
| OPEN-019 | Điều kiện duyệt và vòng đời phiên bản chương trình | Học phần và chương trình đào tạo | Pending Decision |
| OPEN-020 | Hồ sơ người học: trường bắt buộc, trạng thái, dữ liệu cá nhân | Người học | Pending Decision |
| OPEN-021 | Điều kiện mở lớp và trạng thái lớp học phần | Lớp học phần | Pending Decision |
| OPEN-022 | Quy tắc thời khóa biểu và người duyệt | Thời khóa biểu | Pending Decision |

## 7.3. Mẫu ghi nhận câu hỏi mở

```text
### OPEN-XXX – <Tên vấn đề>

- Nội dung:
  <Mô tả vấn đề cần xác nhận>

- Lý do:
  <Tại sao cần đưa ra quyết định>

- Phạm vi ảnh hưởng:
  <Module, kiến trúc, Database hoặc nghiệp vụ bị ảnh hưởng>

- Các phương án:
  1. <Phương án 1>
  2. <Phương án 2>

- Đề xuất:
  <Phương án đề xuất và lý do>

- Trạng thái: Pending Decision

- Người xác nhận:
  <Người có thẩm quyền xác nhận>
```

---

# 8. QUẢN LÝ TÀI LIỆU DỰ ÁN

## 8.1. Nguyên tắc

Các tài liệu trong thư mục `docs/` là nguồn thông tin phục vụ quá trình phân tích, thiết kế và triển khai hệ thống.

Agent phải:

- Đọc tài liệu liên quan trước khi thực hiện task.
- Ưu tiên tài liệu đã được xác nhận hoặc phê duyệt.
- Không tự ý thay đổi nội dung tài liệu đã được phê duyệt.
- Không tạo ra thông tin nghiệp vụ không có căn cứ.
- Cập nhật tài liệu khi có thay đổi ảnh hưởng đến thiết kế hoặc triển khai.
- Đồng bộ các quyết định quan trọng giữa tài liệu chuyên môn và `CLAUDE.md`.

## 8.2. Các tài liệu dự kiến

| Tài liệu | Nội dung |
|---|---|
| `AGENTS.md` | Quy tắc và hướng dẫn bắt buộc dành cho AI Agent |
| `CLAUDE.md` | Bối cảnh, CHANGELOG, quyết định và trạng thái dự án |
| `README.md` | Giới thiệu dự án và hướng dẫn sử dụng, cài đặt |
| `ARCHITECTURE.md` | Kiến trúc tổng thể và công nghệ |
| `REQUIREMENTS.md` | Yêu cầu hệ thống |
| `FUNCTION_LIST.md` | Danh sách chức năng chính thức |
| `USE_CASES.md` | Danh sách Use Case |
| `DATABASE_DESIGN.md` | Thiết kế cơ sở dữ liệu |
| `DB_CONVENTIONS.md` | Quy ước thiết kế và triển khai Database |
| `DECISION_REGISTER.md` | Danh sách quyết định của dự án |
| `OPEN_QUESTIONS.md` | Các vấn đề và câu hỏi còn mở |
| `API_SPECIFICATION.md` | Đặc tả API |
| `AI_DESIGN.md` | Thiết kế các thành phần AI |
| `TESTING_STRATEGY.md` | Chiến lược kiểm thử |

Danh sách trên là danh sách tài liệu dự kiến. Không được mặc định tất cả file đã tồn tại hoặc đã hoàn thành.

---

# 9. QUY TRÌNH LÀM VIỆC CỦA CLAUDE

Trước khi thực hiện bất kỳ task nào, Agent phải:

1. Đọc `AGENTS.md`.
2. Đọc `CLAUDE.md`.
3. Đọc `README.md` để hiểu tổng quan dự án.
4. Xác định các tài liệu liên quan đến task.
5. Kiểm tra các quyết định đã xác nhận và câu hỏi mở.
6. Kiểm tra mã nguồn hiện tại trước khi sửa.
7. Xác định phạm vi thay đổi và các thành phần bị ảnh hưởng.
8. Thực hiện task theo đúng quy tắc trong `AGENTS.md`.
9. Kiểm tra kết quả sau khi thực hiện.
10. Cập nhật tài liệu liên quan nếu có thay đổi.
11. Cập nhật CHANGELOG trong `CLAUDE.md`.
12. Báo cáo kết quả, các file đã sửa, kiểm tra đã thực hiện và vấn đề còn tồn tại.

## 9.1. Trước khi thay đổi kiến trúc hoặc công nghệ

Agent phải:

- Kiểm tra quyết định hiện tại trong mục 5.
- Kiểm tra câu hỏi mở trong mục 7.
- Phân tích tác động của thay đổi.
- Đề xuất phương án nếu quyết định chưa được xác nhận.
- Chờ người dùng xác nhận đối với thay đổi có ảnh hưởng lớn.
- Cập nhật Decision Register sau khi quyết định được xác nhận.

## 9.2. Sau khi hoàn thành task

Agent phải báo cáo:

- Task đã thực hiện.
- Các file đã thêm, sửa hoặc xóa.
- Nội dung thay đổi.
- Kết quả kiểm thử hoặc xác minh.
- Các quyết định được áp dụng.
- Câu hỏi mở mới hoặc đã giải quyết.
- Các công việc còn tồn đọng.

---

# 10. NGUYÊN TẮC BẢO TOÀN BỐI CẢNH DỰ ÁN

1. Không tự ý thay đổi mục tiêu và phạm vi dự án.
2. Không tự ý thay đổi công nghệ đã được xác nhận.
3. Không tự ý thay đổi mã định danh Module, Use Case, Decision hoặc Open Question.
4. Không tự ý thêm nghiệp vụ chưa được xác nhận.
5. Không tự ý đánh dấu tài liệu là Approved hoặc Completed.
6. Không coi nội dung đề xuất là quyết định chính thức.
7. Không xóa hoặc viết lại lịch sử CHANGELOG.
8. Không sử dụng dữ liệu giả để kết luận về nghiệp vụ thực tế.
9. Không bỏ qua yêu cầu bảo mật và phân quyền dữ liệu.
10. Không để AI tự đưa ra quyết định hành chính thay cho người có thẩm quyền.
11. Không tự ý kế thừa các quyết định từ phiên bản hoặc dự án cũ.
12. Mọi thay đổi có ảnh hưởng đến kiến trúc, dữ liệu hoặc nghiệp vụ phải được ghi nhận và truy vết.

---

# 11. QUAN HỆ GIỮA CÁC FILE QUẢN LÝ DỰ ÁN

| File | Vai trò chính |
|---|---|
| `AGENTS.md` | Quy định cách Agent phải làm việc |
| `CLAUDE.md` | Lưu trữ bối cảnh, lịch sử và trạng thái dự án |
| `README.md` | Giới thiệu và hướng dẫn sử dụng dự án |
| `DECISION_REGISTER.md` | Theo dõi các quyết định đã xác nhận |
| `OPEN_QUESTIONS.md` | Theo dõi vấn đề chưa được xác nhận |
| `ARCHITECTURE.md` | Mô tả kiến trúc hệ thống |
| `REQUIREMENTS.md` | Lưu trữ yêu cầu hệ thống |
| `FUNCTION_LIST.md` | Quản lý danh sách chức năng |
| `USE_CASES.md` | Quản lý các Use Case |
| `DATABASE_DESIGN.md` | Quản lý thiết kế cơ sở dữ liệu |

`CLAUDE.md` là tài liệu tổng hợp bối cảnh và trạng thái. Các tài liệu chuyên môn mới là nơi lưu trữ nội dung chi tiết tương ứng.

Khi nội dung của một quyết định hoặc yêu cầu được thay đổi, Agent phải cập nhật tài liệu chuyên môn liên quan và đồng bộ trạng thái trong `CLAUDE.md`.

---

**Kết thúc tài liệu CLAUDE.md – SAMS AI.**
