# ARCHITECTURE.md – SAMS AI

Tài liệu mô tả kiến trúc kỹ thuật của hệ thống SAMS AI, được sử dụng làm căn cứ cho việc phân tích, thiết kế, phát triển, tích hợp và bảo trì hệ thống trong các Phase tiếp theo.

Tài liệu dành cho Developer, Technical Lead và AI Agent tham gia phát triển dự án.

**Nguyên tắc:** Kiến trúc trong tài liệu này là kiến trúc mục tiêu được xác định dựa trên các quyết định công nghệ đã thống nhất. Những thành phần chưa được phê duyệt phải được đánh dấu rõ ràng, không được tự ý triển khai như một quyết định chính thức.

Quy ước thiết kế cơ sở dữ liệu chi tiết sẽ được trình bày trong `DB_CONVENTIONS.md` và `DATABASE_DESIGN.md`.

---

# 1. TỔNG QUAN KIẾN TRÚC

## 1.1. Giới thiệu hệ thống

SAMS AI (Smart Academic Management System) là hệ thống quản lý đào tạo đại học tích hợp trí tuệ nhân tạo, được xây dựng nhằm quản lý tập trung các hoạt động đào tạo, học tập và hỗ trợ ra quyết định trong môi trường đại học.

Hệ thống được phát triển theo mô hình Web Application, bao gồm các thành phần chính:

- Frontend: Giao diện người dùng.
- Backend API: Xử lý nghiệp vụ và cung cấp API.
- AI Backend: Xử lý các chức năng trí tuệ nhân tạo.
- Database: Lưu trữ dữ liệu hệ thống.
- External Services: Các dịch vụ bên ngoài khi cần thiết.

## 1.2. Công nghệ tổng thể

| Thành phần | Công nghệ | Trạng thái |
|---|---|---|
| Frontend | ReactJS | Confirmed |
| Frontend Language | TypeScript | Confirmed |
| CSS Framework | TailwindCSS | Confirmed |
| UI Component Library | Ant Design | Confirmed |
| Frontend Build Tool | Chưa xác nhận | Pending Decision |
| Backend | ASP.NET Core Web API | Confirmed |
| Backend Language | C# | Confirmed |
| Framework | .NET 11 | Confirmed |
| ORM | Entity Framework Core | Confirmed |
| Database | Microsoft SQL Server Express | Confirmed |
| Database Management | SQL Server Management Studio | Confirmed |
| AI Backend | Python + FastAPI | Accepted Direction |
| Backend Architecture | Modular Monolith | Confirmed |
| Backend Layers | Domain / Application / Infrastructure / API | Confirmed |
| Authentication | JWT | Proposed |
| Authorization | RBAC | Proposed |
| Cache | Redis | Proposed |
| Containerization | Docker | Pending Decision |
| Monitoring | Prometheus + Grafana | Proposed |

**Lưu ý về Framework:** Dự án dùng .NET 11 (DEC-012, thay DEC-004). Bản STS, hỗ trợ đến ngày 14/11/2028.

## 1.3. Kiến trúc tổng thể

```text
                         USERS
                           |
                           v
                 +-------------------+
                 |    FRONTEND       |
                 | React + TypeScript|
                 | Tailwind + AntD   |
                 +-------------------+
                           |
                     HTTPS / REST
                           |
                           v
                 +-------------------+
                 |    BACKEND API    |
                 | ASP.NET Core      |
                 | Web API           |
                 +-------------------+
                           |
             +-------------+-------------+
             |                           |
             v                           v
    +-------------------+       +-------------------+
    | BUSINESS MODULES  |       |   AI INTEGRATION  |
    |                   |       |                   |
    | Student           |       | AI Client         |
    | Lecturer          |       | Request/Response  |
    | Training          |       | Validation        |
    | Course            |       | Access Control    |
    | Registration      |       +-------------------+
    | Timetable         |                  |
    | Grade             |            Internal API
    | Academic Progress |                  |
    | Reporting         |                  v
    +-------------------+       +-------------------+
             |                  |    AI BACKEND     |
             |                  | Python + FastAPI  |
             |                  +-------------------+
             |                            |
             v                 +----------+----------+
    +-------------------+      |          |          |
    |     DATABASE      |      v          v          v
    | SQL Server Express|  Timetable  Chatbot   Analytics
    +-------------------+  Optimize   / RAG     / ML
```

## 1.4. Nguyên tắc kiến trúc

1. Phân tách rõ trách nhiệm giữa Frontend, Backend API, AI Backend và Database.
2. Backend là thành phần chịu trách nhiệm chính đối với các nghiệp vụ đào tạo.
3. AI Backend chỉ thực hiện các tác vụ AI và trả về kết quả cho Backend.
4. Không cho phép Frontend truy cập trực tiếp Database.
5. Không cho phép AI Backend tự ý thay đổi dữ liệu nghiệp vụ quan trọng mà không thông qua cơ chế kiểm soát của Backend.
6. Các module nghiệp vụ phải có ranh giới trách nhiệm rõ ràng.
7. Hạn chế phụ thuộc trực tiếp giữa các module.
8. Dữ liệu phải được kiểm tra tính hợp lệ trước khi lưu trữ.
9. Các chức năng phải tuân thủ cơ chế xác thực và phân quyền được phê duyệt.
10. Các quyết định về kiến trúc phải được ghi nhận trong `DECISION_REGISTER.md`.

---

# 2. BACKEND ARCHITECTURE

## 2.1. Tổng quan

Backend sử dụng ASP.NET Core Web API với ngôn ngữ C# và kiến trúc Modular Monolith.

Backend được tổ chức thành bốn tầng chính:

1. Domain.
2. Application.
3. Infrastructure.
4. API.

Mục tiêu của cách tổ chức này là phân tách nghiệp vụ, logic ứng dụng, truy cập hạ tầng và giao tiếp HTTP.

## 2.2. Cấu trúc Solution dự kiến

