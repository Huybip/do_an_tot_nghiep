# AGENTS.md – SAMS AI

## Quy tắc làm việc dành cho AI Agent và lập trình viên

File này chứa các **quy tắc bắt buộc** khi phân tích, thiết kế, phát triển, kiểm thử và bảo trì dự án SAMS AI.

Bối cảnh dự án, yêu cầu nghiệp vụ, quyết định kiến trúc, trạng thái triển khai và lịch sử thay đổi được quản lý trong các tài liệu tương ứng tại `README.md` và thư mục `docs/`.

**Mọi AI Agent phải đọc file `AGENTS.md` trước khi thực hiện bất kỳ task nào.** Đồng thời phải đọc các tài liệu liên quan trực tiếp đến task đang thực hiện.

---

## 1. Quy trình bắt buộc cho mọi task

### 1.1. Đọc tài liệu trước khi thực hiện

Trước khi thực hiện bất kỳ công việc nào, Agent phải:

1. Đọc `AGENTS.md` để nắm các quy tắc bắt buộc.
2. Đọc `README.md` để hiểu tổng quan dự án.
3. Đọc các tài liệu quyết định và trạng thái:
   - `docs/DECISION_REGISTER.md`: Các quyết định đã được xác nhận và đề xuất.
   - `docs/OPEN_QUESTIONS.md`: Các vấn đề đang chờ xác nhận.
   - `docs/ARCHITECTURE.md`: Kiến trúc hệ thống và công nghệ sử dụng.
   - `docs/DB_CONVENTIONS.md`: Quy ước thiết kế và triển khai cơ sở dữ liệu.
   - `docs/DS_CHUC_NANG.md`: Danh sách chức năng chính thức, nếu đã được xác nhận.
4. Đọc thêm tài liệu chuyên môn liên quan đến task:
   - Tài liệu yêu cầu nghiệp vụ.
   - Tài liệu Use Case và Actor.
   - Tài liệu thiết kế cơ sở dữ liệu.
   - Tài liệu API.
   - Tài liệu kiến trúc AI.
   - Tài liệu kiểm thử và triển khai.

Nếu tài liệu chưa tồn tại hoặc chưa có nội dung, Agent phải ghi nhận tình trạng đó. Không được giả định rằng tài liệu đã được phê duyệt.

### 1.2. Quyền phê duyệt quyết định

Các quyết định sau phải được người phụ trách dự án hoặc Tech Lead xác nhận trước khi triển khai:

- Thay đổi kiến trúc tổng thể.
- Thay đổi công nghệ hoặc framework.
- Thêm, gỡ hoặc thay thế package.
- Thay đổi cấu trúc cơ sở dữ liệu.
- Thay đổi hợp đồng API.
- Thay đổi phạm vi chức năng.
- Thay đổi phương pháp hoặc kiến trúc AI.
- Thay đổi cơ chế xác thực, phân quyền và bảo mật.
- Thay đổi cấu trúc thư mục hoặc quy ước lập trình có ảnh hưởng rộng.

Agent không được tự đưa ra quyết định cuối cùng đối với những vấn đề trên.

Khi phát hiện vấn đề chưa được xác nhận hoặc tài liệu mâu thuẫn:

1. Dừng phần triển khai bị ảnh hưởng.
2. Ghi vấn đề vào `docs/OPEN_QUESTIONS.md`.
3. Đánh số tiếp theo theo thứ tự hiện có.
4. Mỗi vấn đề phải có:
   - Mã câu hỏi.
   - Bối cảnh.
   - Các phương án có thể lựa chọn.
   - Ảnh hưởng của từng phương án.
   - Câu hỏi cần người phụ trách xác nhận.
   - Trạng thái xử lý.
5. Chờ xác nhận trước khi triển khai phần phụ thuộc vào quyết định đó.

Không được tự ý chọn một phương án rồi ghi nhận là quyết định chính thức.

### 1.3. Quy tắc xử lý task

