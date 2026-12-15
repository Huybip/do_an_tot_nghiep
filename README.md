# SAMS AI – Hệ thống quản lý đào tạo tích hợp trí tuệ nhân tạo

<p align="center">
  <strong>Smart Academic Management System – AI</strong>
</p>

<p align="center">
  Hệ thống quản lý đào tạo đại học tích hợp trí tuệ nhân tạo, hỗ trợ số hóa quy trình quản lý, nâng cao hiệu quả vận hành và hỗ trợ ra quyết định dựa trên dữ liệu.
</p>

---

## 1. Giới thiệu dự án

**SAMS AI (Smart Academic Management System – AI)** là hệ thống quản lý đào tạo tích hợp trí tuệ nhân tạo, được định hướng phát triển nhằm hỗ trợ các hoạt động quản lý và vận hành đào tạo trong môi trường đại học.

Hệ thống hướng đến việc xây dựng một nền tảng quản lý tập trung, hỗ trợ quản lý dữ liệu đào tạo, tổ chức học tập, theo dõi kết quả học tập và cung cấp các công cụ phân tích, dự báo, tư vấn dựa trên trí tuệ nhân tạo.

SAMS AI không chỉ tập trung vào việc số hóa các nghiệp vụ quản lý đào tạo mà còn hướng đến việc khai thác dữ liệu để hỗ trợ cán bộ quản lý, giảng viên và người học trong quá trình thực hiện các hoạt động đào tạo.

### 1.1. Mục tiêu dự án

- Xây dựng hệ thống quản lý đào tạo tập trung và thống nhất.
- Số hóa các quy trình quản lý đào tạo trong nhà trường.
- Quản lý dữ liệu về tổ chức, chương trình đào tạo, học phần, giảng viên và sinh viên.
- Hỗ trợ quản lý quá trình học tập và theo dõi tiến độ học tập.
- Tích hợp trí tuệ nhân tạo vào các nghiệp vụ đào tạo.
- Hỗ trợ phân tích dữ liệu, dự báo và đưa ra các gợi ý phục vụ quản lý.
- Nâng cao hiệu quả khai thác và sử dụng dữ liệu đào tạo.

### 1.2. Định hướng phát triển

SAMS AI được định hướng phát triển theo mô hình hệ thống có khả năng mở rộng, chia thành các module nghiệp vụ độc lập tương đối, đồng thời tích hợp các dịch vụ AI chuyên biệt.

Hệ thống được thiết kế để có thể tiếp tục mở rộng chức năng, bổ sung nghiệp vụ và tích hợp các mô hình AI mới mà không làm ảnh hưởng không cần thiết đến các module hiện có.

---

## 2. Phạm vi chức năng

Hệ thống hướng đến việc hỗ trợ các nhóm nghiệp vụ quản lý đào tạo sau:

| Nhóm nghiệp vụ | Nội dung |
|---|---|
| Quản lý tổ chức | Quản lý cơ cấu tổ chức, khoa, bộ môn và đơn vị đào tạo |
| Quản lý đào tạo | Quản lý ngành, chuyên ngành, trình độ và loại hình đào tạo |
| Quản lý tuyển sinh | Quản lý khóa tuyển sinh và thông tin liên quan |
| Quản lý học kỳ | Quản lý năm học, học kỳ và các mốc thời gian đào tạo |
| Quản lý lớp | Quản lý lớp hành chính và thông tin lớp |
| Quản lý người học | Quản lý hồ sơ và thông tin sinh viên |
| Quản lý giảng viên | Quản lý thông tin giảng viên và hoạt động giảng dạy |
| Quản lý chương trình đào tạo | Quản lý chương trình đào tạo và cấu trúc học phần |
| Quản lý học phần | Quản lý học phần và các lớp học phần |
| Đăng ký học phần | Hỗ trợ quản lý hoạt động đăng ký học phần |
| Quản lý thời khóa biểu | Quản lý và tổ chức lịch học |
| Quản lý kết quả học tập | Quản lý điểm và kết quả học tập |
| Theo dõi tiến độ học tập | Theo dõi quá trình hoàn thành chương trình đào tạo |
| Phân tích đào tạo | Tổng hợp và phân tích dữ liệu phục vụ quản lý |