```text
SAMS_AI.sln
|
+-- src/
|   |
|   +-- SAMS.AI.Domain/
|   |   +-- Entities/
|   |   +-- ValueObjects/
|   |   +-- Enums/
|   |   +-- Constants/
|   |   +-- Exceptions/
|   |   +-- Interfaces/
|   |
|   +-- SAMS.AI.Application/
|   |   +-- Common/
|   |   |   +-- Interfaces/
|   |   |   +-- Behaviors/
|   |   |   +-- Exceptions/
|   |   |   +-- Models/
|   |   |
|   |   +-- Modules/
|   |   |   +-- Students/
|   |   |   +-- Lecturers/
|   |   |   +-- Training/
|   |   |   +-- Courses/
|   |   |   +-- Registration/
|   |   |   +-- Timetable/
|   |   |   +-- Grades/
|   |   |   +-- AcademicProgress/
|   |   |   +-- Advising/
|   |   |   +-- Reporting/
|   |   |
|   |   +-- DependencyInjection.cs
|   |
|   +-- SAMS.AI.Infrastructure/
|   |   +-- Persistence/
|   |   |   +-- Context/
|   |   |   +-- Configurations/
|   |   |   +-- Migrations/
|   |   |   +-- Seed/
|   |   |
|   |   +-- Repositories/
|   |   +-- ExternalServices/
|   |   +-- AI/
|   |   +-- Logging/
|   |   +-- DependencyInjection.cs
|   |
|   +-- SAMS.AI.API/
|       +-- Controllers/
|       +-- Middleware/
|       +-- Filters/
|       +-- Extensions/
|       +-- Configuration/
|       +-- Program.cs
|
+-- tests/
|   +-- SAMS.AI.Domain.Tests/
|   +-- SAMS.AI.Application.Tests/
|   +-- SAMS.AI.Infrastructure.Tests/
|   +-- SAMS.AI.API.Tests/
|
+-- docs/
+-- Database/
+-- Client/
+-- AI/
+-- AGENTS.md
+-- CLAUDE.md
+-- README.md
```

**Lưu ý:**

- Đây là cấu trúc Solution mục tiêu, không khẳng định các thư mục và project đã tồn tại.
- Tên project và namespace có thể được điều chỉnh trong quá trình khởi tạo Solution nhưng phải thống nhất trước khi triển khai diện rộng.
- Các module chỉ được bổ sung khi phạm vi nghiệp vụ được xác nhận.
- Không tạo project riêng cho từng module nếu chưa có lý do kiến trúc phù hợp.

## 2.3. Các tầng và chiều phụ thuộc

```text
             +----------------------+
             |          API         |
             +----------------------+
                        |
                        v
             +----------------------+
             |     Application      |
             +----------------------+
                        |
                        v
             +----------------------+
             |        Domain        |
             +----------------------+

             Infrastructure
                    |
                    +----> Application
                    |
                    +----> Domain
```

Chiều phụ thuộc logic:

- API phụ thuộc Application.
- Infrastructure phụ thuộc Application và Domain.
- Application phụ thuộc Domain.
- Domain không phụ thuộc các tầng bên ngoài.

| Project | Được phép tham chiếu | Không được tham chiếu |
|---|---|---|
| Domain | Các thư viện nền tảng cần thiết | Application, Infrastructure, API |
| Application | Domain | Infrastructure, API |
| Infrastructure | Application, Domain | API |
| API | Application, Infrastructure (đăng ký DI) | Không truy cập trực tiếp nghiệp vụ nội bộ của Infrastructure |

**Quy tắc quan trọng:**

- Domain không được chứa logic truy cập Database.
- Application không được trực tiếp khởi tạo DbContext.
- Application không được tham chiếu trực tiếp Repository implementation.
- Infrastructure triển khai các interface được định nghĩa ở tầng phù hợp.
- API không được chứa logic nghiệp vụ phức tạp.
- Controller chỉ tiếp nhận request, gọi Application và trả response.
- Không được tạo dependency ngược từ Domain hoặc Application lên API.

## 2.4. Domain Layer

Domain chịu trách nhiệm mô hình hóa nghiệp vụ cốt lõi của hệ thống.

Thành phần:

| Thành phần | Trách nhiệm |
|---|---|
| Entities | Mô hình hóa đối tượng nghiệp vụ |
| ValueObjects | Biểu diễn các giá trị nghiệp vụ |
| Enums | Định nghĩa các trạng thái và loại nghiệp vụ |
| Constants | Các hằng số nghiệp vụ |
| Exceptions | Các ngoại lệ thuộc Domain |
| Interfaces | Các hợp đồng nghiệp vụ hoặc trừu tượng cần thiết |

Ví dụ Entity dự kiến:

- Student.
- Lecturer.
- Faculty.
- Department.
- AcademicYear.
- Semester.
- Course.
- Curriculum.
- CourseSection.
- CourseRegistration.
- Timetable.
- Grade.
- AcademicRecord.

Các Entity trên là ví dụ định hướng, không phải danh sách bảng Database chính thức.

**Nguyên tắc:**

- Entity phải bảo vệ tính hợp lệ của trạng thái nghiệp vụ.
- Không đặt logic HTTP trong Domain.
- Không đặt logic EF Core trong Domain.
- Không đưa cấu hình kết nối Database vào Domain.
- Không sử dụng DTO API làm Entity nghiệp vụ.

## 2.5. Application Layer

Application chịu trách nhiệm điều phối các Use Case và thực hiện quy trình nghiệp vụ của hệ thống.

Cấu trúc một module có thể tổ chức theo hướng:

```text
Modules/
|
+-- Students/
|   +-- Commands/
|   |   +-- CreateStudent/
|   |   +-- UpdateStudent/
|   |
|   +-- Queries/
|   |   +-- GetStudentById/
|   |   +-- GetStudents/
|   |
|   +-- DTOs/
|   +-- Validators/
|   +-- Interfaces/
|
+-- Courses/
+-- Registration/
+-- Timetable/
+-- Grades/
```

Các thành phần:

