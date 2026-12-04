# GAM106 - Đề thi thử 1 - Bộ test case

Ngày test: 2026-12-04. Môi trường: .NET SDK 11, Swagger UI `http://localhost:5080/swagger`, EF Core InMemory.
Cách test: thao tác trực tiếp trên Swagger UI ("Try it out" → "Execute") và curl với cookie jar. Ảnh chụp là response thật từ server, không phải mock.

**Kết quả: 36/36 PASS, 0 FAIL.**

Legend: ✅ PASS. Ảnh nằm trong `screenshots/`. Log raw nằm ở `evidence-*.txt`.

## A. Mức 1 - Source chạy được, Swagger đầy đủ API

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC01 | App chạy, mở Swagger | `dotnet run` → mở `/swagger` | Swagger UI hiện tiêu đề GAM106 | Hiển thị `GAM106 Backend API v1`, OAS 3.0 | ✅ | [01-swagger-overview.png](screenshots/01-swagger-overview.png) |
| TC02 | Đủ API hệ thống | Đếm operation trong `/swagger/v1/swagger.json` | 16 endpoint (Auth 4, Student 2, Teacher 10) | Trả về đúng 16 path, HTTP 200 | ✅ | [01-swagger-overview.png](screenshots/01-swagger-overview.png) |
| TC03 | Build không lỗi | `dotnet build` | 0 error, 0 warning | Build succeeded, 0 warning, 0 error | ✅ | `dotnet build` output |

## B. Mức 2 - Nghiệp vụ Phần III

### Dữ liệu khởi tạo

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC04 | ≥2 giảng viên | Đăng nhập `GV001`, `GV002` / `Abc@123` | Cả 2 đăng nhập, role `Teacher` | Đều 200, đúng role | ✅ | [22-login-teacher2.png](screenshots/22-login-teacher2.png), `evidence-full-flow.txt` |
| TC05 | ≥3 lớp, ≥10 sinh viên | Login `GV001` → `GET /api/teacher/classes`; login lần lượt `SV001`..`SV010` | 3 lớp, 10 tài khoản sinh viên dùng được | GV001 thấy 2 lớp, GV002 thấy 1 lớp; SV001..SV010 login 200 | ✅ | [05-teacher-classes.png](screenshots/05-teacher-classes.png), `evidence-full-flow.txt` |
| TC06 | Mật khẩu mặc định `Abc@123` | Login 12 tài khoản mẫu bằng `Abc@123` | 12/200 | 12/200 | ✅ | `evidence-full-flow.txt` |

### Đăng nhập / xác thực

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC07 | Sinh viên login bằng MSSV | `POST /api/auth/login` `SV001`/`Abc@123` | 200, role `Student` | 200, `code=SV001`, `role=Student` | ✅ | [07-student-login.png](screenshots/07-student-login.png) |
| TC08 | Giảng viên login bằng MSGV | `POST /api/auth/login` `GV001`/`Abc@123` | 200, role `Teacher` | 200, `code=GV001`, `role=Teacher` | ✅ | [02-login-success.png](screenshots/02-login-success.png) |
| TC09 | Sai tài khoản hoặc mật khẩu | Login `GV001`/`sai` | 401, có message lỗi, không cấp cookie | 401, `Sai tài khoản hoặc mật khẩu` | ✅ | [03-login-fail-401.png](screenshots/03-login-fail-401.png) |
| TC10 | Chưa đăng nhập chỉ dùng login | `GET /api/auth/me` khi chưa có cookie | 401 | 401 | ✅ | `evidence-main-flow.txt` |

