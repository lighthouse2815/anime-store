# Hướng dẫn cho Agent — anime-store

## Ngôn ngữ

- Luôn trao đổi với người dùng bằng **tiếng Việt có dấu**.
- Viết commit message bằng **tiếng Việt có dấu**, rõ ràng và dễ hiểu.

## Quy tắc commit

- **Sau khi hoàn thành mỗi phần việc nhỏ** (một tính năng, một sửa lỗi, một màn hình,
  một refactor...), phải commit ngay lên Git, không gộp nhiều phần việc vào một commit.
- Mỗi commit chỉ nên chứa một thay đổi logic duy nhất, dễ đọc và dễ revert.
- Chạy kiểm tra (build/lint/test nếu có) trước khi commit.

### Định dạng commit message

```
<loại>: <mô tả ngắn gọn bằng tiếng Việt có dấu>

<nội dung chi tiết nếu cần>
```

Các loại thường dùng:

| Loại       | Dùng khi                                    |
| ---------- | ------------------------------------------- |
| `feat`     | Thêm tính năng mới                          |
| `fix`      | Sửa lỗi                                     |
| `refactor` | Tái cấu trúc code, không đổi hành vi        |
| `style`    | Định dạng, giao diện, không đổi logic       |
| `docs`     | Cập nhật tài liệu                           |
| `test`     | Thêm hoặc sửa test                          |
| `chore`    | Cấu hình, dependency, việc lặt vặt          |

Ví dụ:

- `feat: thêm trang danh sách sản phẩm anime`
- `fix: sửa lỗi giỏ hàng không cập nhật số lượng`
- `style: chỉnh bố cục trang chủ trên mobile`
- `chore: cấu hình ESLint và Prettier`

## Git remote

- Remote chính: `https://github.com/lighthouse2815/anime-store.git`
- Nhánh chính: `main`
- Sau mỗi commit, push lên `origin main` để đồng bộ.

## Lưu ý chung

- Không commit file bí mật (`.env`, khóa API, thông tin đăng nhập).
- Không commit `node_modules`, thư mục build, file tạm.
- Giữ code sạch, nhất quán với cấu trúc và phong cách hiện có của dự án.