| Thành phần | Trách nhiệm |
|---|---|
| Commands | Thực hiện các nghiệp vụ thay đổi dữ liệu |
| Queries | Truy vấn và trả về dữ liệu |
| DTOs | Đối tượng truyền dữ liệu |
| Validators | Kiểm tra tính hợp lệ của đầu vào |
| Interfaces | Khai báo hợp đồng dịch vụ và truy cập hạ tầng |
| Handlers/Services | Điều phối việc thực hiện Use Case |

Có thể áp dụng CQRS ở mức tổ chức Command và Query khi phù hợp. Việc sử dụng MediatR hoặc thư viện tương tự chưa được xác nhận.

**Nguyên tắc:**

- Một Use Case phải có trách nhiệm rõ ràng.
- Không đưa logic nghiệp vụ vào Controller.
- Không để Application phụ thuộc vào implementation cụ thể của Database.
- Kiểm tra quyền nghiệp vụ và điều kiện thực hiện trước khi thay đổi dữ liệu.
- Các thao tác liên quan nhiều dữ liệu phải có cơ chế bảo đảm tính nhất quán.

## 2.6. Infrastructure Layer

Infrastructure chịu trách nhiệm triển khai các kết nối với hệ thống bên ngoài và các công nghệ lưu trữ.

Cấu trúc dự kiến:

```text
SAMS.AI.Infrastructure/
|
+-- Persistence/
|   +-- Context/
|   |   +-- ApplicationDbContext.cs
|   |
|   +-- Configurations/
|   +-- Migrations/
|   +-- Seed/
|
+-- Repositories/
|
+-- ExternalServices/
|
+-- AI/
|   +-- AIClient/
|   +-- Contracts/
|   +-- Configuration/
|
+-- Logging/
|
+-- DependencyInjection.cs
```

Các trách nhiệm:

- Triển khai EF Core.
- Quản lý DbContext.
- Cấu hình Entity và quan hệ dữ liệu.
- Thực hiện Repository khi có nhu cầu.
- Giao tiếp với AI Backend.
- Tích hợp các dịch vụ bên ngoài.
- Triển khai các dịch vụ kỹ thuật như logging và lưu trữ.

Infrastructure không được tự ý chứa các quy tắc nghiệp vụ cốt lõi.

## 2.7. API Layer

API là tầng giao tiếp giữa Frontend và Backend.

Cấu trúc:

```text
SAMS.AI.API/
|
+-- Controllers/
|   +-- StudentsController.cs
|   +-- CoursesController.cs
|   +-- RegistrationController.cs
|   +-- TimetableController.cs
|   +-- GradesController.cs
|
+-- Middleware/
|   +-- ExceptionHandlingMiddleware.cs
|
+-- Filters/
|
+-- Extensions/
|
+-- Configuration/
|
+-- Program.cs
```

Quy tắc:

- Controller chỉ xử lý giao tiếp HTTP.
- Không truy cập trực tiếp DbContext để thực hiện nghiệp vụ.
- Không đặt thuật toán AI trong Controller.
- Không trả Entity Database trực tiếp ra Frontend.
- Sử dụng Request DTO và Response DTO.
- Kiểm tra dữ liệu đầu vào.
- Xử lý lỗi thống nhất.
- Có cơ chế xác thực và phân quyền theo thiết kế được phê duyệt.

### API Route Convention

Định dạng:

```text
/api/v1/{resource}
```

Ví dụ định hướng:

```http
GET    /api/v1/students
GET    /api/v1/students/{id}
POST   /api/v1/students
PUT    /api/v1/students/{id}
DELETE /api/v1/students/{id}

GET    /api/v1/courses
POST   /api/v1/course-registrations

GET    /api/v1/timetable
POST   /api/v1/timetable/optimization
```

Danh sách route chính thức phải được xác định trong `API_SPECIFICATION.md`.

### API Response Convention

Đề xuất cấu trúc response thống nhất:

```json
{
  "success": true,
  "message": "Request completed successfully.",
  "data": {},
  "errors": null
}
```

Đối với lỗi:

```json
{
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": [
    {
      "field": "studentCode",
      "message": "Student code is required."
    }
  ]
}
```

Đây là cấu trúc đề xuất. Cần xác nhận trong quá trình thiết kế API trước khi áp dụng đồng loạt.

## 2.8. Dependency Injection

Sử dụng Dependency Injection có sẵn trong ASP.NET Core.

Nguyên tắc:

- Đăng ký service tập trung theo từng tầng.
- Infrastructure cung cấp phương thức đăng ký dependency của nó.
- Application cung cấp phương thức đăng ký dependency của nó.
- API là điểm khởi tạo ứng dụng và gọi các phương thức đăng ký.
- Không sử dụng Service Locator làm cơ chế truy cập dependency mặc định.

Ví dụ định hướng:

```csharp
// Program.cs

builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration
);
```

Đoạn code trên là ví dụ kiến trúc, chưa phải code được xác minh từ repository.

---

# 3. DATABASE ARCHITECTURE

## 3.1. Công nghệ

| Thành phần | Công nghệ | Trạng thái |
|---|---|---|
| Database Engine | Microsoft SQL Server Express | Confirmed |
| Database Management | SQL Server Management Studio | Confirmed |
| ORM | Entity Framework Core | Confirmed |
| Database Access | EF Core | Confirmed |
| Schema Management | Chưa xác nhận đầy đủ | Pending Decision |
| Migration | EF Core Migrations hoặc phương án khác | Pending Decision |

## 3.2. Vai trò Database

Database chịu trách nhiệm lưu trữ dữ liệu nghiệp vụ và dữ liệu vận hành của hệ thống.

Các nhóm dữ liệu dự kiến:

- Thông tin tổ chức đào tạo.
- Tài khoản và người dùng.
- Hồ sơ sinh viên.
- Hồ sơ giảng viên.
- Chương trình đào tạo.
- Học phần và lớp học phần.
- Học kỳ và năm học.
- Đăng ký học phần.
- Thời khóa biểu.
- Kết quả học tập.
- Tiến độ học tập.
- Thông tin tư vấn học tập.
- Dữ liệu phục vụ báo cáo.
- Nhật ký hoạt động và hệ thống.

## 3.3. Nguyên tắc thiết kế

