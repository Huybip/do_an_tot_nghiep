# REQUIREMENTS.md

# TÀI LIỆU YÊU CẦU HỆ THỐNG SAMS AI

## 1. Tổng quan

SAMS AI (Smart Academic Management System) là hệ thống quản lý đào tạo đại học tích hợp trí tuệ nhân tạo, hỗ trợ nhà trường quản lý và vận hành các hoạt động đào tạo, học tập và công tác sinh viên trên một nền tảng thống nhất.

Hệ thống phục vụ các đối tượng như quản trị viên, cán bộ đào tạo, lãnh đạo khoa/bộ môn, giảng viên, sinh viên, cố vấn học tập, cán bộ tài chính và cán bộ tuyển sinh.

Tài liệu này xác định các yêu cầu tổng thể về chức năng, phi chức năng, nghiệp vụ, dữ liệu và AI của hệ thống. Danh sách chức năng chi tiết được quản lý riêng trong `DS_CHUC_NANG.md`.

## 2. Mục tiêu hệ thống

- Số hóa và tập trung hóa hoạt động quản lý đào tạo của nhà trường.
- Quản lý thống nhất thông tin sinh viên, giảng viên, chương trình đào tạo, học phần và kết quả học tập.
- Hỗ trợ quản lý đăng ký học phần, thời khóa biểu và tiến độ học tập.
- Nâng cao hiệu quả tư vấn, theo dõi và hỗ trợ sinh viên.
- Ứng dụng AI để tối ưu hóa hoạt động đào tạo và hỗ trợ ra quyết định.
- Cung cấp báo cáo, thống kê và dữ liệu phục vụ công tác quản lý.

## 3. Phạm vi hệ thống

### 3.1. Phạm vi chức năng

Hệ thống bao gồm các nhóm nghiệp vụ chính:

- Quản lý tài khoản, xác thực và phân quyền.
- Quản lý cơ cấu tổ chức.
- Quản lý chương trình đào tạo và học phần.
- Quản lý sinh viên và giảng viên.
- Quản lý đăng ký học phần.
- Quản lý thời khóa biểu.
- Quản lý kết quả học tập và đánh giá.
- Quản lý công tác cố vấn học tập.
- Quản lý tài chính và học phí.
- Quản lý tuyển sinh.
- Quản lý thông báo và tương tác.
- Báo cáo, thống kê và phân tích dữ liệu.
- Tích hợp các dịch vụ AI hỗ trợ hoạt động đào tạo.

### 3.2. Phạm vi AI

SAMS AI tập trung vào bốn nhóm ứng dụng AI chính:

1. **AI Timetable Optimization:** Hỗ trợ xây dựng và tối ưu thời khóa biểu dựa trên các ràng buộc về giảng viên, phòng học, học phần và thời gian.
2. **AI Academic Chatbot:** Hỗ trợ hỏi đáp thông tin đào tạo, quy chế, học vụ và tra cứu tài liệu.
3. **AI Study Recommendation:** Phân tích kết quả và tiến độ học tập để đề xuất học phần, kế hoạch học tập và hướng cải thiện phù hợp.
4. **AI Academic Analytics:** Phân tích dữ liệu đào tạo, dự báo xu hướng và phát hiện các trường hợp có nguy cơ trong học tập.

### 3.3. Ngoài phạm vi

Các nghiệp vụ chưa được xác định trong phạm vi dự án hoặc chưa có yêu cầu chính thức sẽ không tự động được xem là chức năng của hệ thống. Việc mở rộng phải được xem xét và xác nhận trước khi triển khai.

## 4. Đối tượng sử dụng (Actors)

