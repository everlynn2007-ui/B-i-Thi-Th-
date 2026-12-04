# GAM106 - Đề thi thử 1

Backend Web API quản lý Giảng viên - Lớp học - Sinh viên.

## Chạy

Yêu cầu .NET SDK 11 (đã cài sẵn máy này).

```bash
cd Gam106Backend
dotnet run
```

Swagger: `http://localhost:<port>/swagger` (port in ra khi chạy, mặc định `https://localhost:7xxx`).

Dữ liệu khởi tạo tự động khi chạy: 2 giảng viên, 3 lớp, 10 sinh viên. Mật khẩu mặc định `Abc@123`.

## Tài khoản mẫu

| Vai trò | Đăng nhập bằng | Mã |
|---|---|---|
| Giảng viên | MSGV | `GV001`, `GV002` |
| Sinh viên | MSSV | `SV001` ... `SV010` |

## Xác thực

- `POST /api/auth/login` trả về thông tin user, **không trả token trong body**.
- JWT được ghi vào cookie `HttpOnly` (`Secure` khi dùng HTTPS, `SameSite=Lax`). JavaScript không đọc được token.
- Swagger "Try it out" gửi cookie tự động, không cần dán token.
- Muốn thử bằng header: `Authorization: Bearer <token>` (token lấy từ cookie trong DevTools).
- `POST /api/auth/logout` xóa cookie.

## API

Chung (cần đăng nhập):

| Method | Endpoint | Chức năng |
|---|---|---|
| POST | `/api/auth/login` | Đăng nhập |
| POST | `/api/auth/logout` | Đăng xuất |
| GET | `/api/auth/me` | Thông tin cá nhân |
| POST | `/api/auth/change-password` | Đổi mật khẩu (cần mật khẩu hiện tại) |

Giảng viên:

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/teacher/classes` | Lớp mình phụ trách |
| POST | `/api/teacher/classes` | Tạo lớp |
| PUT | `/api/teacher/classes/{id}/name` | Đổi tên lớp |
| DELETE | `/api/teacher/classes/{id}` | Xóa lớp (chỉ khi hết sinh viên) |
| GET | `/api/teacher/classes/{id}/students?search=` | Danh sách sinh viên, tìm theo MSSV/họ tên |
| POST | `/api/teacher/classes/{id}/students` | Thêm sinh viên |
| PUT | `/api/teacher/students/{id}` | Sửa họ tên, ngày sinh, email |
| PATCH | `/api/teacher/students/{id}/class` | Chuyển lớp (cùng giảng viên) |
| DELETE | `/api/teacher/students/{id}` | Xóa sinh viên |
| POST | `/api/teacher/students/{id}/reset-password` | Reset về `Abc@123` |

Sinh viên:

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/student/class` | Lớp và giảng viên phụ trách |
| GET | `/api/student/classmates` | Bạn cùng lớp (MSSV, họ tên) |

## Đẩy GitHub

Tạo repository **Public** trên GitHub rồi chạy:

```bash
git init
git add .
git commit -m "GAM106 exam 1 backend"
git remote add origin https://github.com/<user>/<repo>.git
git push -u origin main
```

## Ghi chú

- Dùng EF Core InMemory: dữ liệu reset mỗi lần restart app, không cần cài SQL.
- Đổi `Jwt:Key` trong `appsettings.json` khi deploy thật.
- Mật khẩu lưu dạng PBKDF2-SHA256 (salt riêng từng tài khoản). API không trả về mật khẩu.
- Giảng viên chỉ thao tác được lớp/sinh viên của mình; sinh viên bị chặn khỏi API giảng viên (403).