1. Mỗi bảng phải có mục đích nghiệp vụ rõ ràng.
2. Khóa chính và khóa ngoại phải được xác định rõ.
3. Ràng buộc dữ liệu cần được thiết kế phù hợp.
4. Các quan hệ phải bảo đảm tính toàn vẹn tham chiếu.
5. Hạn chế lưu trữ trùng lặp dữ liệu.
6. Có quy ước đặt tên thống nhất.
7. Có cơ chế quản lý dữ liệu tạo mới và cập nhật khi phù hợp.
8. Không xóa dữ liệu nghiệp vụ quan trọng tùy tiện.
9. Các truy vấn cần xem xét hiệu năng và chỉ mục.
10. Không lưu mật khẩu dạng văn bản thuần.

Chi tiết quy ước Database sẽ được quy định trong `DB_CONVENTIONS.md`.

## 3.4. Entity Framework Core

EF Core là ORM được lựa chọn để giao tiếp với SQL Server.

Các thành phần dự kiến:

```text
Persistence/
|
+-- Context/
|   +-- ApplicationDbContext.cs
|
+-- Configurations/
|   +-- StudentConfiguration.cs
|   +-- CourseConfiguration.cs
|
+-- Migrations/
|
+-- Seed/
```

Nguyên tắc:

- Sử dụng Fluent API khi cần cấu hình quan hệ và ràng buộc.
- Không đặt truy vấn Database trong Controller.
- Không để Application phụ thuộc trực tiếp vào DbContext.
- Kiểm soát migration trước khi áp dụng vào môi trường dùng chung.
- Không tự ý xóa hoặc viết lại migration đã được áp dụng trên môi trường có dữ liệu.
- Không sử dụng dữ liệu thử nghiệm trong môi trường Production.

## 3.5. Transaction và Data Integrity

Các nghiệp vụ có nhiều thao tác ghi dữ liệu cần được xem xét sử dụng transaction.

Ví dụ:

- Đăng ký học phần.
- Xác nhận kết quả đăng ký.
- Cập nhật kết quả học tập.
- Thay đổi phân công giảng dạy.
- Lưu phương án thời khóa biểu chính thức.

AI không được bỏ qua các ràng buộc dữ liệu và quy trình xác nhận nghiệp vụ.

---

# 4. FRONTEND ARCHITECTURE

## 4.1. Tổng quan

Frontend sử dụng ReactJS và TypeScript.

Giao diện được xây dựng theo hướng component-based architecture, hỗ trợ tái sử dụng thành phần giao diện và phân chia theo module nghiệp vụ.

| Thành phần | Công nghệ | Trạng thái |
|---|---|---|
| UI Framework | ReactJS | Confirmed |
| Language | TypeScript | Confirmed |
| CSS Framework | TailwindCSS | Confirmed |
| UI Component Library | Ant Design | Confirmed |
| Routing | Chưa xác nhận | Pending Decision |
| Server State | Chưa xác nhận | Pending Decision |
| Client State | Chưa xác nhận | Pending Decision |
| HTTP Client | Chưa xác nhận | Pending Decision |
| Build Tool | Chưa xác nhận | Pending Decision |
| Unit Testing | Chưa xác nhận | Pending Decision |

## 4.2. Cấu trúc thư mục dự kiến

```text
Client/
|
+-- src/
|   |
|   +-- app/
|   |   +-- App.tsx
|   |   +-- providers/
|   |   +-- routes/
|   |
|   +-- assets/
|   |
|   +-- components/
|   |   +-- common/
|   |   +-- layout/
|   |   +-- forms/
|   |   +-- tables/
|   |
|   +-- features/
|   |   +-- students/
|   |   +-- lecturers/
|   |   +-- training/
|   |   +-- courses/
|   |   +-- registration/
|   |   +-- timetable/
|   |   +-- grades/
|   |   +-- academic-progress/
|   |   +-- advising/
|   |   +-- reports/
|   |   +-- ai/
|   |
|   +-- services/
|   |   +-- api/
|   |
|   +-- hooks/
|   |
|   +-- types/
|   |
|   +-- utils/
|   |
|   +-- constants/
|   |
|   +-- styles/
|
+-- public/
+-- package.json
+-- tsconfig.json
```

Đây là cấu trúc mục tiêu, không phải xác nhận về cấu trúc repository hiện tại.

## 4.3. Nguyên tắc tổ chức Frontend

- Mỗi module nghiệp vụ được tổ chức trong `features/`.
- Component dùng chung đặt trong `components/`.
- API client tập trung trong `services/api/`.
- TypeScript được sử dụng để kiểm soát kiểu dữ liệu.
- Không gọi API trực tiếp từ các component UI thuần nếu có thể tách thành service hoặc hook.
- Không đặt logic nghiệp vụ quan trọng ở Frontend.
- Không lưu thông tin bí mật trong mã nguồn Frontend.
- Không giả định dữ liệu hiển thị đồng nghĩa với dữ liệu đã được Backend xác nhận.

## 4.4. UI Design

Ant Design được sử dụng làm thư viện component giao diện.

TailwindCSS được sử dụng để hỗ trợ bố cục và tùy chỉnh giao diện.

Nguyên tắc:

- Giao diện thống nhất giữa các module.
- Có khả năng tái sử dụng component.
- Hỗ trợ trạng thái loading, empty, error và success.
- Có xác nhận trước các thao tác ảnh hưởng dữ liệu quan trọng.
- Có thông báo rõ ràng khi thao tác thất bại.
- Hạn chế các thành phần giao diện trùng lặp.

## 4.5. Frontend API Communication

Frontend giao tiếp với Backend thông qua HTTP API.

Luồng tổng quát:

```text
Page / Component
       |
       v
Custom Hook / Feature Logic
       |
       v
API Service
       |
       v
HTTP Client
       |
       v
ASP.NET Core API
```

Quy tắc:

- Tách API service theo module.
- Không hard-code URL API ở nhiều nơi.
- Quản lý cấu hình API Base URL theo môi trường.
- Xử lý lỗi thống nhất.
- Có cơ chế xử lý trạng thái loading.
- Không tin tưởng dữ liệu đầu vào chỉ vì dữ liệu đã được kiểm tra tại Frontend.

