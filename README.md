# AnimeStore

Cửa hàng bán figure, manga, light novel và phụ kiện anime, xây dựng bằng Blazor + ASP.NET Core + EF Core + PostgreSQL.

## Công nghệ

| Thành phần | Công nghệ |
| --- | --- |
| Frontend | Blazor Web App (.NET 10, Interactive Server) |
| Backend | ASP.NET Core Minimal API |
| ORM | Entity Framework Core 10 |
| Database | PostgreSQL 17 (Npgsql) |

## Cấu trúc solution

```
src/
├── AnimeStore.Domain/          # Entity: Product, Category, Order, OrderItem
├── AnimeStore.Infrastructure/  # DbContext, cấu hình EF Core, migration
├── AnimeStore.Api/             # REST API (sản phẩm, danh mục, đơn hàng)
└── AnimeStore.Web/             # Giao diện Blazor (trang chủ, sản phẩm, giỏ hàng, thanh toán)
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

### 2. Chạy API

```bash
dotnet run --project src/AnimeStore.Api
```

- API: <http://localhost:5092>
- OpenAPI: <http://localhost:5092/openapi/v1.json>

Khi chạy ở môi trường `Development`, API tự động áp dụng migration còn thiếu vào database.

Nếu muốn chạy migration thủ công:

```bash
dotnet ef database update --project src/AnimeStore.Infrastructure --startup-project src/AnimeStore.Api
```

### 3. Chạy giao diện Blazor

```bash
dotnet run --project src/AnimeStore.Web
```

- Web: <http://localhost:5193>

Địa chỉ API được cấu hình trong `src/AnimeStore.Web/appsettings.json` (mục `ApiBaseUrl`).

## API chính

| Method | Endpoint | Mô tả |
| --- | --- | --- |
| `GET` | `/api/categories` | Danh sách danh mục kèm số lượng sản phẩm |
| `GET` | `/api/products` | Danh sách sản phẩm (tìm kiếm, lọc, phân trang) |
| `GET` | `/api/products/{slug}` | Chi tiết sản phẩm |
| `POST` | `/api/orders` | Tạo đơn hàng mới |
| `GET` | `/api/orders/{code}` | Tra cứu đơn hàng theo mã |

Tham số của `/api/products`:

- `search`: tìm theo tên sản phẩm hoặc bộ anime
- `category`: slug danh mục
- `featured`: `true` để chỉ lấy sản phẩm nổi bật
- `page`, `pageSize`: phân trang (mặc định `1`, `12`)

## Dữ liệu mẫu

Migration đầu tiên đã seed sẵn 4 danh mục và 10 sản phẩm anime. Ảnh minh hoạ là các file SVG trong `src/AnimeStore.Web/wwwroot/images/products/`.

## Ghi chú

- Giỏ hàng được lưu trong `sessionStorage` của trình duyệt, tồn tại khi tải lại trang nhưng mất khi đóng tab.
- Thanh toán hiện hỗ trợ hình thức COD (thanh toán khi nhận hàng); chưa tích hợp cổng thanh toán.
- Khi đặt hàng, API kiểm tra tồn kho và trừ số lượng sản phẩm trong cùng một transaction.
- Quy tắc làm việc và commit được mô tả trong [AGENTS.md](AGENTS.md).
