# DS_CHUC_NANG.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Mã `SAMS-NN.MM` và MOD-16, MOD-17 là đề xuất (OPEN-016).
Actor theo `REQUIREMENTS.md` mục 4. "Đợt" theo lộ trình đề xuất (1–6). Trạng thái triển khai chi tiết nằm ở bảng cuối tài liệu.

## MOD-01 – Tổ chức đào tạo

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-10.01 | Khung giờ và ràng buộc | In Progress (khung giờ có; ràng buộc cấu hình được chưa có) |
| SAMS-10.02 | Chỉnh sửa lịch, phát hiện trùng | In Progress (trùng phòng, giảng viên; chưa có trùng nhóm người học) |
| SAMS-10.03 | Phê duyệt, công bố, lịch sử | In Progress |
| SAMS-10.04 | Xem lịch học, lịch dạy | In Progress (xem theo giảng viên, phòng, lớp; lịch cá nhân chờ đăng ký học phần) |
| SAMS-15.02 | Nhật ký và audit | In Progress (mới ghi cho thời khóa biểu) |
| SAMS-08.01 | Kế hoạch giảng dạy | In Progress (mới nhập được kế hoạch, chưa gợi ý số lớp) |
| SAMS-08.02 | Mở, điều chỉnh, hủy lớp học phần | In Progress |
| SAMS-08.03 | Giảng viên, sĩ số, phòng của lớp | In Progress (phòng gán ở thời khóa biểu) |
| SAMS-16.01 | Cơ sở, khu giảng đường, phòng, loại phòng | In Progress (tòa nhà là một ô nhập chữ) |
| SAMS-16.02 | Sức chứa, thiết bị, tình trạng | In Progress |
| SAMS-03.01 | Hồ sơ người học | In Progress |
| SAMS-03.02 | Khóa tuyển sinh, chương trình đang học | In Progress |
| SAMS-03.03 | Trạng thái học tập | In Progress (chưa có quy tắc chuyển trạng thái) |
| SAMS-03.04 | Lớp hành chính, nhóm người học | In Progress (mới có lớp hành chính) |
| SAMS-04.01 | Hồ sơ, đơn vị, chuyên môn giảng viên | In Progress (chưa áp phạm vi theo đơn vị) |
| SAMS-05.01 | Khung chương trình, bắt buộc, tự chọn | In Progress |
| SAMS-05.02 | Phiên bản theo khóa, trình độ, loại hình | In Progress |
| SAMS-06.01 | Học phần, tín chỉ, số tiết | In Progress |
| SAMS-06.02 | Tiên quyết, học trước, song hành | In Progress |
| SAMS-02.02 | Tài khoản người dùng | In Progress |
| SAMS-02.03 | Vai trò, quyền, phạm vi dữ liệu | In Progress (gán vai trò kèm đơn vị; chưa áp phạm vi vào truy vấn dữ liệu, chưa tạo vai trò mới) |
| SAMS-01.01 | Khoa, viện, bộ môn | ACT-02 | 1 |
| SAMS-01.02 | Ngành, chuyên ngành | ACT-02 | 1 |
| SAMS-01.03 | Trình độ, loại hình, phương thức đào tạo | ACT-02 | 1 |

## MOD-02 – Người dùng và phân quyền

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-02.01 | Đăng nhập, đăng xuất | Tất cả | 1 |
| SAMS-02.02 | Tài khoản người dùng | ACT-01 | 1 |
| SAMS-02.03 | Vai trò, quyền, phạm vi dữ liệu | ACT-01 | 1 |

## MOD-03 – Người học

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-03.01 | Hồ sơ người học | ACT-02 | 2 |
| SAMS-03.02 | Khóa tuyển sinh, chương trình đang học | ACT-02 | 2 |
| SAMS-03.03 | Trạng thái học tập | ACT-02 | 2 |
| SAMS-03.04 | Lớp hành chính, nhóm người học | ACT-02, ACT-03 | 2 |

## MOD-04 – Giảng viên

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-04.01 | Hồ sơ, đơn vị, chuyên môn | ACT-02, ACT-03 | 2 |
| SAMS-04.02 | Phân công và khối lượng giảng dạy | ACT-03 | 2 |
| SAMS-04.03 | Lịch bận, nguyện vọng | ACT-04 | 2 |

## MOD-05 – Chương trình đào tạo

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-05.01 | Khung chương trình, bắt buộc, tự chọn | ACT-02 | 2 |
| SAMS-05.02 | Phiên bản theo khóa, trình độ, loại hình | ACT-02 | 2 |
| SAMS-05.03 | Điều kiện hoàn thành chương trình | ACT-02 | 2 |

## MOD-06 – Học phần

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-06.01 | Học phần, tín chỉ, số tiết | ACT-02 | 2 |
| SAMS-06.02 | Tiên quyết, học trước, song hành | ACT-02 | 2 |
| SAMS-06.03 | Đề cương học phần | ACT-03, ACT-04 | 2 |

## MOD-07 – Năm học và học kỳ

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-07.01 | Năm học, học kỳ | ACT-02 | 1 |
| SAMS-07.02 | Mốc thời gian đào tạo | ACT-02 | 1 |

## MOD-08 – Lớp học phần và kế hoạch giảng dạy

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-08.01 | Kế hoạch giảng dạy | ACT-02, ACT-03 | 2 |
| SAMS-08.02 | Mở, điều chỉnh, hủy lớp học phần | ACT-02 | 2 |
| SAMS-08.03 | Giảng viên, sĩ số, phòng của lớp | ACT-02, ACT-03 | 2 |