---

# 5. AI BACKEND ARCHITECTURE

## 5.1. Tổng quan

AI Backend sử dụng Python và FastAPI, được tổ chức thành một dịch vụ riêng biệt với Backend nghiệp vụ.

Mục đích:

- Tách biệt xử lý AI khỏi nghiệp vụ chính.
- Cho phép phát triển và kiểm thử mô hình độc lập.
- Hỗ trợ thay đổi thuật toán mà không ảnh hưởng trực tiếp đến Backend chính.
- Hỗ trợ mở rộng các chức năng AI trong tương lai.

## 5.2. Cấu trúc thư mục dự kiến

```text
AI/
|
+-- app/
|   |
|   +-- main.py
|   |
|   +-- api/
|   |   +-- routes/
|   |   +-- schemas/
|   |
|   +-- core/
|   |   +-- config.py
|   |   +-- security.py
|   |
|   +-- modules/
|   |   +-- timetable/
|   |   |   +-- algorithms/
|   |   |   +-- services/
|   |   |   +-- schemas/
|   |   |
|   |   +-- chatbot/
|   |   |   +-- rag/
|   |   |   +-- services/
|   |   |   +-- prompts/
|   |   |
|   |   +-- recommendation/
|   |   |   +-- models/
|   |   |   +-- services/
|   |   |
|   |   +-- analytics/
|   |       +-- models/
|   |       +-- services/
|   |
|   +-- infrastructure/
|   |   +-- database/
|   |   +-- vector_store/
|   |   +-- external_services/
|   |
|   +-- shared/
|       +-- exceptions/
|       +-- utils/
|
+-- tests/
+-- requirements.txt
+-- README.md
```

Cấu trúc trên là cấu trúc mục tiêu. Việc lựa chọn các thư viện và hạ tầng cụ thể vẫn phải tuân thủ Decision Register.

## 5.3. Các nhóm chức năng AI

| Module | Trách nhiệm | Công nghệ định hướng |
|---|---|---|
| AI Timetable | Tối ưu hóa thời khóa biểu | OR-Tools CP-SAT |
| AI Chatbot | Hỗ trợ tra cứu và tư vấn | LLM, RAG |
| AI Recommendation | Đề xuất kế hoạch học tập | scikit-learn, XGBoost, LightGBM |
| AI Analytics | Phân tích và dự báo dữ liệu | ML, PyTorch khi phù hợp |

## 5.4. AI Timetable Optimization

Mục tiêu là xây dựng phương án thời khóa biểu đáp ứng các điều kiện nghiệp vụ và tối ưu việc sử dụng tài nguyên đào tạo.

Các dữ liệu đầu vào có thể bao gồm:

- Danh sách lớp học phần.
- Giảng viên.
- Phòng học.
- Sức chứa phòng.
- Khung giờ học.
- Các ràng buộc lịch.
- Các điều kiện phân bổ khác đã được xác nhận.

Luồng xử lý:

```text
Backend API
     |
     v
Validate Input
     |
     v
AI Timetable API
     |
     v
Build Optimization Model
     |
     v
Solve Constraints
     |
     v
Generate Timetable Options
     |
     v
Return Result
     |
     v
Backend Validate Result
     |
     v
Authorized User Review
     |
     v
Save Approved Timetable
```

Nguyên tắc:

- Các ràng buộc cứng phải được bảo đảm.
- Các mục tiêu tối ưu phải được xác định rõ.
- Không trả phương án vi phạm ràng buộc cứng như một phương án hợp lệ.
- Phải phân biệt phương án AI đề xuất với thời khóa biểu chính thức.
- Người có thẩm quyền phải xác nhận trước khi phương án trở thành dữ liệu chính thức.

## 5.5. AI Academic Chatbot

Chatbot hỗ trợ tra cứu và giải đáp thông tin liên quan đến đào tạo.

Kiến trúc định hướng:

```text
User
 |
 v
Frontend Chat UI
 |
 v
Backend API
 |
 | Authentication / Authorization
 |
 v
AI Backend
 |
 v
Query Processing
 |
 v
Retrieve Relevant Documents
 |
 v
LLM Generation
 |
 v
Response + Sources
 |
 v
Backend API
 |
 v
Frontend
```

Nếu triển khai RAG, hệ thống cần có:

- Tài liệu nguồn được quản lý.
- Quy trình xử lý và chia nhỏ tài liệu.
- Embedding.
- Vector Database.
- Retrieval.
- Context Assembly.
- LLM Generation.
- Citation hoặc thông tin nguồn khi có thể.

Nguyên tắc:

- Chatbot không được truy cập dữ liệu vượt quyền người dùng.
- Câu trả lời cần phân biệt thông tin có nguồn và nội dung suy luận.
- Không được tự tạo ra quy chế hoặc quy định đào tạo.
- Không trả lời chắc chắn khi không có đủ dữ liệu.
- Cần kiểm soát nội dung đầu vào và đầu ra của mô hình.

Việc lựa chọn Vector Database và LLM cụ thể vẫn là vấn đề cần xác nhận.

## 5.6. AI Study Plan Recommendation

Mục tiêu là phân tích dữ liệu học tập và đề xuất kế hoạch phù hợp với điều kiện đào tạo.

Các yếu tố đầu vào dự kiến:

- Chương trình đào tạo.
- Các học phần đã hoàn thành.
- Kết quả học tập.
- Học phần tiên quyết.
- Học phần còn thiếu.
- Điều kiện đăng ký.
- Kế hoạch đào tạo theo học kỳ.

Luồng xử lý:

```text
Student Academic Data
          |
          v
Data Validation
          |
          v
Feature Processing
          |
          v
Recommendation Model
          |
          v
Generate Suggestions
          |
          v
Business Rule Validation
          |
          v
Recommendation Result
          |
          v
Student / Academic Advisor
```

Nguyên tắc:

- Đề xuất phải phù hợp với điều kiện tiên quyết.
- Không đề xuất học phần không đủ điều kiện đăng ký như một lựa chọn hợp lệ.
- Phải phân biệt khuyến nghị với kế hoạch học tập chính thức.
- Có thể giải thích các yếu tố ảnh hưởng đến đề xuất.

