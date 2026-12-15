# OPEN_QUESTIONS.md – SAMS AI

Các vấn đề chờ người phụ trách dự án hoặc Tech Lead xác nhận. "Đề xuất" chưa phải quyết định.
Trạng thái: `Pending Decision` → `Confirmed` (ghi thêm DEC-ID) hoặc `Deferred`. Không xóa mục cũ.

## OPEN-001 – Nâng cấp .NET 8

- Bối cảnh: .NET 8 hết hỗ trợ từ 10/11/2026 (DEC-004 đang chọn .NET 8).
- Phương án và ảnh hưởng: A. Giữ .NET 8: không đổi quyết định, không còn bản vá bảo mật. B. Chuyển .NET 10 LTS: phải sửa DEC-004, cần cài runtime 10. C. Chuyển .NET 11 STS (SDK 11.0.100 đã có): phải sửa DEC-004; hết hỗ trợ 14/11/2028, cùng ngày .NET 10.
- Đề xuất: C
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-012, 2026-12-11)

## OPEN-002 – Vector Database

- Bối cảnh: Cần cho Chatbot RAG.
- Phương án và ảnh hưởng: A. Chọn ngay: sớm cố định hạ tầng. B. Hoãn đến đợt làm Chatbot: đánh giá được theo dữ liệu thật.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-013, 2026-12-11)

## OPEN-003 – Redis

- Bối cảnh: Cache chưa có nhu cầu đo được.
- Phương án và ảnh hưởng: A. Dùng ngay: thêm thành phần vận hành. B. Chưa dùng, xét lại khi đo hiệu năng.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-014, 2026-12-11)

## OPEN-004 – Authentication

- Bối cảnh: JWT mới ở mức đề xuất.
- Phương án và ảnh hưởng: A. JWT + refresh token: cần cơ chế thu hồi. B. Cookie session: đơn giản, cần chống CSRF. C. SSO của trường: phụ thuộc hạ tầng trường.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-015, 2026-12-11)

## OPEN-005 – Authorization

- Bối cảnh: Cần chốt vai trò và quyền.
- Phương án và ảnh hưởng: A. RBAC cố định theo vai trò: đơn giản, ít linh hoạt. B. RBAC + permission cấu hình được: linh hoạt, nhiều việc hơn.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-016, 2026-12-11)

## OPEN-006 – Phạm vi dữ liệu theo vai trò

- Bối cảnh: Khoa chỉ xem dữ liệu khoa, người học chỉ xem dữ liệu của mình.
- Phương án và ảnh hưởng: A. Gắn phạm vi đơn vị vào việc gán vai trò. B. Viết quy tắc riêng từng API: dễ sót.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-017, 2026-12-11)

## OPEN-007 – Giao tiếp Backend và AI Backend

- Bối cảnh: Xếp lịch có thể chạy lâu.
- Phương án và ảnh hưởng: A. Chỉ REST đồng bộ: dễ timeout. B. REST nội bộ, tác vụ dài trả mã tác vụ để hỏi trạng thái.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-018, 2026-12-11)

## OPEN-008 – Background Jobs

- Bối cảnh: Cần cho xếp lịch và lập chỉ mục tài liệu.
- Phương án và ảnh hưởng: A. BackgroundService của ASP.NET Core: không thêm package, mất hàng đợi khi khởi động lại nếu không lưu DB. B. Hangfire: thêm package, có sẵn lưu trữ và thử lại.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-019, 2026-12-11)

## OPEN-009 – Docker và triển khai

- Bối cảnh: Chưa có môi trường đích.
- Phương án và ảnh hưởng: A. Docker Compose cho môi trường phát triển. B. Cài trực tiếp trên máy.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-020, 2026-12-11)

## OPEN-010 – Logging và Monitoring

- Bối cảnh: Prometheus, Grafana mới là đề xuất.
- Phương án và ảnh hưởng: A. Log có cấu trúc, chưa làm monitoring. B. Làm đủ Prometheus + Grafana ngay.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-021, 2026-12-11)

## OPEN-011 – Quy ước Database

- Bối cảnh: `DB_CONVENTIONS.md` đang là bản nháp.
- Phương án và ảnh hưởng: A. Duyệt bản nháp. B. Chỉnh sửa trước khi duyệt. Chưa duyệt thì chưa tạo ERD chính thức.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-022, 2026-12-11)

## OPEN-012 – Tên file danh sách chức năng

- Bối cảnh: Prompt ghi `DS_CHUC_NANG_CVHT.md`; repo dùng `DS_CHUC_NANG.md`.
- Phương án và ảnh hưởng: A. Giữ tên của repo: khớp AGENTS.md. B. Đổi sang tên CVHT: phải sửa nhiều tham chiếu, dễ hiểu nhầm là phần mềm cố vấn.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-023, 2026-12-11)

## OPEN-013 – Phạm vi tài chính, tuyển sinh, thông báo