- Một task phải có phạm vi rõ ràng và kết quả có thể kiểm tra.
- Không triển khai ngoài phạm vi được giao.
- Không tự ý mở rộng chức năng.
- Không tự ý thay đổi các chức năng đã hoàn thành.
- Không sửa các module không liên quan nếu không có lý do kỹ thuật được giải thích rõ ràng.
- Không code trước khi hoàn thành phân tích đối với task có ảnh hưởng đến nghiệp vụ, kiến trúc hoặc cơ sở dữ liệu.
- Nếu task phụ thuộc vào câu hỏi đang chờ xác nhận, không triển khai phần bị ảnh hưởng.

### 1.4. Cập nhật tài liệu sau mỗi task

Sau khi hoàn thành task có thay đổi nội dung dự án, Agent phải kiểm tra và cập nhật các tài liệu liên quan:

- `docs/DECISION_REGISTER.md` khi có quyết định mới đã được xác nhận.
- `docs/OPEN_QUESTIONS.md` khi phát sinh hoặc giải quyết câu hỏi.
- `docs/ARCHITECTURE.md` khi kiến trúc được thay đổi và phê duyệt.
- `docs/DB_CONVENTIONS.md` khi quy ước cơ sở dữ liệu được thay đổi và phê duyệt.
- Tài liệu yêu cầu, Use Case, API, AI và kiểm thử khi nội dung tương ứng thay đổi.
- `README.md` khi thông tin tổng quan, công nghệ hoặc hướng dẫn chạy dự án thay đổi.

Không được đánh dấu một chức năng là hoàn thành nếu chưa có bằng chứng triển khai và kiểm thử phù hợp.

---

## 2. Phạm vi và nguyên tắc phát triển

### 2.1. Phạm vi hệ thống

SAMS AI là hệ thống quản lý đào tạo tích hợp trí tuệ nhân tạo, phục vụ hoạt động quản lý đào tạo trong môi trường đại học.

Hệ thống có thể bao gồm các nhóm nghiệp vụ:

- Quản lý cơ cấu tổ chức.
- Quản lý khoa, bộ môn và ngành đào tạo.
- Quản lý chương trình đào tạo.
- Quản lý khóa tuyển sinh.
- Quản lý năm học và học kỳ.
- Quản lý lớp hành chính.
- Quản lý người học.
- Quản lý giảng viên.
- Quản lý học phần và lớp học phần.
- Quản lý đăng ký học phần.
- Quản lý thời khóa biểu.
- Quản lý kết quả học tập.
- Theo dõi tiến độ học tập.
- Quản lý các hoạt động đào tạo liên quan.

Danh sách trên chỉ mô tả phạm vi định hướng. Phạm vi chức năng chính thức phải căn cứ vào tài liệu yêu cầu và danh sách chức năng đã được phê duyệt.

### 2.2. Các nhóm tính năng AI

SAMS AI định hướng phát triển bốn nhóm tính năng AI chính:

1. **AI tối ưu thời khóa biểu**
   - Hỗ trợ xây dựng và tối ưu thời khóa biểu.
   - Xem xét các ràng buộc về phòng học, giảng viên, học phần và thời gian.
   - Hỗ trợ đánh giá các phương án thời khóa biểu.

2. **AI Chatbot hỗ trợ đào tạo**
   - Hỗ trợ giải đáp câu hỏi liên quan đến đào tạo.
   - Khai thác tài liệu và dữ liệu được cấp quyền.
   - Cung cấp câu trả lời có căn cứ từ nguồn dữ liệu phù hợp.

3. **AI gợi ý học phần và lộ trình học tập**
   - Hỗ trợ phân tích kết quả học tập.
   - Gợi ý học phần phù hợp.
   - Hỗ trợ xây dựng lộ trình học tập.
   - Cung cấp thông tin tham khảo cho người học và cán bộ phụ trách.

4. **AI phân tích dữ liệu đào tạo**
   - Phân tích dữ liệu đào tạo.
   - Phát hiện xu hướng và bất thường.
   - Hỗ trợ dự báo và cung cấp thông tin phục vụ quản lý.
   - Hỗ trợ ra quyết định dựa trên dữ liệu.

Các tính năng AI chỉ đóng vai trò hỗ trợ. Không được tự động thực hiện quyết định nghiệp vụ quan trọng khi chưa có quy định và cơ chế phê duyệt tương ứng.