## 5.7. AI Academic Analytics

Chức năng phân tích dữ liệu phục vụ quản lý và theo dõi đào tạo.

Các nhiệm vụ dự kiến:

- Phân tích kết quả học tập.
- Phân tích xu hướng học tập.
- Dự báo nguy cơ gặp khó khăn trong học tập.
- Phân tích tỷ lệ hoàn thành học phần.
- Hỗ trợ tổng hợp dữ liệu theo khoa, ngành và học kỳ.

Nguyên tắc:

- Không coi kết quả dự báo là kết luận chính thức.
- Cần kiểm tra chất lượng và độ đầy đủ của dữ liệu.
- Phân biệt dữ liệu quan sát được với kết quả dự đoán.
- Các cảnh báo AI cần có cơ sở và khả năng kiểm tra.
- Không tự động áp dụng hình thức xử lý hành chính dựa trên dự đoán của AI.

---

# 6. GIAO TIẾP GIỮA BACKEND VÀ AI BACKEND

## 6.1. Mô hình giao tiếp

Backend API giao tiếp với AI Backend thông qua API nội bộ.

```text
+----------------------+
|       FRONTEND       |
+----------------------+
           |
           v
+----------------------+
|     BACKEND API      |
|                      |
| - Authentication     |
| - Authorization      |
| - Business Validation|
| - AI Integration     |
+----------------------+
           |
           | Internal HTTP API
           v
+----------------------+
|      AI BACKEND      |
|                      |
| - Timetable          |
| - Chatbot            |
| - Recommendation     |
| - Analytics          |
+----------------------+
```

## 6.2. Nguyên tắc giao tiếp

- Frontend không gọi trực tiếp AI Backend.
- Backend chịu trách nhiệm xác thực và phân quyền người dùng.
- Backend kiểm tra dữ liệu trước khi gửi yêu cầu AI.
- AI Backend chỉ nhận dữ liệu cần thiết cho tác vụ.
- Kết quả trả về phải được Backend kiểm tra.
- Không để AI Backend tự ý quyết định quyền truy cập dữ liệu.
- Các lỗi từ AI Backend phải được xử lý và chuyển đổi phù hợp trước khi trả về Frontend.

## 6.3. API Contract

Request và Response giữa Backend và AI Backend phải được định nghĩa rõ ràng.

Ví dụ request tối giản:

```json
{
  "requestId": "example-request-id",
  "task": "timetable-optimization",
  "data": {}
}
```

Ví dụ response:

```json
{
  "requestId": "example-request-id",
  "success": true,
  "data": {},
  "metadata": {
    "modelVersion": null,
    "processingTimeMs": 0
  },
  "errors": null
}
```

Đây là ví dụ minh họa, chưa phải API Contract chính thức.

## 6.4. Xử lý lỗi và thời gian chờ

Cần có phương án xử lý:

- AI Backend không khả dụng.
- Request hết thời gian chờ.
- Dữ liệu đầu vào không hợp lệ.
- Mô hình không tạo được kết quả.
- Kết quả AI không đáp ứng ràng buộc nghiệp vụ.
- Lỗi từ dịch vụ LLM hoặc hệ thống bên ngoài.

Đối với tác vụ chạy lâu, cần xem xét cơ chế xử lý bất đồng bộ và trạng thái tác vụ. Việc lựa chọn hàng đợi hoặc Background Jobs đang chờ quyết định riêng.

---

# 7. SECURITY ARCHITECTURE

## 7.1. Nguyên tắc chung

Bảo mật được áp dụng xuyên suốt Frontend, Backend, AI Backend và Database.

Các nguyên tắc:

1. Không lưu mật khẩu dạng văn bản thuần.
2. Không đưa thông tin bí mật vào Git.
3. Không trả thông tin nội bộ hoặc Stack Trace cho người dùng.
4. Kiểm tra quyền truy cập ở Backend.
5. Giới hạn quyền truy cập Database.
6. Kiểm soát dữ liệu gửi đến AI.
7. Ghi nhận các hoạt động quan trọng.
8. Bảo vệ API khỏi các request không hợp lệ.
9. Hạn chế việc tiết lộ thông tin cá nhân.
10. Không để AI vượt qua cơ chế phân quyền.

## 7.2. Authentication

Cơ chế xác thực người dùng chưa được xác nhận cuối cùng.

JWT đang là phương án đề xuất.

Trước khi triển khai cần xác định:

- Cơ chế đăng nhập.
- Cơ chế phát hành và xác thực token.
- Thời gian sống của token.
- Cơ chế refresh token nếu cần.
- Cơ chế đăng xuất và thu hồi phiên.
- Các yêu cầu bảo vệ thông tin xác thực.

## 7.3. Authorization

RBAC đang là phương án đề xuất.

Các nhóm người dùng dự kiến bao gồm:

- System Administrator.
- Academic Affairs Officer.
- Faculty/Department Manager.
- Lecturer.
- Student.
- Academic Advisor.
- Finance Officer.
- Admissions Officer.

Danh sách này cần được xác nhận trong tài liệu yêu cầu và phân tích Actor.

Phân quyền cần xem xét:

- Quyền theo chức năng.
- Quyền theo vai trò.
- Phạm vi dữ liệu.
- Phạm vi đơn vị đào tạo.
- Quyền xem, thêm, sửa và xóa dữ liệu.

## 7.4. AI Security

- Không gửi mật khẩu, token hoặc secret đến mô hình AI.
- Chỉ gửi dữ liệu cần thiết.
- Kiểm tra quyền trước khi truy xuất dữ liệu.
- Kiểm soát nội dung người dùng cung cấp cho chatbot.
- Không để LLM tự thực thi thao tác nghiệp vụ không được cho phép.
- Không tin tưởng tuyệt đối vào nội dung do mô hình tạo ra.

---

# 8. LOGGING, ERROR HANDLING VÀ MONITORING

## 8.1. Logging

Hệ thống cần ghi nhận:

