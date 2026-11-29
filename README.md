# AnimeStore

## Giao diện Blazor trong `code/`

Trang `/` và `/do-uong` hiển thị thực đơn từ PostgreSQL, hỗ trợ tìm theo tên, lọc danh mục và phân trang. Khách có thể thêm món vào giỏ, đặt nhận tại quầy hoặc giao tận nơi và xem mã đơn sau khi gửi.

```bash
docker compose up -d
docker compose exec -T postgres createdb -U postgres koi_web_v2
```

Tạo tệp cục bộ `code/appsettings.Development.json` và điền mật khẩu PostgreSQL đang dùng.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=koi_web_v2;Username=postgres;Password=<mật khẩu PostgreSQL>"
  }
}
```

Nếu đã lưu chuỗi kết nối trong User Secrets, chạy `dotnet user-secrets remove --project code 'ConnectionStrings:DefaultConnection'` để ứng dụng đọc giá trị từ tệp trên. Chạy `dotnet run --project code` để áp dụng migration trong môi trường Development, rồi mở <http://localhost:5093>.

Migration hiện tại khởi tạo cơ sở dữ liệu trống. Nếu đã dùng chuỗi migration cũ, hãy trỏ chuỗi kết nối sang một cơ sở dữ liệu mới để giữ dữ liệu cũ trong cơ sở dữ liệu hiện có.

### Quản trị cửa hàng

Ở chế độ `Development`, ứng dụng tạo tài khoản mặc định `admin@gmail.com` với mật khẩu `KoiAdmin123!` nếu chưa cấu hình đủ `Admin__Email` và `Admin__Password`. Đăng nhập tại <http://localhost:5093/admin/dang-nhap>. Cấu hình chỉ đặt mật khẩu khi tạo tài khoản lần đầu.

Trang **Đơn hàng** cho phép lọc theo trạng thái, xem món và thông tin nhận hàng, rồi cập nhật đơn sang đang chuẩn bị, hoàn tất hoặc đã hủy.

Trang **Thực đơn** cho phép tìm, thêm và sửa đồ uống. Để trống giá hoặc đặt giá bằng 0 khi muốn ngừng nhận đặt một món.

## Phiên bản AnimeStore trước đây

Drink Store dùng Razor và luồng đặt đồ uống từ dự án Koi, chạy trên ASP.NET Core, EF Core và PostgreSQL. Ứng dụng giữ API và lịch sử đơn anime trước đây.

## Công nghệ

| Thành phần | Công nghệ |
| --- | --- |
| Frontend | Blazor Web App (.NET 10, Interactive Server) |
| Backend | ASP.NET Core API Controllers |
| Xác thực | ASP.NET Core Identity + JWT Bearer |
| ORM | Entity Framework Core 10 |
| Database | PostgreSQL 17 (Npgsql) |
| Kiểm thử | xUnit + `WebApplicationFactory` (SQLite in-memory) |

## Cấu trúc solution

```
src/
└── AnimeStore.Api/             # Blazor, API, entity, Identity, DbContext và migration
    ├── Components/             # Trang và thành phần giao diện Blazor
    ├── Controllers/            # Các API controller
    ├── Data/                   # DbContext và migration
    ├── Entities/               # Entity sản phẩm, danh mục và đơn hàng
    ├── Services/               # Các dịch vụ giao diện và API
    └── wwwroot/                # CSS, hình ảnh và ảnh tải lên