### 2.3. Quy tắc phạm vi

- Mỗi chức năng chính thức phải có mã định danh nếu dự án đã ban hành danh sách mã chức năng.
- Không tự tạo mã chức năng thay thế mã đã được phê duyệt.
- Không tự ý gộp, tách, xóa hoặc đổi tên chức năng trong baseline.
- Không triển khai chức năng chưa được xác nhận thuộc phạm vi.
- Khi phát hiện chức năng thiếu hoặc yêu cầu mâu thuẫn, phải ghi vào `docs/OPEN_QUESTIONS.md`.

---

## 3. Công nghệ và kiến trúc hệ thống

### 3.1. Công nghệ đã được xác nhận

Agent phải tuân thủ các quyết định công nghệ đã được người phụ trách xác nhận:

| Thành phần | Công nghệ |
|---|---|
| Backend | ASP.NET Core Web API |
| Ngôn ngữ Backend | C# |
| Nền tảng .NET | .NET 11 |
| ORM | Entity Framework Core |
| Frontend | ReactJS |
| Ngôn ngữ Frontend | TypeScript |
| CSS | TailwindCSS |
| UI Library | Ant Design |
| Cơ sở dữ liệu | Microsoft SQL Server Express |
| Công cụ quản trị DB | SQL Server Management Studio (SSMS) |
| Kiến trúc Backend | Modular Monolith |
| Phân lớp Backend | Domain / Application / Infrastructure / API |
| AI Backend | Python và FastAPI theo định hướng kiến trúc đã xác nhận |

**Lưu ý về .NET:** Dự án dùng .NET 11 (DEC-012, thay DEC-004). .NET 11 là bản STS, hỗ trợ đến ngày 14/11/2028.

### 3.2. Công nghệ đề xuất chưa được xác nhận

Các công nghệ sau chỉ được sử dụng khi có quyết định phê duyệt phù hợp:

- JWT Authentication.
- Role-Based Access Control (RBAC).
- Redis.
- Docker.
- Prometheus.
- Grafana.
- Google OR-Tools CP-SAT.
- scikit-learn.
- XGBoost.
- LightGBM.
- PyTorch.
- LangChain.
- LangGraph.
- Vector Database.
- MLflow.
- DVC.
- Các thư viện và dịch vụ LLM bên ngoài.

Không được coi một công nghệ xuất hiện trong tài liệu đề xuất là công nghệ đã được phê duyệt.

### 3.3. Kiến trúc Backend

Backend sử dụng kiến trúc Modular Monolith kết hợp phân lớp:

`API → Application → Domain`

`Infrastructure → triển khai các giao diện do Application/Domain yêu cầu`

Quy tắc:

- API chịu trách nhiệm tiếp nhận HTTP request, xác thực đầu vào ở tầng phù hợp và trả response.
- Application xử lý luồng nghiệp vụ thông qua Use Case hoặc Application Service.
- Domain chứa mô hình nghiệp vụ, quy tắc nghiệp vụ và các thành phần cốt lõi.
- Infrastructure triển khai truy cập dữ liệu và tích hợp dịch vụ bên ngoài.
- Domain không phụ thuộc trực tiếp vào Infrastructure.
- Controller không chứa nghiệp vụ phức tạp.
- Không để các module phụ thuộc vòng tròn.
- Không truy cập cơ sở dữ liệu trực tiếp từ Controller.
- Không để logic nghiệp vụ quan trọng chỉ tồn tại ở giao diện Frontend.

Việc tổ chức project và module phải theo `docs/ARCHITECTURE.md`.

### 3.4. Kiến trúc AI

- AI Backend được triển khai bằng Python và FastAPI theo định hướng đã xác nhận.
- Các nhóm AI phải được tổ chức theo phạm vi nghiệp vụ rõ ràng.
- Không trộn lẫn logic nghiệp vụ của Backend chính với logic mô hình AI.
- Không để dịch vụ AI tự ý thay đổi dữ liệu nghiệp vụ trong cơ sở dữ liệu.
- Việc ghi nhận kết quả AI phải thông qua cơ chế tích hợp được thiết kế và phê duyệt.
- Các lời gọi AI phải có xử lý lỗi, thời gian chờ và kiểm soát dữ liệu đầu vào.
- Không gửi dữ liệu cá nhân hoặc dữ liệu nhạy cảm ra dịch vụ AI bên ngoài khi chưa được phê duyệt.
- Kết quả AI phải có khả năng truy vết nguồn dữ liệu hoặc thông tin đầu vào phù hợp với yêu cầu của từng tính năng.