- Lỗi ứng dụng.
- Lỗi API.
- Lỗi Database.
- Lỗi giao tiếp AI Backend.
- Các hoạt động nghiệp vụ quan trọng.
- Các thao tác quản trị quan trọng.

Không ghi log mật khẩu, access token hoặc thông tin bí mật.

Công nghệ Logging cụ thể cần được xác nhận trong giai đoạn triển khai.

## 8.2. Error Handling

Backend cần có cơ chế xử lý lỗi tập trung.

Phân loại lỗi:

| Loại lỗi | Mô tả |
|---|---|
| Validation Error | Dữ liệu đầu vào không hợp lệ |
| Business Error | Vi phạm quy tắc nghiệp vụ |
| Authentication Error | Không xác thực được |
| Authorization Error | Không đủ quyền truy cập |
| Not Found | Không tìm thấy dữ liệu |
| Infrastructure Error | Lỗi hạ tầng hoặc kết nối |
| External Service Error | Lỗi từ dịch vụ bên ngoài |
| Internal Server Error | Lỗi hệ thống không dự kiến |

Không trả Stack Trace hoặc thông tin nội bộ cho người dùng.

## 8.3. Monitoring

Prometheus và Grafana đang là công nghệ đề xuất.

Các chỉ số có thể theo dõi:

- API response time.
- HTTP error rate.
- Database connection.
- CPU và Memory.
- AI request latency.
- AI task success rate.
- Background task status nếu triển khai.

---

# 9. TESTING ARCHITECTURE

## 9.1. Các cấp độ kiểm thử

| Loại kiểm thử | Phạm vi |
|---|---|
| Unit Test | Kiểm thử logic độc lập |
| Integration Test | Kiểm thử sự tương tác giữa các thành phần |
| API Test | Kiểm thử API |
| Database Test | Kiểm thử truy cập và ràng buộc dữ liệu |
| AI Test | Kiểm thử thuật toán và mô hình AI |
| End-to-End Test | Kiểm thử luồng nghiệp vụ toàn hệ thống |
| Performance Test | Kiểm thử hiệu năng |

## 9.2. Backend Testing

Các nội dung cần kiểm thử:

- Domain rules.
- Application Use Cases.
- Validation.
- Repository và EF Core.
- API response.
- Authentication và Authorization.
- Transaction và Data Integrity.

xUnit đang là công nghệ đề xuất, chưa phải quyết định cuối cùng.

## 9.3. Frontend Testing

Các nội dung cần kiểm thử:

- Component rendering.
- Form validation.
- API integration.
- State management.
- Route protection.
- User interaction.

Framework kiểm thử Frontend sẽ được xác nhận riêng.

## 9.4. AI Testing

Các nội dung cần kiểm thử:

- Tính hợp lệ của dữ liệu đầu vào.
- Độ chính xác của kết quả.
- Khả năng đáp ứng ràng buộc.
- Hiệu năng xử lý.
- Khả năng giải thích.
- Độ ổn định khi dữ liệu thay đổi.
- Các tình huống không có kết quả hợp lệ.

Không đánh giá mô hình chỉ bằng một ví dụ chạy thành công.

---

# 10. DEPLOYMENT ARCHITECTURE

## 10.1. Môi trường triển khai

Dự kiến có các môi trường:

| Môi trường | Mục đích |
|---|---|
| Development | Phát triển và kiểm thử cục bộ |
| Testing | Kiểm thử tích hợp |
| Production | Vận hành chính thức |

## 10.2. Sơ đồ triển khai mục tiêu

```text
                   CLIENT
                     |
                     v
              HTTPS / Browser
                     |
                     v
              +-------------+
              |  FRONTEND   |
              | React App   |
              +-------------+
                     |
                     v
              +-------------+
              | BACKEND API |
              | ASP.NET Core|
              +-------------+
                  |      |
                  |      |
                  v      v
             +------+  +----------+
             | SQL  |  | AI SERVER|
             |Server|  | FastAPI  |
             +------+  +----------+
```

## 10.3. Containerization

Docker là phương án đang được xem xét.

Chưa mặc định sử dụng Docker trong toàn bộ quy trình triển khai cho đến khi có quyết định chính thức.

## 10.4. Configuration Management

- Cấu hình phải được phân tách theo môi trường.
- Không commit connection string chứa mật khẩu.
- Không commit API Key.
- Sử dụng biến môi trường hoặc hệ thống quản lý secret phù hợp.
- Cấu hình AI Backend phải được quản lý độc lập.
- Không hard-code URL môi trường Production trong mã nguồn.

---

# 11. QUY ƯỚC CODE VÀ NAMING

## 11.1. Backend – C#

Áp dụng quy ước phổ biến của C#:

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class | PascalCase | StudentService |
| Interface | IPascalCase | IStudentRepository |
| Method | PascalCase | GetStudentByIdAsync |
| Property | PascalCase | StudentCode |
| Private field | _camelCase | _studentRepository |
| Constant | PascalCase | MaxRegistrationCount |
| Parameter | camelCase | studentId |
| Namespace | PascalCase | SAMS.AI.Application |

## 11.2. Frontend – TypeScript

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Component | PascalCase | StudentList.tsx |
| Hook | camelCase, bắt đầu bằng use | useStudents.ts |
| Function | camelCase | getStudentById |
| Variable | camelCase | studentList |
| Interface/Type | PascalCase | StudentResponse |
| Constant | PascalCase hoặc UPPER_SNAKE_CASE theo ngữ cảnh | API_BASE_URL |
| Folder module | kebab-case | academic-progress |

## 11.3. AI Backend – Python

Áp dụng PEP 8:

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class | PascalCase | TimetableOptimizer |
| Function | snake_case | optimize_timetable |
| Variable | snake_case | student_data |
| Constant | UPPER_SNAKE_CASE | MAX_RETRIES |
| Module | snake_case | timetable_optimizer.py |
| Package | snake_case | academic_analytics |

## 11.4. Nguyên tắc chung

