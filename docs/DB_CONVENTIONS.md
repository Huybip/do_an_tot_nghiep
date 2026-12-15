# DB_CONVENTIONS.md – SAMS AI

**Trạng thái: Approved (DEC-022).** Áp dụng cho SQL Server Express và EF Core.

## 1. Đặt tên

| Đối tượng | Quy ước | Ví dụ |
|---|---|---|
| Schema | chữ thường, theo module | `org`, `academic`, `learner`, `registration` |
| Bảng | PascalCase, số nhiều | `CourseSections` |
| Cột | PascalCase, tiếng Anh | `StudentCode` |
| Khóa chính | `Id` | `Students.Id` |
| Khóa ngoại | `<Entity>Id` | `MajorId` |
| Boolean | `Is...`, `Has...` | `IsActive` |
| Constraint, Index | `PK_`, `FK_`, `UQ_`, `CK_`, `IX_` + bảng + cột | `UQ_Students_StudentCode` |

Schema dự kiến: `auth`, `org`, `academic`, `learner`, `lecturer`, `facility`, `registration`, `timetable`, `grade`, `ai`, `audit`.

## 2. Khóa và Index

- PK: `int IDENTITY`; bảng ghi nhiều (log, tin nhắn) dùng `bigint`.
- Mã nghiệp vụ (mã người học, mã học phần) là cột riêng có `UNIQUE`, không làm PK.
- Tạo index cho khóa ngoại và các truy vấn thực tế. Không tạo index khi chưa có truy vấn dùng đến.

## 3. Kiểu dữ liệu

| Dữ liệu | Kiểu |
|---|---|
| Chuỗi tiếng Việt | `nvarchar(n)`, ghi rõ độ dài |
| Mã | `varchar(20)` đến `varchar(50)` |
| Số tín chỉ | `decimal(4,1)` |
| Điểm | `decimal(4,2)` |
| Tiền | `decimal(18,2)` |
| Ngày | `date` |
| Thời điểm | `datetime2(0)`, lưu UTC |
| Trạng thái cố định | `tinyint` ánh xạ enum, có `CK_` |
| Danh mục nhà trường thay đổi được | bảng danh mục |

## 4. Quan hệ và toàn vẹn

- Chuẩn hóa đến 3NF; muốn lưu dư phải ghi lý do.
- Quan hệ nhiều-nhiều dùng bảng trung gian có tên nghiệp vụ.
- `ON DELETE` mặc định `NO ACTION`; chỉ `CASCADE` cho dữ liệu con không tồn tại độc lập.
- Trình độ đào tạo, loại hình đào tạo, phương thức tổ chức là ba danh mục riêng.
- Quy tắc đăng ký (giới hạn tín chỉ, thời hạn) lưu theo chương trình đào tạo hoặc đợt đăng ký, không hardcode.
- Module khác truy cập dữ liệu qua interface của Application; khóa ngoại liên schema được phép.

## 5. Cột chung, xóa và đồng thời

- Bảng nghiệp vụ có `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`.
- Xóa mềm bằng `IsDeleted` cho dữ liệu nghiệp vụ; UNIQUE dùng filtered index `WHERE IsDeleted = 0`.
- Dữ liệu dễ ghi đè (sĩ số, điểm, thời khóa biểu) có cột `RowVersion`.
- Giữ chỗ khi đăng ký phải nằm trong transaction để không vượt sĩ số.
- Lịch sử sửa điểm và thời khóa biểu ghi vào schema `audit`.

## 6. Migration

- Đề xuất dùng EF Core Migrations.
- Tên migration: PascalCase, mô tả thay đổi, ví dụ `AddCourseSections` (EF tự thêm tiền tố thời gian).
- Không sửa migration đã áp dụng trên môi trường dùng chung.
- Xem script SQL trước khi chạy; thay đổi có nguy cơ mất dữ liệu cần phê duyệt và sao lưu.

## 7. Dữ liệu mẫu

Chỉ dùng dữ liệu giả. Không đưa dữ liệu thật, file backup hay connection string vào repository.