| Mã Actor | Tên Actor | Vai trò |
|---|---|---|
| ACT-01 | System Administrator | Quản trị và cấu hình hệ thống. |
| ACT-02 | Academic Affairs Officer | Quản lý các nghiệp vụ đào tạo. |
| ACT-03 | Faculty/Department Manager | Quản lý hoạt động đào tạo thuộc khoa/bộ môn. |
| ACT-04 | Lecturer | Thực hiện các nghiệp vụ giảng dạy và đánh giá. |
| ACT-05 | Student | Tra cứu và thực hiện các nghiệp vụ học tập. |
| ACT-06 | Academic Advisor | Theo dõi, tư vấn và hỗ trợ sinh viên. |
| ACT-07 | Finance Officer | Quản lý nghiệp vụ tài chính và học phí. |
| ACT-08 | Admissions Officer | Quản lý nghiệp vụ tuyển sinh. |

Phạm vi quyền hạn và quan hệ giữa Actor với từng chức năng phải được xác định trong tài liệu Use Case và tài liệu phân quyền.

## 5. Yêu cầu chức năng (Functional Requirements)

| Mã | Nhóm yêu cầu | Nội dung |
|---|---|---|
| FR-01 | Authentication & Authorization | Hỗ trợ đăng nhập, đăng xuất, xác thực và kiểm soát quyền truy cập. |
| FR-02 | User Management | Quản lý tài khoản, thông tin người dùng và trạng thái tài khoản. |
| FR-03 | Organization Management | Quản lý cơ cấu tổ chức, khoa, bộ môn và các đơn vị liên quan. |
| FR-04 | Academic Management | Quản lý chương trình đào tạo, khóa học, học phần và kế hoạch đào tạo. |
| FR-05 | Student Management | Quản lý hồ sơ, thông tin và trạng thái học tập của sinh viên. |
| FR-06 | Lecturer Management | Quản lý hồ sơ, thông tin và hoạt động giảng dạy của giảng viên. |
| FR-07 | Course Registration | Hỗ trợ quản lý quá trình đăng ký học phần và kiểm tra điều kiện đăng ký. |
| FR-08 | Timetable Management | Quản lý và hỗ trợ xây dựng thời khóa biểu, lịch học và phân bổ phòng học. |
| FR-09 | Assessment Management | Quản lý điểm, kết quả đánh giá và quá trình học tập. |
| FR-10 | Academic Advising | Hỗ trợ theo dõi, tư vấn và quản lý tiến độ học tập của sinh viên. |
| FR-11 | Finance Management | Hỗ trợ quản lý thông tin tài chính, học phí và nghĩa vụ tài chính. |
| FR-12 | Admissions Management | Hỗ trợ quản lý thông tin và quy trình tuyển sinh. |
| FR-13 | Reporting & Analytics | Cung cấp báo cáo, thống kê và phân tích dữ liệu đào tạo. |
| FR-14 | AI Services | Tích hợp các dịch vụ AI phục vụ tối ưu thời khóa biểu, tư vấn học tập, chatbot và phân tích dữ liệu. |
| FR-15 | Notification Management | Hỗ trợ tạo, gửi và quản lý thông báo đến các đối tượng sử dụng. |

Các yêu cầu trên mô tả phạm vi nghiệp vụ ở mức tổng quát. Chức năng cụ thể, mã chức năng và mức ưu tiên được xác định trong `DS_CHUC_NANG.md`.

## 6. Yêu cầu phi chức năng (Non-functional Requirements)

| Mã | Nhóm yêu cầu | Nội dung |
|---|---|---|
| NFR-01 | Performance | Hệ thống cần đáp ứng thời gian phản hồi phù hợp với khối lượng người dùng và dữ liệu. |
| NFR-02 | Security | Bảo vệ tài khoản, dữ liệu và các giao dịch trước truy cập trái phép. |
| NFR-03 | Reliability | Đảm bảo hệ thống hoạt động ổn định và hạn chế mất mát dữ liệu. |
| NFR-04 | Maintainability | Kiến trúc và mã nguồn cần dễ bảo trì, kiểm thử và mở rộng. |
| NFR-05 | Scalability | Có khả năng mở rộng khi số lượng người dùng và dữ liệu tăng. |
| NFR-06 | Usability | Giao diện dễ sử dụng, nhất quán và phù hợp với từng nhóm người dùng. |
| NFR-07 | Data Integrity | Đảm bảo tính chính xác, nhất quán và toàn vẹn của dữ liệu. |
| NFR-08 | Interoperability | Hỗ trợ tích hợp và trao đổi dữ liệu với các hệ thống liên quan khi được yêu cầu. |
| NFR-09 | AI Reliability | Kết quả AI cần có cơ sở dữ liệu phù hợp, đánh giá được chất lượng và thể hiện rõ giới hạn. |
| NFR-10 | Auditability | Ghi nhận các hoạt động quan trọng để phục vụ kiểm tra và truy vết. |