### Chức năng chung

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC11 | Xem thông tin cá nhân | Login GV001 → `GET /api/auth/me` | 200, trả id/code/name/email/role | 200, đúng thông tin GV001 | ✅ | [04-me-teacher.png](screenshots/04-me-teacher.png) |
| TC12 | Đổi mật khẩu cần mật khẩu hiện tại | `POST /api/auth/change-password` với `currentPassword=sai` | 400, từ chối | 400, `Mật khẩu hiện tại không đúng` | ✅ | `evidence-full-flow.txt` |
| TC13 | Đổi mật khẩu đúng | `currentPassword=Abc@123`, `newPassword=Xyz@789` → logout → login bằng mật khẩu mới | 200; login mới 200 | 200; login `Xyz@789` 200 | ✅ | `evidence-full-flow.txt` |
| TC14 | Đăng xuất | `POST /api/auth/logout` → `GET /api/auth/me` | 200; sau đó 401 | 200; sau đó 401 | ✅ | [24-logout-200.png](screenshots/24-logout-200.png), `evidence-main-flow.txt` |

### Chức năng giảng viên

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC15 | Xem danh sách lớp mình phụ trách | GV001 `GET /api/teacher/classes` | 2 lớp LOP01, LOP02 | 2 lớp, kèm sĩ số | ✅ | [05-teacher-classes.png](screenshots/05-teacher-classes.png) |
| TC16 | Tạo lớp mới, người tạo làm chủ | `POST /api/teacher/classes` `LOP91` | 201, lớp thuộc GV001 | 201, `id=5`, `code=LOP91` | ✅ | [12-create-class-201.png](screenshots/12-create-class-201.png) |
| TC17 | Mã lớp không trùng | Tạo lại `LOP01` | 400 | 400, `Mã lớp đã tồn tại` | ✅ | [13-duplicate-class-400.png](screenshots/13-duplicate-class-400.png) |
| TC18 | Cập nhật tên lớp mình phụ trách | `PUT /api/teacher/classes/4/name` | 200, tên đổi, mã giữ nguyên | 200, `code=LOP99`, name đổi | ✅ | `evidence-main-flow.txt` |
| TC19 | Xóa lớp chỉ khi hết sinh viên | `DELETE` lớp `LOP03` (có 3 SV) | 400, không xóa | 400, `Lớp còn sinh viên...` | ✅ | `evidence-cookie-httponly.txt` |
| TC20 | Xóa lớp rỗng | `DELETE` lớp vừa tạo sau khi chuyển SV đi | 200 | 200, `Xóa lớp thành công` | ✅ | [19-delete-empty-class-200.png](screenshots/19-delete-empty-class-200.png) |
| TC21 | Xem SV lớp mình, tìm theo MSSV/họ tên | `GET /api/teacher/classes/1/students?search=SV00` | 200, 4 SV khớp | 200, SV001..SV004 | ✅ | [06-student-search.png](screenshots/06-student-search.png) |
| TC22 | Thêm SV vào lớp mình | `POST /api/teacher/classes/5/students` `SV091` | 201, password khởi tạo `Abc@123` | 201; login `SV091`/`Abc@123` thành công ở flow curl | ✅ | [14-add-student-201.png](screenshots/14-add-student-201.png), `evidence-full-flow.txt` |
| TC23 | MSSV không trùng | Thêm lại `SV091` | 400 | 400, `MSSV đã tồn tại` | ✅ | [15-duplicate-student-400.png](screenshots/15-duplicate-student-400.png) |
| TC24 | Sửa họ tên/ngày sinh/email, không sửa MSSV | `PUT /api/teacher/students/12` | 200; response vẫn `code=SV091` | 200, code giữ nguyên | ✅ | [17-update-student-200.png](screenshots/17-update-student-200.png) |
| TC25 | Chuyển SV sang lớp khác cùng phụ trách | `PATCH /api/teacher/students/12/class` `targetClassId=2` | 200, SV thuộc lớp 2 | 200, `classroomId=2` | ✅ | [18-move-student-200.png](screenshots/18-move-student-200.png), [08-student-class.png](screenshots/08-student-class.png) |
| TC26 | Xóa SV khỏi hệ thống | `DELETE /api/teacher/students/12` | 200 | 200 | ✅ | [21-delete-student-200.png](screenshots/21-delete-student-200.png) |
| TC27 | Đặt lại mật khẩu SV về `Abc@123` | `POST /api/teacher/students/11/reset-password` → login bằng `Abc@123` | 200; login 200 | 200; login 200 | ✅ | [20-reset-password-200.png](screenshots/20-reset-password-200.png), `evidence-full-flow.txt` |