---

## 4. Quy tắc thiết kế cơ sở dữ liệu

### 4.1. Nguyên tắc chung

- Sử dụng Microsoft SQL Server Express theo quyết định đã xác nhận.
- Entity Framework Core là ORM được lựa chọn.
- Thiết kế cơ sở dữ liệu phải xuất phát từ yêu cầu nghiệp vụ và Use Case.
- Không tạo bảng chỉ vì thuận tiện cho việc viết code.
- Không bỏ qua quan hệ nghiệp vụ giữa các thực thể.
- Phải xác định khóa chính, khóa ngoại, ràng buộc duy nhất và các quy tắc toàn vẹn dữ liệu phù hợp.
- Cân nhắc index dựa trên truy vấn thực tế.
- Không lưu trùng lặp dữ liệu nếu không có lý do thiết kế rõ ràng.
- Không hardcode các tham số nghiệp vụ có khả năng thay đổi.

### 4.2. Entity Framework Core

- Không sử dụng EF Core ngoài phạm vi kiến trúc đã được phê duyệt.
- Entity phải phản ánh mô hình dữ liệu phù hợp với thiết kế.
- Cấu hình Entity nên được tách riêng bằng Fluent API khi phù hợp.
- Không để Controller trực tiếp thao tác DbContext.
- Truy cập dữ liệu phải thông qua tầng được quy định trong kiến trúc.
- Tránh truy vấn gây N+1.
- Sử dụng phân trang phía máy chủ cho các danh sách dữ liệu lớn.
- Không tải toàn bộ dữ liệu lên Frontend chỉ để lọc hoặc phân trang.
- Phải xem xét transaction đối với các thao tác nghiệp vụ có nhiều bước ghi dữ liệu.

### 4.3. Migration

- Migration phải được quản lý bằng Entity Framework Core Migrations nếu đây là phương thức migration được xác nhận cho dự án.
- Không sửa migration đã được sử dụng trong môi trường dùng chung hoặc đã phát hành.
- Khi cần thay đổi schema, tạo migration mới.
- Migration phải có khả năng kiểm tra và có kế hoạch xử lý khi triển khai thất bại.
- Không tự ý xóa dữ liệu để migration chạy thành công.
- Không chạy migration trên môi trường thật khi chưa có phê duyệt.
- Không tự ý đổi tên hoặc xóa bảng, cột, khóa và quan hệ đã được xác nhận.
- Thay đổi schema có ảnh hưởng tới dữ liệu phải được đánh giá trước.

Các quy ước chi tiết về tên bảng, cột, khóa, kiểu dữ liệu và migration phải tuân theo `docs/DB_CONVENTIONS.md`.

### 4.4. Dữ liệu kiểm thử

- Không sử dụng dữ liệu cá nhân thật của sinh viên, giảng viên hoặc cán bộ làm dữ liệu kiểm thử trong repository.
- Dữ liệu demo phải được tạo từ dữ liệu giả.
- Không đưa bản sao cơ sở dữ liệu thật vào repository.
- Không commit file backup chứa dữ liệu thật.
- Không đưa thông tin nhạy cảm vào log hoặc ảnh chụp màn hình dùng trong tài liệu.
- Khi cần dữ liệu thật để kiểm chứng nghiệp vụ, phải có cơ chế cấp quyền và xử lý được phê duyệt.

---

## 5. Quy tắc bảo mật

### 5.1. Thông tin cấu hình và bí mật

Các thông tin sau phải được bảo vệ:

- Connection string.
- Mật khẩu.
- API Key.
- Client Secret.
- JWT Secret.
- Token truy cập.
- Khóa mã hóa.
- Thông tin tài khoản dịch vụ.
- Các thông tin xác thực khác.