Các chỉ tiêu định lượng như thời gian phản hồi, số lượng người dùng đồng thời, thời gian khôi phục và tỷ lệ sẵn sàng cần được xác định trong quá trình phân tích và thiết kế chi tiết.

## 7. Quy tắc nghiệp vụ (Business Rules)

| Mã | Quy tắc | Nội dung |
|---|---|---|
| BR-01 | Access Control | Người dùng chỉ được truy cập chức năng và dữ liệu phù hợp với quyền được cấp. |
| BR-02 | Data Integrity | Dữ liệu phải tuân thủ các ràng buộc và quy tắc toàn vẹn đã xác định. |
| BR-03 | Academic Structure | Các hoạt động đào tạo phải tuân theo cơ cấu tổ chức và chương trình đào tạo được quản lý trong hệ thống. |
| BR-04 | Course Registration | Việc đăng ký học phần phải đáp ứng điều kiện tiên quyết, học trước, song hành và giới hạn đăng ký theo quy định. |
| BR-05 | Timetable Constraints | Thời khóa biểu phải đáp ứng các ràng buộc về thời gian, giảng viên, phòng học và học phần. |
| BR-06 | Academic Results | Kết quả học tập phải được ghi nhận, tính toán và quản lý theo quy chế đào tạo. |
| BR-07 | Academic Progress | Tiến độ học tập phải được đánh giá dựa trên chương trình đào tạo và kết quả học tập của sinh viên. |
| BR-08 | AI Advisory | Kết quả và đề xuất của AI chỉ có giá trị hỗ trợ; quyết định nghiệp vụ chính thức thuộc người có thẩm quyền. |
| BR-09 | AI Data Usage | AI chỉ được sử dụng dữ liệu phù hợp với mục đích xử lý và phạm vi quyền truy cập được cấp. |
| BR-10 | Audit Trail | Các hoạt động quan trọng liên quan đến dữ liệu và nghiệp vụ phải được ghi nhận để truy vết. |

Các quy tắc chi tiết cần được đối chiếu với quy chế và quy định chính thức của nhà trường trước khi triển khai.

## 8. Yêu cầu AI (AI Requirements)

### 8.1. AI Timetable Optimization

- Tiếp nhận dữ liệu học phần, giảng viên, phòng học và các ràng buộc thời khóa biểu.
- Hỗ trợ tạo phương án thời khóa biểu tự động.
- Tối ưu việc phân bổ phòng học, thời gian và giảng viên.
- Phát hiện xung đột và các ràng buộc chưa được đáp ứng.
- Cho phép người có thẩm quyền xem xét và xác nhận phương án.

### 8.2. AI Academic Chatbot

- Hỗ trợ hỏi đáp về quy chế, quy trình và thông tin đào tạo.
- Tra cứu tài liệu từ nguồn dữ liệu được phê duyệt.
- Cung cấp nguồn tham chiếu cho câu trả lời khi có dữ liệu phù hợp.
- Hỗ trợ sinh viên và cán bộ trong quá trình tra cứu, tư vấn.
- Tuân thủ quyền truy cập dữ liệu của từng đối tượng sử dụng.

### 8.3. AI Study Recommendation

- Phân tích kết quả và tiến độ học tập của sinh viên.
- Hỗ trợ phát hiện học phần có nguy cơ không đạt.
- Đề xuất kế hoạch học tập và học phần phù hợp.
- Hỗ trợ nhận diện nguy cơ chậm tiến độ tốt nghiệp.
- Cung cấp cơ sở cho các đề xuất để người dùng xem xét.