## MOD-09 – Đăng ký học phần

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-09.01 | Đợt đăng ký và quy tắc | ACT-02 | 4 |
| SAMS-09.02 | Tra cứu lớp được phép đăng ký | ACT-05 | 4 |
| SAMS-09.03 | Đăng ký, hủy, điều chỉnh | ACT-05 | 4 |
| SAMS-09.04 | Kiểm tra điều kiện, sĩ số, trùng lịch | Hệ thống | 4 |
| SAMS-09.05 | Danh sách và thống kê đăng ký | ACT-02 | 4 |

## MOD-10 – Thời khóa biểu

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-10.01 | Khung giờ và ràng buộc | ACT-02 | 3 |
| SAMS-10.02 | Chỉnh sửa lịch, phát hiện trùng | ACT-02 | 3 |
| SAMS-10.03 | Phê duyệt, công bố, lịch sử | ACT-02 | 3 |
| SAMS-10.04 | Xem lịch học, lịch dạy | ACT-05, ACT-04 | 3 |

## MOD-11 – Kết quả học tập

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-11.01 | Điểm thành phần, tổng kết | ACT-04 | 4 |
| SAMS-11.02 | Duyệt và công bố điểm | ACT-02 | 4 |
| SAMS-11.03 | Học lại, cải thiện, tín chỉ tích lũy | ACT-02 | 4 |

## MOD-12 – Tiến độ học tập

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-12.01 | Tiến độ và học phần còn thiếu | ACT-05 | 4 |
| SAMS-12.02 | Cảnh báo chậm tiến độ | ACT-05, ACT-06 | 4 |

## MOD-13 – Tư vấn học tập

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-13.01 | Theo dõi và ghi nhận tư vấn | ACT-06 | 5 |

## MOD-14 – Thống kê và báo cáo

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-14.01 | Quy mô người học, lớp, đăng ký | ACT-02, ACT-03 | 6 |
| SAMS-14.02 | Khối lượng giảng dạy, sử dụng phòng | ACT-02, ACT-03 | 6 |
| SAMS-14.03 | Kết quả học tập theo nhiều chiều | ACT-02, ACT-03 | 6 |

## MOD-15 – Quản trị hệ thống

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-15.01 | Cấu hình hệ thống | ACT-01 | 1 |
| SAMS-15.02 | Nhật ký và audit | ACT-01 | 1 |

## MOD-16 – Phòng học và cơ sở vật chất (đề xuất)

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-16.01 | Cơ sở, khu giảng đường, phòng, loại phòng | ACT-02 | 2 |
| SAMS-16.02 | Sức chứa, thiết bị, tình trạng | ACT-02 | 2 |
| SAMS-16.03 | Lịch sử sử dụng phòng | ACT-02 | 2 |

## MOD-17 – Dịch vụ AI (đề xuất)

| Mã | Chức năng | Actor | Đợt |
|---|---|---|---|
| SAMS-17.01 | Sinh và so sánh phương án thời khóa biểu | ACT-02 | 3 |
| SAMS-17.02 | Giải thích điểm chất lượng, lý do không có lời giải | ACT-02 | 3 |
| SAMS-17.03 | Gợi ý học phần và lộ trình theo học kỳ | ACT-05, ACT-06 | 5 |
| SAMS-17.04 | Chatbot hỏi đáp quy chế có nguồn | Tất cả | 5 |
| SAMS-17.05 | Chatbot tra cứu dữ liệu theo quyền | Tất cả | 5 |
| SAMS-17.06 | Phân tích phòng, giảng viên, lịch, kết quả | ACT-02, ACT-03 | 6 |
| SAMS-17.07 | Đề xuất tối ưu, so sánh trước và sau | ACT-02 | 6 |

## Hoãn, chờ OPEN-013

Tài chính và học phí (FR-11), tuyển sinh (FR-12), thông báo (FR-15). Chưa cấp mã.

## Tiến độ triển khai

Cập nhật 2026-12-15. Trạng thái: **In Progress** nghĩa là đã có mã nhưng chưa đủ kiểm thử và chưa duyệt.

| Mã | Chức năng | Trạng thái |
|---|---|---|
| SAMS-02.01 | Đăng nhập, đăng xuất | In Progress |
| SAMS-01.01 | Khoa, viện, bộ môn | In Progress (chưa chọn đơn vị cha trên giao diện) |
| SAMS-01.02 | Ngành, chuyên ngành | In Progress |
| SAMS-01.03 | Trình độ, loại hình, phương thức đào tạo | In Progress |
| SAMS-07.01 | Năm học, học kỳ | In Progress |
| SAMS-09.01 | Đợt đăng ký và quy tắc | In Progress (mặc định hệ chính quy 14–25 tín chỉ, cấu hình được) |
| SAMS-09.02 | Tra cứu lớp được phép đăng ký | In Progress |
| SAMS-09.03 | Đăng ký, hủy, điều chỉnh | In Progress |
| SAMS-09.04 | Kiểm tra điều kiện, sĩ số, trùng lịch | In Progress |
| SAMS-09.05 | Danh sách và thống kê đăng ký | In Progress |
| SAMS-11.01 | Điểm thành phần, tổng kết | In Progress (mới có nhập điểm tổng kết `CourseResults`, chưa có điểm thành phần) |
| SAMS-11.02 | Duyệt và công bố điểm | In Progress (tạm dùng quyền `registration.write`) |

Các chức năng còn lại: Not Started.