Quy tắc:

- Không ghi secret trực tiếp vào source code.
- Không commit secret lên Git.
- Không ghi secret vào tài liệu hướng dẫn.
- Không in secret ra console.
- Không ghi secret vào log.
- Không truyền secret qua tham số dòng lệnh nếu có cơ chế cấu hình an toàn hơn.
- Sử dụng biến môi trường hoặc cơ chế quản lý secret phù hợp.
- File `.env.example` và các file cấu hình mẫu chỉ được chứa placeholder.

### 5.2. Dữ liệu cá nhân

- Chỉ truy xuất dữ liệu phù hợp với quyền của người dùng.
- API chỉ trả về những trường dữ liệu cần thiết cho chức năng.
- Không trả mật khẩu, password hash, token hoặc thông tin bí mật cho Frontend.
- Không ghi dữ liệu cá nhân nhạy cảm vào log.
- Không sử dụng dữ liệu cá nhân cho mục đích ngoài phạm vi đã được phê duyệt.
- Không gửi dữ liệu sinh viên ra dịch vụ bên ngoài khi chưa được phê duyệt.

### 5.3. Xác thực và phân quyền

- Không tự ý triển khai cơ chế xác thực hoặc phân quyền khi chưa có đặc tả và quyết định được phê duyệt.
- Khi triển khai phải xác định rõ Actor, Role, Permission và phạm vi dữ liệu được truy cập.
- Không chỉ kiểm tra quyền trên Frontend.
- Backend phải kiểm tra quyền đối với mọi API cần bảo vệ.
- Không sử dụng dữ liệu Role do Client tự gửi làm căn cứ duy nhất để cấp quyền.
- Không bỏ qua kiểm tra quyền vì mục đích thuận tiện cho kiểm thử.

---

## 6. Quy ước đặt tên và tổ chức mã nguồn

### 6.1. Quy tắc chung

- Tên file, thư mục và định danh trong source code sử dụng tiếng Anh hoặc theo quy ước kỹ thuật đã được phê duyệt.
- Tài liệu mô tả nghiệp vụ và hướng dẫn dự án sử dụng tiếng Việt.
- Tên công nghệ, framework và thuật ngữ chuyên ngành giữ nguyên tiếng Anh khi cần thiết.
- Không sử dụng nhiều quy tắc đặt tên khác nhau trong cùng một module.

### 6.2. Backend C#

| Thành phần | Quy ước |
|---|---|
| Namespace | PascalCase |
| Class | PascalCase |
| Interface | Bắt đầu bằng `I` |
| Method | PascalCase |
| Property | PascalCase |
| Constant | PascalCase |
| Local variable | camelCase |
| Private field | Theo quy ước thống nhất của project |
| DTO | Có hậu tố phù hợp như `Request`, `Response`, `Dto` |

Ví dụ:

- `StudentController`
- `StudentService`
- `IStudentRepository`
- `StudentRequest`
- `StudentResponse`

Tên cụ thể phải thống nhất với tài liệu kiến trúc và quy ước code đã được phê duyệt.

### 6.3. Frontend React và TypeScript

| Thành phần | Quy ước |
|---|---|
| React Component | PascalCase |
| Custom Hook | camelCase, bắt đầu bằng `use` |
| Function | camelCase |
| Variable | camelCase |
| Constant | Theo quy ước của module |
| Type / Interface | PascalCase |
| CSS class | Theo quy ước CSS của dự án |
| File component | PascalCase nếu chứa component chính |

Ví dụ:

- `StudentList.tsx`
- `StudentDetail.tsx`
- `useStudents.ts`
- `studentService.ts`
- `StudentResponse.ts`

### 6.4. AI Python

| Thành phần | Quy ước |
|---|---|
| Module | snake_case |
| Function | snake_case |
| Variable | snake_case |
| Class | PascalCase |
| Constant | UPPER_SNAKE_CASE |
| Package | snake_case |

Ví dụ:

- `timetable_optimizer.py`
- `student_recommendation.py`
- `AcademicPerformanceAnalyzer`
- `predict_academic_risk()`

---