### 8.4. AI Academic Analytics

- Tổng hợp và phân tích dữ liệu đào tạo.
- Phát hiện xu hướng và bất thường trong kết quả học tập.
- Hỗ trợ dự báo nguy cơ học vụ dựa trên dữ liệu phù hợp.
- Cung cấp báo cáo và thông tin hỗ trợ quản lý.
- Đánh giá chất lượng mô hình và theo dõi kết quả dự đoán.

## 9. Yêu cầu dữ liệu (Data Requirements)

Hệ thống cần quản lý các nhóm dữ liệu chính:

- **User Data:** Tài khoản, thông tin người dùng và quyền truy cập.
- **Organization Data:** Khoa, bộ môn và đơn vị trực thuộc.
- **Student Data:** Hồ sơ và thông tin học tập của sinh viên.
- **Lecturer Data:** Hồ sơ và thông tin giảng viên.
- **Academic Data:** Chương trình đào tạo, học phần, lớp học phần và kế hoạch đào tạo.
- **Registration Data:** Thông tin đăng ký học phần.
- **Timetable Data:** Lịch học, lịch giảng dạy và thông tin phòng học.
- **Assessment Data:** Điểm và kết quả đánh giá.
- **Finance Data:** Thông tin học phí và nghĩa vụ tài chính.
- **Admissions Data:** Thông tin và hồ sơ tuyển sinh.
- **Advising Data:** Thông tin tư vấn và theo dõi học tập.
- **AI Data:** Dữ liệu đầu vào, kết quả dự đoán, đề xuất và thông tin đánh giá mô hình.
- **Audit Data:** Nhật ký hoạt động và lịch sử thay đổi dữ liệu.

Dữ liệu phải có quy tắc kiểm tra hợp lệ, phân quyền truy cập, bảo vệ thông tin và chính sách lưu trữ phù hợp.

## 10. Tiêu chí nghiệm thu (Acceptance Criteria)

Hệ thống được xem xét nghiệm thu khi đáp ứng các điều kiện:

- Các chức năng đã được xác nhận trong phạm vi triển khai hoạt động đúng yêu cầu.
- Các nghiệp vụ tuân thủ quy tắc đã được thống nhất.
- Phân quyền và kiểm soát truy cập hoạt động chính xác.
- Dữ liệu được lưu trữ, truy xuất và xử lý đảm bảo tính toàn vẹn.
- Các chức năng chính được kiểm thử và có kết quả kiểm thử.
- Các dịch vụ AI được đánh giá theo tiêu chí phù hợp với từng bài toán.
- Giao diện và trải nghiệm sử dụng đáp ứng yêu cầu của các nhóm người dùng.
- Tài liệu kỹ thuật và hướng dẫn sử dụng cần thiết được hoàn thiện.

## 11. Quản lý thay đổi và truy vết yêu cầu

- Mọi thay đổi yêu cầu phải được ghi nhận và xem xét trước khi triển khai.
- Không tự ý thêm, xóa hoặc thay đổi phạm vi chức năng đã được xác nhận.
- Mỗi yêu cầu cần có mã định danh để phục vụ truy vết.
- Yêu cầu cần được liên kết với chức năng, Use Case, thiết kế, mã nguồn và kiểm thử tương ứng.
- Các yêu cầu chưa rõ ràng phải được ghi nhận để xác nhận trước khi triển khai.
- Khi có thay đổi, cần đánh giá ảnh hưởng đến kiến trúc, cơ sở dữ liệu, chức năng và các tài liệu liên quan.

**Tài liệu liên quan:**

- `DS_CHUC_NANG.md`: Danh sách nhóm chức năng và chức năng chi tiết.
- `USE_CASES.md`: Đặc tả các trường hợp sử dụng.
- `ARCHITECTURE.md`: Kiến trúc tổng thể và công nghệ sử dụng.
- `DB_CONVENTIONS.md`: Quy ước thiết kế và triển khai cơ sở dữ liệu.
- `AGENTS.md`: Quy định và hướng dẫn dành cho agent khi làm việc với dự án.