- Tên kỹ thuật sử dụng tiếng Anh.
- Nội dung giao diện sử dụng tiếng Việt theo yêu cầu sản phẩm.
- Không sử dụng nhiều quy ước đặt tên cho cùng một loại thành phần.
- Không tự ý đổi tên API hoặc Database object đã được sử dụng ở nhiều thành phần.
- Mọi thay đổi tên có ảnh hưởng phải được cập nhật trong tài liệu liên quan.

---

# 12. CHECKLIST: TRIỂN KHAI MỘT MODULE NGHIỆP VỤ

Ví dụ minh họa: Module quản lý sinh viên.

## 12.1. Phân tích yêu cầu

1. Xác định Actor.
2. Xác định Use Case.
3. Xác định Business Rules.
4. Xác định dữ liệu đầu vào và đầu ra.
5. Xác định quyền truy cập.
6. Xác định tiêu chí nghiệm thu.

## 12.2. Domain

1. Xây dựng Entity.
2. Xây dựng Value Object nếu cần.
3. Xây dựng Enum và các trạng thái.
4. Xây dựng quy tắc nghiệp vụ.
5. Kiểm thử Domain logic.

## 12.3. Application

1. Xây dựng Command hoặc Query.
2. Xây dựng Handler hoặc Application Service.
3. Xây dựng Request/Response DTO.
4. Xây dựng Validator.
5. Khai báo interface cần thiết.
6. Viết Unit Test.

## 12.4. Infrastructure

1. Cấu hình EF Core Entity.
2. Cấu hình quan hệ dữ liệu.
3. Triển khai Repository nếu cần.
4. Cập nhật Migration.
5. Kiểm tra truy vấn Database.
6. Viết Integration Test.

## 12.5. API

1. Xây dựng Controller.
2. Khai báo API Route.
3. Kiểm tra dữ liệu đầu vào.
4. Xử lý lỗi.
5. Kiểm tra quyền truy cập.
6. Kiểm thử API.

## 12.6. Frontend

1. Xây dựng TypeScript Types.
2. Xây dựng API Service.
3. Xây dựng Hooks hoặc Feature Logic.
4. Xây dựng Components.
5. Xây dựng Pages.
6. Kiểm thử giao diện.
7. Kiểm thử tích hợp API.

## 12.7. Hoàn tất

1. Build Backend.
2. Chạy Backend Tests.
3. Build Frontend.
4. Chạy Frontend Tests.
5. Kiểm tra tích hợp.
6. Cập nhật tài liệu.
7. Cập nhật CHANGELOG trong `CLAUDE.md`.

Các lệnh kiểm thử cụ thể sẽ được xác định theo Solution và package thực tế sau khi khởi tạo.

---

# 13. CÁC QUYẾT ĐỊNH KIẾN TRÚC CÒN MỞ

Các vấn đề sau phải được theo dõi trong `OPEN_QUESTIONS.md`.

**Cập nhật 2026-12-11:** OPEN-001 đến OPEN-012 đã chốt, xem `DECISION_REGISTER.md`.

| Open ID | Nội dung | Ảnh hưởng |
|---|---|---|
| OPEN-001 | Chiến lược nâng cấp .NET 8 | Backend và bảo mật |
| OPEN-002 | Lựa chọn Vector Database | AI Chatbot |
| OPEN-003 | Có sử dụng Redis hay không | Cache |
| OPEN-004 | Cơ chế Authentication | Bảo mật |
| OPEN-005 | Cơ chế Authorization | Phân quyền |
| OPEN-006 | Phạm vi dữ liệu theo vai trò | Bảo mật và nghiệp vụ |
| OPEN-007 | Giao tiếp Backend – AI Backend | Tích hợp |
| OPEN-008 | Background Jobs | Tác vụ nền |
| OPEN-009 | Docker và triển khai | DevOps |
| OPEN-010 | Logging và Monitoring | Vận hành |
| OPEN-011 | Quy ước Database | Dữ liệu |
| OPEN-012 | Tên file danh sách chức năng chính thức | Quản lý yêu cầu |

Không tự ý chuyển các quyết định Pending Decision thành Confirmed.

---

# 14. NGUYÊN TẮC THAY ĐỔI KIẾN TRÚC

Mọi thay đổi ảnh hưởng đến kiến trúc cần tuân thủ:

1. Phân tích lý do thay đổi.
2. Xác định phạm vi bị ảnh hưởng.
3. Phân tích ưu điểm và nhược điểm.
4. Xem xét tác động đến dữ liệu và mã nguồn hiện có.
5. Xác định khả năng tương thích.
6. Đề xuất phương án.
7. Chờ xác nhận nếu thay đổi ảnh hưởng đến quyết định đã chốt.
8. Cập nhật `DECISION_REGISTER.md`.
9. Cập nhật tài liệu kiến trúc.
10. Ghi nhận thay đổi trong `CLAUDE.md`.

Không được tự ý thay đổi kiến trúc chỉ vì một giải pháp khác có vẻ thuận tiện hơn trong một task riêng lẻ.

---

# 15. TÀI LIỆU LIÊN QUAN

| Tài liệu | Nội dung |
|---|---|
| `AGENTS.md` | Quy tắc bắt buộc dành cho Agent |
| `CLAUDE.md` | Bối cảnh, CHANGELOG và trạng thái dự án |
| `README.md` | Giới thiệu và hướng dẫn sử dụng |
| `REQUIREMENTS.md` | Đặc tả yêu cầu hệ thống |
| `FUNCTION_LIST.md` | Danh sách chức năng |
| `USE_CASES.md` | Đặc tả Use Case |
| `DATABASE_DESIGN.md` | Thiết kế cơ sở dữ liệu |
| `DB_CONVENTIONS.md` | Quy ước Database |
| `DECISION_REGISTER.md` | Quản lý quyết định |
| `OPEN_QUESTIONS.md` | Các vấn đề còn mở |
| `API_SPECIFICATION.md` | Đặc tả API |
| `AI_DESIGN.md` | Thiết kế chi tiết các thành phần AI |
| `TESTING_STRATEGY.md` | Chiến lược kiểm thử |

---

**Kết thúc tài liệu ARCHITECTURE.md – SAMS AI.**