### Chức năng sinh viên

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC28 | Xem lớp mình + giảng viên phụ trách | `SV001` → `GET /api/student/class` | 200, trả lớp và GV | 200, LOP01 + GV001 | ✅ | [08-student-class.png](screenshots/08-student-class.png) |
| TC29 | Xem bạn cùng lớp, chỉ MSSV và họ tên | `GET /api/student/classmates` | 200, mỗi item chỉ `code`, `fullName` | 200, 3 bạn cùng lớp, đúng 2 field | ✅ | [09-classmates.png](screenshots/09-classmates.png) |

## C. Ràng buộc

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC30 | GV chỉ thao tác lớp/SV của mình | GV002 `GET /api/teacher/classes/1/students` | 404 | 404, `Không tìm thấy lớp` | ✅ | [23-ownership-404.png](screenshots/23-ownership-404.png), `evidence-cookie-httponly.txt` |
| TC31 | SV không dùng chức năng GV | SV001 `GET /api/teacher/classes` | 403 | 403 Forbidden | ✅ | [10-student-forbidden-403.png](screenshots/10-student-forbidden-403.png) |
| TC32 | Chưa login chỉ được login | Chưa có cookie gọi API thường | 401 | 401 | ✅ | `evidence-main-flow.txt` |
| TC33 | Mật khẩu lưu dạng hash | Kiểm tra entity + mọi response | Không API nào trả password; DB lưu PBKDF2 | Response chỉ có id/code/name/email/role; hash không bao giờ trả ra | ✅ | `Models/Entities.cs`, `Services/PasswordHasher.cs`, ảnh các response |

## D. Mức 3 và 4 - JWT, phân quyền, giấu token

| ID | Yêu cầu | Steps | Expected | Actual | Kết quả | Evidence |
|---|---|---|---|---|---|---|
| TC34 | Xác thực JWT | Login → cookie JWT → gọi API có cookie | 200 | 200; thiếu cookie → 401 | ✅ | [02-login-success.png](screenshots/02-login-success.png), [04-me-teacher.png](screenshots/04-me-teacher.png) |
| TC35 | Phân quyền theo role | GV vào API GV 200; SV vào API GV 403 | Đúng role | GV 200, SV 403 | ✅ | [05-teacher-classes.png](screenshots/05-teacher-classes.png), [10-student-forbidden-403.png](screenshots/10-student-forbidden-403.png) |
| TC36 | Giấu token đăng nhập | `curl -i POST /api/auth/login` | Response body không có token; `Set-Cookie` có `HttpOnly` | Body chỉ `message` + `user`; header `Set-Cookie: gam106_token=...; httponly` | ✅ | [02-login-success.png](screenshots/02-login-success.png), [evidence-cookie-httponly.txt](evidence-cookie-httponly.txt) |

## Ghi chú evidence

- `evidence-main-flow.txt`: log curl cho login sai/đúng, me, danh sách lớp, tìm SV, tạo/sửa/xóa, đổi mật khẩu, logout, 401/403.
- `evidence-full-flow.txt`: log curl cho 12 tài khoản seed, duplicate mã lớp/MSSV, update/move/xóa/reset password, đổi mật khẩu.
- `evidence-cookie-httponly.txt`: log `curl -i` cho thấy header `Set-Cookie: gam106_token=...; path=/; samesite=lax; httponly` và response body không chứa token; cũng chứa case GV002 bị chặn lớp của GV001 và xóa lớp còn SV bị từ chối.
- Ảnh chụp từ Swagger UI trong cùng phiên test; tên file đã kèm status HTTP (`201`, `400`, `401`, `403`, `404`).
