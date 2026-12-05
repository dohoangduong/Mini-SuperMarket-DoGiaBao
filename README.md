# Mini-SuperMarket-DoGiaBao

Hệ thống **Quản lý Siêu thị Mini** gồm Backend RESTful Web API (`MiniSupermarket.API`) và ứng dụng Desktop Client (`MiniSupermarket.WinForms`) được xây dựng trên **.NET 8.0**, tích hợp **bảo mật JWT (Stateless Authentication), phân quyền theo Role (`Admin` / `Cashier`) và kiểm tra dữ liệu đầu vào bằng Data Annotations**.

## Cấu trúc Solution

```text
Mini-SuperMarket-DoGiaBao/
├── Mini-SuperMarket-DoGiaBao.sln
├── .gitignore
├── README.md
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── appsettings.json
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── SessionManager.cs
    ├── FormLogin.cs / FormLogin.Designer.cs
    ├── FormMain.cs / FormMain.Designer.cs
    ├── FormCategoryManagement.cs / FormCategoryManagement.Designer.cs
    ├── FormCustomerManagement.cs / FormCustomerManagement.Designer.cs
    └── Program.cs
```

## Bảo mật JWT & Tài khoản Kiểm thử

- **Xác thực JWT Bearer:** Tất cả endpoint nghiệp vụ (`Categories` và `Customers`) yêu cầu header `Authorization: Bearer <token>` (ký `HS256`, thời hạn 2 giờ). Swagger UI (`https://localhost:7123/swagger`) có sẵn nút **Authorize** để dán `Bearer <token>` kiểm thử trực tiếp.
- **Tài khoản mẫu (`POST /api/auth/login`):**

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
|---|---|---|---|
| `admin` | `123456` | `Admin` | Toàn quyền: Nhóm hàng, Dashboard Admin, POS, Xem/Tìm/Thêm/Sửa/Xóa Khách hàng |
| `cashier` | `123456` | `Cashier` | Nhóm hàng, POS Thu ngân, Xem/Tìm/Thêm/Sửa Khách hàng (bị chặn khi Xóa KH & vào Dashboard Admin) |

## Danh sách API Endpoints

Base URL (HTTPS Development): `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### 1. Xác thực (`AuthController`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `POST` | `/api/auth/login` | Public | Đăng nhập (`admin`/`123456` hoặc `cashier`/`123456`), trả `{ success, token, role }` hoặc `401 Unauthorized` |

### 2. Phân hệ Nhóm hàng (`CategoriesController` — `[Authorize]`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/categories` | `Admin`, `Cashier` | Lấy toàn bộ danh sách nhóm hàng (5 bản ghi mẫu In-Memory) |
| `GET` | `/api/categories/{id}` | `Admin`, `Cashier` | Lấy chi tiết nhóm hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/categories/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm nhóm hàng theo tên (`400` nếu từ khóa rỗng) |
| `POST` | `/api/categories` | `Admin`, `Cashier` | Thêm mới nhóm hàng (`400` nếu tên rỗng, trả `201 Created`) |
| `PUT` | `/api/categories/{id}` | `Admin`, `Cashier` | Cập nhật nhóm hàng theo ID (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/categories/{id}` | `Admin`, `Cashier` | Xóa nhóm hàng theo ID (`204 NoContent` / `404 NotFound`) |
| `GET` | `/api/categories/admin-dashboard` | `Admin` | Kiểm tra quyền quản trị (`403 Forbidden` nếu là `Cashier`) |
| `GET` | `/api/categories/staff-pos` | `Admin`, `Cashier` | Kiểm tra màn hình POS Thu ngân |

### 3. Phân hệ Khách hàng (`CustomersController` — `[Authorize(Roles = "Admin,Cashier")]`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/customers` | `Admin`, `Cashier` | Lấy toàn bộ danh sách khách hàng (5 bản ghi mẫu In-Memory) |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Lấy chi tiết khách hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm theo tên hoặc số điện thoại (`400` nếu từ khóa rỗng) |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Thêm khách hàng mới (`400` nếu vi phạm Data Annotations, `409 Conflict` nếu trùng SĐT, `201 Created`) |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Cập nhật 5 trường thông tin khách hàng (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Xóa khách hàng theo ID (`403 Forbidden` nếu là `Cashier`, `204 NoContent` nếu là `Admin`) |

### Ràng buộc Data Annotations trên `Customer`
- `CustomerName`: `[Required]`, `[StringLength(100, MinimumLength = 2)]`
- `PhoneNumber`: `[Required]`, `[RegularExpression(@"^0\d{9}$")]` (gồm 10 chữ số, bắt đầu bằng `0`)
- `Address`: `[StringLength(250)]`
- `RewardPoints`: `[Range(0, 1000000)]`

## WinForms Client (`SessionManager`, `FormLogin` & Phân quyền Giao diện)

- **`SessionManager` & `ApiClientService`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung giữa các Form, tự động gắn header `Authorization: Bearer <token>` cho mọi yêu cầu HTTP.
- **`FormLogin`:** Màn hình khởi chạy mặc định (`Program.cs`), xác thực qua `POST /api/auth/login` trước khi mở `FormMain` (hỗ trợ nút **Đăng xuất** để chuyển đổi tài khoản `admin` / `cashier`).
- **`FormCategoryManagement` & `FormCustomerManagement`:** Dùng `GetAuthenticatedClient()` gắn Bearer Token cho toàn bộ thao tác CRUD/Tìm kiếm; riêng `FormCustomerManagement` tự động khóa nút **Xóa** (`Xóa (Chỉ Admin)`) khi đăng nhập bằng quyền `Cashier`.

## Hướng dẫn chạy song song Backend API & WinForms Client

### Cách 1: Dùng `dotnet` CLI (Windows PowerShell)
Mở **Terminal 1** để chạy Backend Web API (`https://localhost:7123`):
```powershell
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https
```

Mở **Terminal 2** để chạy ứng dụng WinForms Client (`FormLogin`):
```powershell
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Cách 2: Dùng Visual Studio 2022
1. Mở file `Mini-SuperMarket-DoGiaBao.sln` bằng **Visual Studio 2022**.
2. Nếu là lần đầu chạy HTTPS cục bộ, chạy lệnh `dotnet dev-certs https --trust` và chọn **Yes** để tin cậy chứng chỉ phát triển.
3. Chuột phải vào Solution trong **Solution Explorer** -> **Configure Startup Projects...** -> chọn **Multiple startup projects**.
4. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, sau đó nhấn **F5**.
