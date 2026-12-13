# Graph Algorithm Framework · v1.1

Vẽ đồ thị và chạy **BFS, DFS, Dijkstra** từng bước hoặc tự động. Theo dõi màu đỉnh, dòng mã giả và lời giải thích ở mỗi bước.

![Dijkstra ở bước 34/34 với các đỉnh A, B, D, F, G được tô tím trên đường đi ngắn nhất](docs/dijkstra.png)

**A → B → D → F → G** là đường đi ngắn nhất trong ví dụ, với tổng trọng số **8**.

## Mở ứng dụng

Giải nén gói phù hợp với máy. Các gói đã kèm .NET 10.

| Hệ điều hành | Gói | Tệp cần mở |
| --- | --- | --- |
| Windows x64 | `win-x64.zip` | `GraphAlgorithmFramework.UI.exe` |
| Linux x64 | `linux-x64.tar.gz` | `./GraphAlgorithmFramework.UI` |
| macOS Apple Silicon / Intel | `osx-arm64.zip` / `osx-x64.zip` | `GraphAlgorithmFramework.app` |

Trên Linux, nếu gặp `Permission denied`, chạy `chmod +x GraphAlgorithmFramework.UI`. Các gói chưa ký số. Nếu hệ điều hành chặn ứng dụng, hãy kiểm tra nguồn tải hoặc chạy từ mã nguồn.

## Chạy thử

1. Chép [dijkstra.json](docs/dijkstra.json) vào **Thư mục dữ liệu** ghi trong tab **Lưu / mở**. Bấm **Làm mới**, chọn tệp rồi bấm **Mở tệp**.
2. Trong tab **Chạy**, chọn **Dijkstra**, nguồn **A**, đích **G**. Bấm **Bắt đầu phiên chạy** rồi **Tự chạy** hoặc **Tiến**.
3. Dùng **Lùi** để xem lại từng bước. Bấm **Dừng phiên** để sửa đồ thị hoặc thử BFS và DFS với một đỉnh nguồn.

Bạn cũng có thể tạo đồ thị trong tab **Soạn** và lưu thành tệp JSON ở tab **Lưu / mở**.

## Từ mã nguồn

Cài .NET SDK 10 và chạy từ thư mục gốc của repo.

```sh
dotnet run --project src/UI -c Release
```

Để tạo bốn gói trong `dist/`, chạy `bash scripts/package.sh` trên Linux có `bsdtar`, `tar`, `gzip` và `sha256sum`.