- Bối cảnh: Có trong REQUIREMENTS.md (FR-11, FR-12, FR-15), prompt không yêu cầu quản lý học phí, quy trình tuyển sinh.
- Phương án và ảnh hưởng: A. Làm trong đợt này: khối lượng tăng. B. Hoãn, ghi rõ ngoài phạm vi đợt đầu.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-024, 2026-12-11)

## OPEN-014 – Hệ đào tạo hỗ trợ đợt đầu

- Bối cảnh: Prompt yêu cầu chính quy, sau đại học, từ xa, vừa làm vừa học.
- Phương án và ảnh hưởng: A. Làm đủ quy trình cả bốn: cần quy chế của từng hệ. B. Mô hình dữ liệu cho cả bốn, quy trình chính quy trước.
- Đề xuất: B
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-025, 2026-12-11)

## OPEN-015 – Tổ chức dịch vụ AI

- Bối cảnh: ARCHITECTURE.md ghi một app `AI/app`; README.md chia bốn thư mục dịch vụ.
- Phương án và ảnh hưởng: A. Một FastAPI chia module: dễ vận hành. B. Bốn dịch vụ: mở rộng riêng, vận hành phức tạp.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-026, 2026-12-11)

## OPEN-016 – Định dạng mã chức năng và module mới

- Bối cảnh: Chưa có mã chức năng được duyệt; phòng học và AI chưa có mã module.
- Phương án và ảnh hưởng: A. `SAMS-NN.MM` theo MOD-NN, thêm MOD-16 (phòng học), MOD-17 (AI). B. `CVHT-NN.MM` như prompt.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-027, 2026-12-11)

## OPEN-017 – Phương pháp gợi ý học phần

- Bối cảnh: Prompt: luật và lập kế hoạch; tài liệu repo: scikit-learn, XGBoost, LightGBM.
- Phương án và ảnh hưởng: A. Luật + lập kế hoạch trước: giải thích được, không cần dữ liệu huấn luyện. B. ML ngay: chưa có dữ liệu lịch sử.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-028, 2026-12-11)

## OPEN-019 – Điều kiện duyệt và vòng đời phiên bản chương trình đào tạo

- Bối cảnh: Cần quy tắc duyệt chương trình và cách các phiên bản cùng tồn tại; chưa có quy chế xác nhận.
- Phương án và ảnh hưởng: A. Duyệt khi tổng tín chỉ học phần không thấp hơn tín chỉ yêu cầu; các phiên bản đã duyệt cùng tồn tại, người học gắn với một phiên bản cụ thể; sửa là tạo phiên bản mới. B. Thêm điều kiện chi tiết theo nhóm tự chọn, tín chỉ tối thiểu từng khối: chính xác hơn nhưng cần quy chế từng hệ.
- Đề xuất: A trước (đã cài đặt tạm), mở rộng B khi có quy chế.
- Cần xác nhận: Chọn phương án nào, và ai có quyền duyệt?
- Trạng thái: Pending Decision

## OPEN-020 – Hồ sơ người học: trường bắt buộc, trạng thái và dữ liệu cá nhân

- Bối cảnh: Hồ sơ hiện có mã, họ tên, ngày sinh, email, điện thoại; trạng thái Đang học, Bảo lưu, Thôi học, Đã tốt nghiệp. Chưa có quy chế xác nhận trường bắt buộc, quy tắc chuyển trạng thái, và chính sách lưu CCCD, địa chỉ.
- Phương án và ảnh hưởng: A. Giữ tối thiểu như hiện tại, thêm trường khi có yêu cầu: ít dữ liệu nhạy cảm. B. Thêm đầy đủ hồ sơ ngay: cần chính sách bảo vệ dữ liệu và phân quyền chi tiết.
- Đề xuất: A. Lớp hành chính phải cùng ngành (hoặc ngành cha) và khóa với chương trình đào tạo của người học (đã cài đặt tạm).
- Cần xác nhận: Trường nào bắt buộc, trạng thái nào được chuyển sang trạng thái nào?
- Trạng thái: Pending Decision

## OPEN-021 – Điều kiện mở lớp và trạng thái lớp học phần

- Bối cảnh: Lớp có bốn trạng thái Dự kiến, Đang mở đăng ký, Đã đóng, Đã hủy; chưa có quy chế về điều kiện mở lớp, sĩ số tối thiểu, hay xử lý khi hủy lớp đã có người đăng ký.
- Phương án và ảnh hưởng: A. Mở lớp không cần giảng viên hay thời khóa biểu, hủy lớp chỉ khi chưa có đăng ký (đã cài đặt tạm): đơn giản, có thể mở lớp thiếu điều kiện. B. Bắt buộc có giảng viên, lịch học và sĩ số tối thiểu mới được mở đăng ký, kèm quy trình chuyển đăng ký khi hủy: chặt chẽ hơn, cần quy chế.
- Đề xuất: A trước; chuyển B khi có thời khóa biểu và đăng ký học phần.
- Cần xác nhận: Điều kiện nào bắt buộc trước khi mở đăng ký? Khi hủy lớp đã có đăng ký thì xử lý ra sao?
- Trạng thái: Pending Decision