## 7. Quy tắc phát triển Backend

- Tuân thủ kiến trúc Modular Monolith.
- Tuân thủ phân lớp Domain, Application, Infrastructure và API.
- Không đưa nghiệp vụ phức tạp vào Controller.
- Không truy cập DbContext trực tiếp từ Controller.
- Không đặt logic nghiệp vụ trong Entity Framework configuration.
- Không để Domain phụ thuộc vào Infrastructure.
- Sử dụng Dependency Injection theo quy ước của ASP.NET Core.
- Sử dụng DTO cho dữ liệu trao đổi qua API.
- Không trả trực tiếp Entity Framework Entity nếu có nguy cơ làm lộ cấu trúc nội bộ hoặc dữ liệu không cần thiết.
- Validate dữ liệu đầu vào ở Backend.
- Xử lý lỗi tập trung theo kiến trúc đã được phê duyệt.
- Không trả stack trace hoặc thông tin nội bộ cho Client.
- Không nuốt lỗi bằng cách bắt exception rồi bỏ qua.
- Không tạo API trùng lặp nếu đã có API đáp ứng yêu cầu.
- Phải đánh giá ảnh hưởng ngược trước khi thay đổi API đã được sử dụng.
- API mới phải được cập nhật trong tài liệu API tương ứng.
- Các danh sách lớn phải hỗ trợ tìm kiếm, lọc và phân trang phía máy chủ khi phù hợp.

---

## 8. Quy tắc phát triển Frontend

- Sử dụng ReactJS và TypeScript.
- Sử dụng TailwindCSS và Ant Design theo các quyết định đã xác nhận.
- Không tự ý thay thế UI Library.
- Không thêm package ngoài danh sách được duyệt khi chưa có phê duyệt.
- Không sử dụng `any` để né tránh kiểm tra kiểu dữ liệu.
- Ưu tiên tái sử dụng component dùng chung.
- Không viết lại component đã có chỉ vì muốn có một cách triển khai khác.
- Không đặt nghiệp vụ quan trọng chỉ ở Frontend.
- Không hardcode dữ liệu nghiệp vụ có thể thay đổi.
- Không lưu thông tin bí mật trong localStorage.
- Không bỏ qua trạng thái Loading, Empty, Error và Success.
- Xử lý lỗi API rõ ràng, không để lỗi bị bỏ qua.
- Form phải có kiểm tra dữ liệu đầu vào.
- Các màn hình danh sách cần hỗ trợ tìm kiếm, lọc và phân trang theo thiết kế API.
- Giao diện phải nhất quán về màu sắc, kích thước, khoảng cách và cách bố trí.
- Phải kiểm tra giao diện ở các kích thước màn hình phù hợp.

---

## 9. Quy tắc phát triển AI Backend

### 9.1. Nguyên tắc chung

- AI Backend sử dụng Python và FastAPI theo định hướng kiến trúc của dự án.
- Mỗi nhóm AI phải có phạm vi và trách nhiệm rõ ràng.
- Không để một module AI thực hiện công việc ngoài phạm vi.
- Không để AI tự ý thay đổi dữ liệu nghiệp vụ.
- Các kết quả AI phải được kiểm tra trước khi sử dụng trong nghiệp vụ.
- Phải xử lý trường hợp mô hình không có kết quả, kết quả không hợp lệ hoặc dịch vụ gặp lỗi.
- Không giả định kết quả AI luôn chính xác.

### 9.2. AI tối ưu thời khóa biểu

- Phải xác định rõ các ràng buộc cứng và ràng buộc mềm.
- Không tự ý thay đổi quy tắc xếp lịch đã được phê duyệt.
- Phải kiểm tra tính hợp lệ của kết quả tối ưu.
- Phải phân biệt kết quả tối ưu, kết quả khả thi và trường hợp không tìm được phương án.
- Không ghi đè thời khóa biểu chính thức nếu chưa có cơ chế phê duyệt.
- Phải lưu thông tin cần thiết để truy vết phương án tối ưu khi yêu cầu nghiệp vụ cần.

### 9.3. AI Chatbot và RAG