**Lưu ý:** Đây là phạm vi định hướng. Danh sách chức năng chi tiết, mã chức năng, Actor và Use Case chính thức được quản lý trong các tài liệu yêu cầu sau khi được xác nhận.

---

## 3. Các nhóm tính năng trí tuệ nhân tạo

SAMS AI định hướng tích hợp bốn nhóm tính năng AI chính.

### 3.1. AI tối ưu thời khóa biểu

<details>
<summary>Chi tiết chức năng</summary>

- Hỗ trợ xây dựng thời khóa biểu.
- Phân tích các ràng buộc về phòng học, giảng viên, học phần và thời gian.
- Tìm kiếm phương án xếp lịch phù hợp.
- Hỗ trợ tối ưu việc sử dụng phòng học và nguồn lực đào tạo.
- Đánh giá mức độ đáp ứng các ràng buộc của phương án thời khóa biểu.

</details>

### 3.2. AI Chatbot hỗ trợ đào tạo

<details>
<summary>Chi tiết chức năng</summary>

- Hỗ trợ giải đáp các câu hỏi liên quan đến đào tạo.
- Hỗ trợ tra cứu thông tin từ tài liệu và nguồn dữ liệu được cấp quyền.
- Hỗ trợ sinh viên và cán bộ tiếp cận thông tin nhanh chóng.
- Khai thác dữ liệu bằng cơ chế truy xuất kết hợp sinh câu trả lời (RAG).
- Hỗ trợ cung cấp nguồn tham chiếu cho các câu trả lời khi có dữ liệu phù hợp.

</details>

### 3.3. AI gợi ý học phần và lộ trình học tập

<details>
<summary>Chi tiết chức năng</summary>

- Phân tích kết quả học tập của sinh viên.
- Hỗ trợ đánh giá tình hình học tập.
- Gợi ý học phần phù hợp với tiến độ học tập.
- Hỗ trợ xây dựng lộ trình học tập.
- Đưa ra các gợi ý dựa trên dữ liệu học tập và quy định đào tạo đã được xác nhận.

</details>

### 3.4. AI phân tích dữ liệu đào tạo

<details>
<summary>Chi tiết chức năng</summary>

- Tổng hợp và phân tích dữ liệu đào tạo.
- Phân tích xu hướng học tập và kết quả đào tạo.
- Hỗ trợ phát hiện các dấu hiệu bất thường.
- Hỗ trợ dự báo một số chỉ số đào tạo.
- Cung cấp thông tin phục vụ công tác quản lý và ra quyết định.

</details>

**Nguyên tắc sử dụng AI:** Kết quả do AI tạo ra có vai trò hỗ trợ và tham khảo. Các quyết định nghiệp vụ chính thức vẫn thuộc về người có thẩm quyền theo quy định của nhà trường.

---

## 4. Công nghệ sử dụng

### 4.1. Backend

| Công nghệ | Vai trò |
|---|---|
| C# | Ngôn ngữ lập trình Backend |
| .NET 11 | Nền tảng phát triển |
| ASP.NET Core Web API | Xây dựng RESTful API |
| Entity Framework Core | Truy cập và quản lý dữ liệu |
| SQL Server Express | Hệ quản trị cơ sở dữ liệu |

### 4.2. Frontend

| Công nghệ | Vai trò |
|---|---|
| ReactJS | Xây dựng giao diện người dùng |
| TypeScript | Phát triển giao diện có kiểm soát kiểu dữ liệu |
| TailwindCSS | Thiết kế và quản lý CSS |
| Ant Design | Thư viện giao diện người dùng |