## OPEN-022 – Quy tắc thời khóa biểu và người duyệt

- Bối cảnh: Cần xác nhận mức độ của từng quy tắc, cách tính tuần, và ai được duyệt, công bố.
- Phương án và ảnh hưởng: A. Trùng phòng, giảng viên, sức chứa, loại phòng, phòng không dùng được là lỗi chặn duyệt; thiếu tiết là cảnh báo; chỉ Admin duyệt và công bố (đã cài đặt tạm). B. Thiếu tiết cũng là lỗi; thêm trùng nhóm người học, lịch bận giảng viên; người duyệt khác người soạn: chặt hơn nhưng cần dữ liệu lịch bận và nhóm người học.
- Đề xuất: A trước, thêm lịch bận giảng viên và trùng người học khi có đăng ký học phần.
- Cần xác nhận: Số tiết học phần là tổng cả học kỳ hay mỗi tuần? Tuần 1 tính từ ngày nào? Ai có quyền duyệt và công bố?
- Trạng thái: Pending Decision

## OPEN-018 – Dùng LLM bên ngoài cho Chatbot

- Bối cảnh: AGENTS.md cấm gửi dữ liệu sinh viên ra ngoài khi chưa duyệt.
- Phương án và ảnh hưởng: A. API LLM bên ngoài, chỉ gửi tài liệu công khai và dữ liệu đã ẩn danh. B. Mô hình tự chạy: giữ dữ liệu nội bộ, cần phần cứng.
- Đề xuất: A
- Cần xác nhận: Chọn phương án nào?
- Trạng thái: Confirmed (DEC-029, 2026-12-11)

## OPEN-023 – Quy chế đăng ký chính thức theo hệ đào tạo

- Bối cảnh: Chưa có quy chế chính thức được cung cấp cho từng hệ đào tạo. DEC-030 cho phép triển khai trước cho hệ chính quy bằng cấu hình có thể chỉnh sửa.
- Phương án và ảnh hưởng: A. Giữ cấu hình tạm 14–25 tín chỉ và tiên quyết theo kết quả đạt: có thể kiểm thử quy trình ngay nhưng phải đối chiếu lại khi có quy chế. B. Thay bằng quy chế chính thức theo từng hệ: chính xác hơn nhưng chờ tài liệu của nhà trường.
- Đề xuất: A trong giai đoạn hiện tại, không coi các giá trị này là quy chế chính thức.
- Cần xác nhận: Khi có quy chế, các giá trị và cách kiểm tra tương ứng của từng hệ là gì?
- Trạng thái: Pending Decision (đang áp dụng tạm theo DEC-030)

## OPEN-024 – Thời điểm áp dụng tín chỉ tối thiểu

- Bối cảnh: Đăng ký học phần diễn ra từng lần, trong khi giới hạn tối thiểu 14 tín chỉ không thể dùng để chặn lần đăng ký đầu tiên.
- Phương án và ảnh hưởng: A. Chỉ chặn giới hạn tối đa trong từng lần thêm, kiểm tra tối thiểu khi xác nhận/đóng đợt: không khóa người học giữa chừng nhưng cần bước xác nhận sau. B. Chặn mọi thao tác khi tổng chưa đạt tối thiểu: không phù hợp với quy trình đăng ký từng học phần.
- Đề xuất: A tạm thời; lượt triển khai này lưu và hiển thị mức tối thiểu nhưng chưa có bước xác nhận/đóng đợt.
- Cần xác nhận: Nhà trường muốn kiểm tra 14 tín chỉ ở bước xác nhận nào và xử lý người học dưới mức tối thiểu ra sao?
- Trạng thái: Pending Decision

## OPEN-025 – Ngưỡng đạt học phần cho `CourseResults`

- Bối cảnh: Bảng `grade.CourseResults` lưu `TotalScore` (0–10) và `IsPassed` (đạt/không đạt) dùng để xét điều kiện tiên quyết, nhưng quy chế chính thức về điểm đạt theo từng hệ đào tạo chưa được cung cấp.
- Phương án và ảnh hưởng: A. Gợi ý tạm `TotalScore >= 4.0` trên giao diện và cho phép nhân viên bật/tắt `IsPassed` trước khi công bố: linh hoạt theo nhiều hệ nhưng phụ thuộc thao tác kiểm tra của nhân viên. B. Cố định ngưỡng tự động theo quy chế từng hệ đào tạo: chặt chẽ hơn nhưng cần cấu hình theo hệ.
- Đề xuất: A trong giai đoạn kiểm thử hiện tại; khi có quy chế chính thức sẽ chốt công thức tính `IsPassed` và điểm thành phần (`GradeComponents`, `Grades`).
- Cần xác nhận: Ngưỡng điểm đạt tối thiểu theo từng hệ đào tạo là bao nhiêu và có tách quyền nhập điểm với quyền công bố kết quả hay không?
- Trạng thái: Pending Decision