tests/
└── AnimeStore.Api.Tests/       # Kiểm thử API: xác thực, phân quyền, CRUD, đơn hàng
```

## Yêu cầu

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Docker](https://docs.docker.com/get-docker/) (để chạy PostgreSQL)
- `dotnet-ef` (chỉ cần khi tạo/chạy migration thủ công):

```bash
dotnet tool install --global dotnet-ef
```

## Chạy dự án

### 1. Khởi động PostgreSQL

```bash
docker compose up -d
```

Database mặc định:

- Host: `localhost:5432`
- Database: `anime_store`
- User / mật khẩu: `postgres` / `postgres`

Chuỗi kết nối nằm trong `src/AnimeStore.Api/appsettings.json` (mục `ConnectionStrings:DefaultConnection`).

### 2. Chạy ứng dụng

```bash
dotnet run --project src/AnimeStore.Api
```

- Giao diện: <http://localhost:5092>
- Thực đơn và giỏ hàng: <http://localhost:5092/do-uong>
- Lịch sử đơn đồ uống trên trình duyệt hiện tại: <http://localhost:5092/do-uong/lich-su>
- Quản trị đồ uống: <http://localhost:5092/admin>
- API: <http://localhost:5092/api>
- OpenAPI: <http://localhost:5092/openapi/v1.json>

Khi chạy ở môi trường `Development`, API tự động áp dụng migration còn thiếu vào database và tạo sẵn tài khoản mẫu.

Nếu muốn chạy migration thủ công:

```bash
dotnet ef database update --project src/AnimeStore.Api --context AnimeStoreDbContext
dotnet ef database update --project src/AnimeStore.Api --context Koi.Web.Data.ApplicationDbContext
```

## Tài khoản mẫu

API tự tạo hai tài khoản khi khởi động (cấu hình trong mục `Seed` của `appsettings.json`):

| Vai trò | Email | Mật khẩu |
| --- | --- | --- |
| Admin | `admin@animestore.vn` | `Admin@123` |
| Customer | `customer@animestore.vn` | `Customer@123` |

Khách hàng mới có thể tự đăng ký tại `/dang-ky` và luôn nhận vai trò `Customer`.

## Chức năng giao diện

### Cửa hàng

- Trang chủ, danh sách sản phẩm (tìm kiếm, lọc, phân trang), chi tiết sản phẩm.
- Giỏ hàng lưu trong `sessionStorage`, thanh toán COD và xác nhận đơn hàng.
- Đăng nhập, đăng ký, đăng xuất; menu tài khoản hiển thị trên header.

### Đơn hàng của tôi

- `/don-hang-cua-toi`: lịch sử đơn hàng của tài khoản đang đăng nhập.
- `/don-hang-cua-toi/{code}`: chi tiết đơn, trạng thái và thông tin giao hàng.

### Khu quản trị (chỉ vai trò Admin)

- `/admin`: tổng quan số liệu và đơn hàng mới nhất.
- `/admin/san-pham`: danh sách, tìm kiếm, lọc, cập nhật nhanh tồn kho, ngừng bán (xoá mềm).
- `/admin/san-pham/tao-moi` và `/admin/san-pham/{id}`: thêm/sửa sản phẩm, tải ảnh lên.
- `/admin/danh-muc`: thêm, sửa, xoá danh mục (chặn xoá khi còn sản phẩm).
- `/admin/don-hang`: danh sách đơn hàng, lọc theo trạng thái và tìm kiếm.
- `/admin/don-hang/{id}`: chi tiết đơn và cập nhật trạng thái.

Khi huỷ đơn, API hoàn lại tồn kho; mở lại đơn đã huỷ sẽ trừ kho nếu còn đủ hàng.

## API chính

| Method | Endpoint | Mô tả |
| --- | --- | --- |
| `GET` | `/api/categories` | Danh sách danh mục kèm số lượng sản phẩm |
| `GET` | `/api/products` | Danh sách sản phẩm (tìm kiếm, lọc, phân trang) |
| `GET` | `/api/products/{slug}` | Chi tiết sản phẩm |
| `POST` | `/api/orders` | Tạo đơn hàng mới (gắn với tài khoản nếu đã đăng nhập) |
| `GET` | `/api/orders/{code}` | Tra cứu đơn hàng theo mã |
| `GET` | `/api/orders/mine` | Lịch sử đơn hàng của tài khoản đang đăng nhập |
| `POST` | `/api/auth/register` | Đăng ký tài khoản khách hàng |
| `POST` | `/api/auth/login` | Đăng nhập, nhận JWT |
| `GET` | `/api/auth/me` | Thông tin tài khoản đang đăng nhập |

Tham số của `/api/products`:

- `search`: tìm theo tên sản phẩm hoặc bộ anime
- `category`: slug danh mục
- `featured`: `true` để chỉ lấy sản phẩm nổi bật
- `page`, `pageSize`: phân trang (mặc định `1`, `12`)

### API quản trị

Nhóm `/api/admin` yêu cầu JWT có vai trò `Admin`.

| Method | Endpoint | Mô tả |
| --- | --- | --- |
| `GET` | `/api/admin/products` | Danh sách sản phẩm (gồm cả ngừng bán) |
| `GET` | `/api/admin/products/{id}` | Chi tiết sản phẩm |
| `POST` | `/api/admin/products` | Thêm sản phẩm |
| `PUT` | `/api/admin/products/{id}` | Cập nhật sản phẩm |
| `PATCH` | `/api/admin/products/{id}/stock` | Cập nhật nhanh tồn kho |
| `DELETE` | `/api/admin/products/{id}` | Ngừng bán sản phẩm (xoá mềm) |
| `POST` | `/api/admin/products/image` | Tải ảnh sản phẩm lên |
| `GET` | `/api/admin/categories` | Danh sách danh mục |
| `POST` | `/api/admin/categories` | Thêm danh mục |
| `PUT` | `/api/admin/categories/{id}` | Cập nhật danh mục |
| `DELETE` | `/api/admin/categories/{id}` | Xoá danh mục khi chưa có sản phẩm |
| `GET` | `/api/admin/orders` | Danh sách đơn hàng (lọc, tìm kiếm, phân trang) |
| `GET` | `/api/admin/orders/{id}` | Chi tiết đơn hàng |
| `PATCH` | `/api/admin/orders/{id}/status` | Cập nhật trạng thái đơn |

## Upload ảnh sản phẩm

- Ảnh được lưu tại `src/AnimeStore.Api/wwwroot/uploads/` và phục vụ tĩnh qua `/uploads/...`.
- Hỗ trợ `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif`, `.svg`, tối đa 5 MB.
- Thư mục uploads được gitignore, chỉ giữ file `.gitkeep`.

## Kiểm thử

```bash
dotnet test tests/AnimeStore.Api.Tests
```

Bộ test dùng `WebApplicationFactory` và SQLite in-memory nên không cần Docker/PostgreSQL. Các nhóm kiểm thử hiện có:

- Đăng ký, đăng nhập, lấy thông tin tài khoản.
- Chặn khách thường và người chưa đăng nhập khỏi API quản trị.
- CRUD sản phẩm/danh mục, cập nhật tồn kho, xoá mềm, slug trùng.
- Upload ảnh và truy cập file đã tải lên.
- Đặt hàng, `My Orders`, cập nhật trạng thái và hoàn kho khi huỷ đơn.

## Dữ liệu mẫu

Migration đồ uống tạo schema `drink_shop` và nạp 54 đồ uống, 7 danh mục và 67 chi nhánh từ Koi. Dữ liệu anime nằm trong schema cũ.

Luồng đồ uống lưu giỏ hàng và mã khách trong `localStorage`. Khách chọn chi nhánh, nhận tại quầy hoặc giao tận nơi và thanh toán khi nhận. Các đơn đồ uống được quản trị ở `/admin/don-do-uong`.

## Ghi chú

- Giỏ hàng được lưu trong `sessionStorage` của trình duyệt, tồn tại khi tải lại trang nhưng mất khi đóng tab.
- JWT và hồ sơ người dùng được lưu trong `localStorage`; Blazor dựng lại `ClaimsPrincipal` từ dữ liệu này để phân quyền giao diện.
- Thanh toán hiện hỗ trợ hình thức COD (thanh toán khi nhận hàng); chưa tích hợp cổng thanh toán.
- Khi đặt hàng, API kiểm tra tồn kho và trừ số lượng sản phẩm trong cùng một transaction.
- Quy tắc làm việc và commit được mô tả trong [AGENTS.md](AGENTS.md).