### 4.3. AI Backend

| Công nghệ | Vai trò |
|---|---|
| Python | Ngôn ngữ phát triển AI |
| FastAPI | Xây dựng API cho dịch vụ AI |
| Google OR-Tools | Định hướng tối ưu hóa thời khóa biểu |
| scikit-learn | Định hướng xây dựng mô hình Machine Learning |
| XGBoost / LightGBM | Định hướng xây dựng mô hình dự báo |
| PyTorch | Định hướng phát triển mô hình Deep Learning |
| LangChain / LangGraph | Định hướng xây dựng ứng dụng LLM và Agent |
| Sentence Transformers | Định hướng xây dựng biểu diễn ngữ nghĩa và RAG |
| Vector Database | Lưu trữ và truy xuất vector |

**Lưu ý:** Các công nghệ trong nhóm AI Backend ngoài Python và FastAPI là định hướng kỹ thuật, cần được xác nhận trong Decision Register trước khi đưa vào triển khai chính thức.

### 4.4. Công cụ phát triển

| Công cụ | Mục đích |
|---|---|
| Visual Studio / Visual Studio Code | Phát triển mã nguồn |
| SQL Server Management Studio (SSMS) | Quản trị cơ sở dữ liệu |
| Git | Quản lý phiên bản |
| GitHub | Lưu trữ và quản lý repository |
| Postman | Kiểm thử API |
| Docker | Định hướng đóng gói và triển khai |
| Swagger / OpenAPI | Định hướng mô tả và kiểm thử API |

---

## 5. Kiến trúc hệ thống

SAMS AI sử dụng kiến trúc **Modular Monolith** kết hợp với mô hình phân lớp Domain, Application, Infrastructure và API.

### 5.1. Kiến trúc tổng thể

```mermaid
flowchart TB
    U["Người dùng"]
    FE["Frontend<br/>ReactJS + TypeScript<br/>TailwindCSS + Ant Design"]
    API["Backend API<br/>ASP.NET Core Web API"]

    subgraph BE["Backend – Modular Monolith"]
        A["API Layer"]
        B["Application Layer"]
        C["Domain Layer"]
        D["Infrastructure Layer"]
        M["Các module nghiệp vụ"]
    end

    DB[("SQL Server Express")]

    subgraph AI["AI Backend"]
        AIF["Python + FastAPI"]
        S["AI Scheduling"]
        C["AI Chatbot"]
        R["AI Recommendation"]
        AN["AI Analytics"]
    end

    U --> FE
    FE --> API
    API --> A
    A --> B
    B --> M
    M --> C
    B --> D
    D --> DB

    B <--> AIF
    AIF --> S
    AIF --> C
    AIF --> R
    AIF --> AN
```

### 5.2. Các tầng Backend

| Tầng | Trách nhiệm |
|---|---|
| API | Tiếp nhận HTTP Request, xử lý giao tiếp và trả Response |
| Application | Điều phối Use Case, xử lý luồng nghiệp vụ ứng dụng |
| Domain | Chứa Entity, Value Object và quy tắc nghiệp vụ cốt lõi |
| Infrastructure | Triển khai truy cập dữ liệu và tích hợp dịch vụ bên ngoài |

Nguyên tắc kiến trúc:

- Các module nghiệp vụ có phạm vi trách nhiệm rõ ràng.
- Không để các module phụ thuộc vòng tròn.
- Domain không phụ thuộc trực tiếp vào Infrastructure.
- Controller không chứa nghiệp vụ phức tạp.
- Các dịch vụ AI được tích hợp thông qua giao tiếp có kiểm soát.
- AI Backend không tự ý ghi dữ liệu nghiệp vụ vào cơ sở dữ liệu chính.

Tài liệu kiến trúc chi tiết được quản lý tại `docs/ARCHITECTURE.md`.

---

## 6. Cấu trúc thư mục dự án