- Câu trả lời phải dựa trên nguồn dữ liệu được cấp quyền.
- Không tự tạo ra quy định đào tạo hoặc chính sách không tồn tại.
- Khi không tìm được thông tin đáng tin cậy, phải thông báo rõ giới hạn.
- Phải kiểm soát quyền truy cập tài liệu và dữ liệu.
- Không để người dùng truy xuất tài liệu ngoài phạm vi quyền hạn.
- Không đưa dữ liệu nhạy cảm vào prompt hoặc dịch vụ LLM bên ngoài khi chưa được phê duyệt.
- Phải xem xét khả năng truy xuất nguồn tham chiếu trong câu trả lời.
- Phải xử lý các đầu vào có nguy cơ prompt injection.

### 9.4. AI gợi ý học phần và lộ trình học tập

- Phải dựa trên dữ liệu học tập hợp lệ và các quy tắc đào tạo được xác nhận.
- Không tự ý tạo ra điều kiện tiên quyết hoặc điều kiện tốt nghiệp.
- Phải phân biệt gợi ý của AI với quy định đào tạo chính thức.
- Phải kiểm tra tính hợp lệ của học phần được đề xuất.
- Không tự động đăng ký học phần thay người học khi chưa có quy trình được phê duyệt.

### 9.5. AI phân tích dữ liệu đào tạo

- Phải xác định nguồn dữ liệu, thời điểm dữ liệu và phạm vi phân tích.
- Không đưa ra kết luận vượt quá khả năng của dữ liệu.
- Phải phân biệt dự báo với kết quả thực tế.
- Không sử dụng kết quả dự báo như một quyết định nghiệp vụ cuối cùng.
- Phải đánh giá chất lượng mô hình bằng các chỉ số phù hợp với bài toán.
- Phải lưu thông tin phiên bản mô hình và cấu hình khi cần truy vết.

---

## 10. Kiểm thử và chất lượng phần mềm

### 10.1. Quy tắc kiểm thử

Mỗi chức năng cần có kiểm thử phù hợp với mức độ ảnh hưởng:

- Unit Test.
- Integration Test.
- API Test.
- Frontend Component Test.
- End-to-End Test.
- Security Test.
- Performance Test khi phù hợp.
- AI Model Evaluation đối với tính năng AI.

Không được bỏ qua kiểm thử chỉ để hoàn thành task nhanh hơn.

### 10.2. Quy tắc trước khi hoàn thành task

Trước khi báo cáo hoàn thành, Agent phải:

1. Kiểm tra các file đã thay đổi.
2. Kiểm tra lỗi cú pháp và lỗi build.
3. Chạy các bài kiểm thử liên quan.
4. Kiểm tra ảnh hưởng tới các module phụ thuộc.
5. Kiểm tra tài liệu có cần cập nhật hay không.
6. Báo cáo rõ các nội dung đã thực hiện.
7. Nêu các nội dung chưa thực hiện hoặc còn tồn tại.
8. Cung cấp bằng chứng kiểm thử nếu có.

Không được tuyên bố build thành công hoặc test pass nếu chưa thực sự chạy và nhận được kết quả tương ứng.

---

## 11. Quy tắc Git và quản lý mã nguồn

- Không commit file chứa secret.
- Không commit dữ liệu cá nhân thật.
- Không commit file build, file tạm hoặc file sinh tự động không thuộc phạm vi quản lý.
- Không tự ý xóa lịch sử hoặc ghi đè thay đổi của người khác.
- Không tự ý push khi task không yêu cầu.
- Không tự ý merge vào nhánh chính.
- Mỗi commit phải đại diện cho một thay đổi có ý nghĩa.
- Nội dung commit phải mô tả đúng thay đổi.
- Phải kiểm tra `git status` trước khi commit.
- Không đưa thay đổi ngoài phạm vi task vào commit.
- Tuân thủ quy tắc nhánh và Conventional Commits nếu dự án đã xác nhận áp dụng.

---

## 12. Quy tắc tài liệu