Cấu trúc dưới đây là cấu trúc mục tiêu được đề xuất cho SAMS AI. Cần đối chiếu với repository thực tế trước khi áp dụng hoặc tạo mới các thư mục.

```text
SAMS_AI/
│
├── AGENTS.md
├── README.md
├── .gitignore
├── .env.example
├── global.json
├── docker-compose.yml
│
├── Client/
│   └── sams-ai-web/
│       ├── public/
│       └── src/
│
├── Server/
│   ├── SAMS.AI.sln
│   │
│   ├── src/
│   │   ├── SAMS.AI.API/
│   │   ├── SAMS.AI.Application/
│   │   ├── SAMS.AI.Domain/
│   │   └── SAMS.AI.Infrastructure/
│   │
│   └── tests/
│       ├── SAMS.AI.UnitTests/
│       └── SAMS.AI.IntegrationTests/
│
├── AI/
│   ├── shared/
│   ├── scheduling/
│   ├── chatbot/
│   ├── recommendation/
│   └── analytics/
│
├── Database/
│   ├── Scripts/
│   ├── Seed/
│   └── Documentation/
│
├── Infrastructure/
│   ├── Docker/
│   ├── Redis/
│   └── Monitoring/
│
├── Tests/
│   ├── E2E/
│   ├── Performance/
│   └── Security/
│
└── docs/
    ├── ARCHITECTURE.md
    ├── DB_CONVENTIONS.md
    ├── DECISION_REGISTER.md
    ├── OPEN_QUESTIONS.md
    ├── DS_CHUC_NANG.md
    │
    ├── requirements/
    │   ├── REQUIREMENTS.md
    │   ├── SRS.md
    │   ├── ACTORS.md
    │   └── USE_CASES.md
    │
    ├── database/
    │   └── DATABASE_DESIGN.md
    │
    ├── api/
    │   └── API_DOCUMENTATION.md
    │
    ├── ai/
    │   ├── AI_ARCHITECTURE.md
    │   ├── AI_SCHEDULING.md
    │   ├── AI_CHATBOT.md
    │   ├── AI_RECOMMENDATION.md
    │   └── AI_ANALYTICS.md
    │
    ├── testing/
    │   └── TESTING.md
    │
    └── deployment/
        └── DEPLOYMENT.md
```

---

## 7. Yêu cầu môi trường phát triển

### 7.1. Backend

- .NET SDK 11.
- ASP.NET Core Web API.
- Entity Framework Core.
- SQL Server Express.
- SQL Server Management Studio.

### 7.2. Frontend

- Node.js phiên bản LTS phù hợp với phiên bản Vite được sử dụng.
- npm.
- ReactJS.
- TypeScript.

### 7.3. AI Backend

- Python phiên bản phù hợp với các thư viện AI được lựa chọn.
- pip hoặc công cụ quản lý môi trường Python tương ứng.
- FastAPI và các thư viện được xác nhận trong tài liệu AI.

### 7.4. Công cụ khác

- Git.
- Visual Studio hoặc Visual Studio Code.
- Postman hoặc công cụ kiểm thử API tương đương.

Phiên bản chính xác của từng công cụ và thư viện phải được ghi nhận trong tài liệu môi trường phát triển hoặc file cấu hình của từng module.

---

## 8. Hướng dẫn cài đặt và chạy dự án

**Lưu ý:** Các bước dưới đây là quy trình định hướng. Tên project, đường dẫn và câu lệnh thực tế cần được đối chiếu với repository sau khi cấu trúc dự án được hoàn thiện.

### 8.1. Lấy mã nguồn

```bash
git clone <REPOSITORY_URL>
cd SAMS_AI
```

### 8.2. Chạy Backend

Kiểm tra phiên bản .NET SDK:

```bash
dotnet --version
```

Đi đến thư mục Backend:

```bash
cd Server
```

Khôi phục các package:

```bash
dotnet restore
```

Build dự án:

```bash
dotnet build
```

Chạy Backend sau khi đã cấu hình cơ sở dữ liệu và môi trường:

```bash
dotnet run --project Server/src/SAMS.AI.API
```

### 8.3. Cấu hình cơ sở dữ liệu

1. Cài đặt SQL Server Express.
2. Cài đặt SQL Server Management Studio.
3. Tạo và cấu hình cơ sở dữ liệu theo tài liệu thiết kế đã được phê duyệt.
4. Cấu hình connection string bằng biến môi trường hoặc cơ chế quản lý cấu hình an toàn.
5. Thực hiện migration theo hướng dẫn của dự án.

Không đưa connection string chứa thông tin xác thực thật vào repository.

### 8.4. Chạy Frontend

Đi đến thư mục Frontend:

```bash
cd Client
```

Cài đặt package:

```bash
npm install
```

Khởi chạy môi trường phát triển:

```bash
npm run dev
```

Địa chỉ truy cập sẽ được hiển thị trong terminal sau khi Vite khởi động thành công.

### 8.5. Chạy AI Backend

Đi đến thư mục AI:

```bash
cd AI
```

Tạo môi trường Python riêng cho dự án hoặc từng dịch vụ AI:

```bash
python -m venv .venv
```

Kích hoạt môi trường trên Windows:

```powershell
.venv\Scripts\Activate.ps1
```

Cài đặt các package theo file phụ thuộc của dịch vụ AI tương ứng.

Chạy FastAPI theo cấu hình của module sau khi hoàn thiện.

**Lưu ý:** Các lệnh trên chỉ minh họa quy trình. Cần có file phụ thuộc, cấu hình và entry point thực tế trước khi có thể chạy dịch vụ AI.

---

## 9. Tài liệu dự án

Các tài liệu được tổ chức trong thư mục `docs/`.

| Tài liệu | Nội dung |
|---|---|
| `ARCHITECTURE.md` | Kiến trúc tổng thể và công nghệ sử dụng |
| `DB_CONVENTIONS.md` | Quy ước thiết kế cơ sở dữ liệu |
| `DECISION_REGISTER.md` | Danh sách quyết định và trạng thái phê duyệt |
| `OPEN_QUESTIONS.md` | Các vấn đề đang chờ xác nhận |
| `DS_CHUC_NANG.md` | Danh sách chức năng |
| `requirements/REQUIREMENTS.md` | Yêu cầu tổng thể |
| `requirements/SRS.md` | Đặc tả yêu cầu phần mềm |
| `requirements/ACTORS.md` | Danh sách Actor |
| `requirements/USE_CASES.md` | Đặc tả Use Case |
| `database/DATABASE_DESIGN.md` | Thiết kế cơ sở dữ liệu |
| `api/API_DOCUMENTATION.md` | Tài liệu API |
| `ai/AI_ARCHITECTURE.md` | Kiến trúc AI |
| `ai/AI_SCHEDULING.md` | Đặc tả AI tối ưu thời khóa biểu |
| `ai/AI_CHATBOT.md` | Đặc tả AI Chatbot |
| `ai/AI_RECOMMENDATION.md` | Đặc tả AI gợi ý học tập |
| `ai/AI_ANALYTICS.md` | Đặc tả AI phân tích dữ liệu |
| `testing/TESTING.md` | Chiến lược và quy trình kiểm thử |
| `deployment/DEPLOYMENT.md` | Hướng dẫn triển khai |

Danh sách trên là cấu trúc tài liệu mục tiêu. Tài liệu chỉ được coi là chính thức khi đã được tạo, hoàn thiện và xác nhận theo quy trình quản lý tài liệu của dự án.

---

## 10. Nguyên tắc phát triển

Tất cả thành viên và AI Agent tham gia dự án phải tuân thủ:

1. Đọc `AGENTS.md` trước khi thực hiện task.
2. Đọc các tài liệu liên quan trước khi thay đổi mã nguồn.
3. Không tự ý thay đổi kiến trúc và công nghệ đã xác nhận.
4. Không tự ý mở rộng phạm vi chức năng.
5. Thiết kế cơ sở dữ liệu phải căn cứ vào yêu cầu nghiệp vụ.
6. Backend phải thực hiện kiểm tra dữ liệu và quyền truy cập.
7. Frontend không được thay thế các kiểm tra nghiệp vụ và bảo mật ở Backend.
8. Các dịch vụ AI phải được tích hợp có kiểm soát.
9. Không sử dụng dữ liệu cá nhân thật trong dữ liệu demo hoặc repository.
10. Mỗi thay đổi phải có kiểm thử phù hợp.
11. Tài liệu phải được cập nhật khi nội dung tương ứng thay đổi.
12. Không báo cáo hoàn thành nếu chưa có bằng chứng kiểm thử.

---

## 11. Trạng thái phát triển dự án

Trạng thái dự án được cập nhật theo tiến độ thực tế và các tài liệu quản lý tương ứng.

| Giai đoạn | Nội dung | Trạng thái |
|---|---|---|
| Phase 0 | Khảo sát và chuẩn hóa nền tảng dự án | Đang hoàn thiện |
| Phase 1 | Phân tích yêu cầu nghiệp vụ | Chưa xác nhận hoàn thành |
| Phase 2 | Thiết kế hệ thống và cơ sở dữ liệu | Chưa xác nhận hoàn thành |
| Phase 3 | Phát triển các module Backend và Frontend | Chưa xác nhận hoàn thành |
| Phase 4 | Phát triển và tích hợp các tính năng AI | Chưa xác nhận hoàn thành |
| Phase 5 | Kiểm thử và đánh giá | Chưa xác nhận hoàn thành |
| Phase 6 | Triển khai và hoàn thiện | Chưa xác nhận hoàn thành |

Trạng thái chi tiết phải được cập nhật dựa trên bằng chứng triển khai và kiểm thử, không suy diễn từ kế hoạch.

---

## 12. Đóng góp và quản lý mã nguồn

Mọi thay đổi mã nguồn cần tuân thủ quy trình quản lý phiên bản của dự án.

### 12.1. Quy tắc chung

- Tạo nhánh riêng cho từng tính năng hoặc nhiệm vụ.
- Không commit secret hoặc dữ liệu cá nhân thật.
- Không đưa file build và file tạm không cần thiết vào Git.
- Kiểm tra mã nguồn trước khi commit.
- Build và chạy test phù hợp trước khi đề xuất hợp nhất.
- Không tự ý merge hoặc push nếu task không yêu cầu.

### 12.2. Quy ước commit

Khuyến nghị sử dụng Conventional Commits:

```text
feat: thêm chức năng mới
fix: sửa lỗi
docs: cập nhật tài liệu
refactor: tái cấu trúc mã nguồn
test: bổ sung hoặc cập nhật kiểm thử
chore: công việc cấu hình và bảo trì
```

Ví dụ:

```bash
git commit -m "feat: add student management module"
git commit -m "fix: correct timetable validation"
git commit -m "docs: update system architecture"
```

---

## 13. Bản quyền và sử dụng

SAMS AI là dự án được phát triển trong khuôn khổ đồ án tốt nghiệp.

Các thư viện, framework và công nghệ bên thứ ba được sử dụng theo giấy phép tương ứng của từng sản phẩm.

Thông tin bản quyền, giấy phép và phạm vi sử dụng chính thức cần được bổ sung theo yêu cầu của đơn vị và quy định của nhà trường.

---

<p align="center">
  <strong>SAMS AI – Smart Academic Management System</strong>
  <br/>
  Hướng tới hệ thống quản lý đào tạo thông minh, tập trung và dựa trên dữ liệu.
</p>