- Tài liệu hướng dẫn và mô tả dự án sử dụng tiếng Việt.
- Tên công nghệ và thuật ngữ kỹ thuật giữ nguyên tiếng Anh khi cần thiết.
- Không viết tài liệu trái với kiến trúc đã được xác nhận.
- Không biến đề xuất thành quyết định chính thức.
- Không ghi trạng thái hoàn thành khi chưa có bằng chứng.
- Mỗi tài liệu phải có phạm vi và mục đích rõ ràng.
- Tránh tạo tài liệu trùng lặp nội dung.
- Khi thay đổi kiến trúc, API, database hoặc AI, phải đánh giá tài liệu bị ảnh hưởng.

Các trạng thái tài liệu và quyết định phải sử dụng nhất quán theo quy ước của dự án. Nếu chưa có quy ước được phê duyệt, Agent phải đề xuất để xác nhận thay vì tự đặt ra trạng thái chính thức.

---

## 13. Các hành động bị nghiêm cấm

Agent không được:

1. Tự ý thay đổi kiến trúc, công nghệ hoặc phạm vi đã xác nhận.
2. Tự ý thêm hoặc gỡ package.
3. Tự ý thay đổi schema cơ sở dữ liệu.
4. Tự ý thay đổi API contract đã được sử dụng.
5. Tự ý thay đổi mã chức năng hoặc Use Case đã được xác nhận.
6. Tự ý triển khai chức năng đang phụ thuộc vào câu hỏi chưa được giải quyết.
7. Tự ý gửi dữ liệu cá nhân ra dịch vụ bên ngoài.
8. Commit connection string, mật khẩu, token, API Key hoặc secret.
9. Commit dữ liệu thật của sinh viên, giảng viên hoặc cán bộ.
10. Bỏ qua xác thực và phân quyền để làm cho chức năng hoạt động.
11. Bỏ qua kiểm thử hoặc tắt quy tắc kiểm tra chất lượng để cho qua build.
12. Để nghiệp vụ quan trọng chỉ được kiểm tra ở Frontend.
13. Để AI tự động thực hiện quyết định nghiệp vụ khi chưa có cơ chế phê duyệt.
14. Tự ý xóa dữ liệu hoặc migration đã được sử dụng.
15. Tự ý sửa các module không thuộc phạm vi task.
16. Báo cáo một chức năng đã hoàn thành khi chưa triển khai hoặc kiểm thử.
17. Tạo tài liệu trùng lặp hoặc tự ý thay thế tài liệu chuẩn.
18. Sử dụng công nghệ chưa được phê duyệt như thể đó là công nghệ chính thức.

Khi gặp vấn đề mơ hồ ảnh hưởng đến nghiệp vụ, kiến trúc, bảo mật hoặc dữ liệu, Agent phải dừng phần bị ảnh hưởng, ghi nhận vào `docs/OPEN_QUESTIONS.md` và chờ xác nhận.

---

## 14. Nguyên tắc báo cáo kết quả task

Sau mỗi task, Agent phải báo cáo theo cấu trúc:

### 14.1. Tổng quan
- Mục tiêu task.
- Phạm vi thực hiện.
- Kết quả chính.

### 14.2. Các file thay đổi
- File được tạo mới.
- File được chỉnh sửa.
- File được xóa (nếu có) và lý do.

### 14.3. Kiểm thử
- Lệnh đã chạy.
- Kết quả thực tế.
- Các lỗi còn tồn tại.

### 14.4. Tài liệu
- Tài liệu đã cập nhật.
- Quyết định mới (nếu có).
- Câu hỏi đang chờ xác nhận.

### 14.5. Trạng thái
Phải phân biệt rõ:
- Đã hoàn thành.
- Đã triển khai nhưng chưa kiểm thử đầy đủ.
- Đang thực hiện.
- Chờ phê duyệt.
- Bị chặn bởi vấn đề chưa được xác nhận.

Không được dùng một trạng thái chung như "Hoàn thành" để mô tả những phần chưa được kiểm chứng.

---

**Nguyên tắc cuối cùng:** Tuân thủ tài liệu đã được phê duyệt, không tự suy diễn nghiệp vụ, không tự ý thay đổi kiến trúc và luôn ưu tiên tính chính xác, an toàn, khả năng kiểm thử và khả năng bảo trì của hệ thống SAMS AI.