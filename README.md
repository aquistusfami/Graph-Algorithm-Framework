# Graph Algorithm Framework · v1.3

Vẽ đồ thị và chạy **BFS, DFS, Dijkstra, A-star, Edmonds-Karp (Ford-Fulkerson dùng BFS)** từng bước hoặc tự động. Theo dõi màu đỉnh, dòng mã giả và lời giải thích ở mỗi bước.

![Dijkstra ở bước 34/34 với các đỉnh A, B, D, F, G được tô tím trên đường đi ngắn nhất](docs/dijkstra.png)

**A → B → D → F → G** là đường đi ngắn nhất trong ví dụ, với tổng trọng số **8**.

## Downloads

Chọn gói phù hợp, giải nén rồi mở tệp bên dưới. Các gói đã kèm .NET 10.

| Tải trực tiếp | Tệp cần mở |
| --- | --- |
| [![Tải Windows x64](https://img.shields.io/badge/Windows%20x64-0078D4?style=for-the-badge)](https://github.com/aquistusfami/Graph-Algorithm-Framework/releases/download/v1.1.1/GraphAlgorithmFramework-1.1.1-win-x64.zip) | `GraphAlgorithmFramework.UI.exe` |
| [![Tải Linux x64](https://img.shields.io/badge/Linux%20x64-176B50?style=for-the-badge)](https://github.com/aquistusfami/Graph-Algorithm-Framework/releases/download/v1.1.1/GraphAlgorithmFramework-1.1.1-linux-x64.tar.gz) | `./GraphAlgorithmFramework.UI` |
| [![Tải macOS Apple Silicon](https://img.shields.io/badge/macOS%20Apple%20Silicon-333333?style=for-the-badge)](https://github.com/aquistusfami/Graph-Algorithm-Framework/releases/download/v1.1.1/GraphAlgorithmFramework-1.1.1-osx-arm64.zip) | `GraphAlgorithmFramework.app` |
| [![Tải macOS Intel](https://img.shields.io/badge/macOS%20Intel-333333?style=for-the-badge)](https://github.com/aquistusfami/Graph-Algorithm-Framework/releases/download/v1.1.1/GraphAlgorithmFramework-1.1.1-osx-x64.zip) | `GraphAlgorithmFramework.app` |

[Mã kiểm tra SHA-256](https://github.com/aquistusfami/Graph-Algorithm-Framework/releases/download/v1.1.1/SHA256SUMS)

Trên Linux, nếu gặp `Permission denied`, chạy `chmod +x GraphAlgorithmFramework.UI`. Các gói chưa ký số. Nếu hệ điều hành chặn ứng dụng, hãy kiểm tra nguồn tải hoặc chạy từ mã nguồn.

## Chạy thử

1. Chép các tệp trong thư mục [samples](samples) vào **Thư mục dữ liệu** ghi trong tab **Lưu / mở**. Bấm **Làm mới**, chọn tệp rồi bấm **Mở tệp**.
2. Trong tab **Chạy**, chọn thuật toán, nguồn và đích theo bảng dưới. Bấm **Bắt đầu phiên chạy** rồi **Tự chạy** hoặc **Tiến**.
3. Dùng **Lùi** để xem lại từng bước. Bấm **Dừng phiên** để sửa đồ thị hoặc thử thuật toán khác.

| Tệp | Thuật toán | Nguồn → đích | Điều nên quan sát |
| --- | --- | --- | --- |
| `bfs-dfs.json` | BFS, rồi DFS | A | BFS duyệt theo tầng, DFS đi sâu theo nhánh B → D → E trước |
| `dfs-co-huong.json` | DFS | A | Chu trình C → B → D → E → C; G không tới được nên giữ màu chưa xét |
| `dijkstra.json` | Dijkstra | A → G | Đường A → B → D → F → G, tổng trọng số 8 |
| `astar-luoi.json` | A*, rồi Dijkstra | B1 → B6 | A* đi gần như thẳng tới đích, Dijkstra loang ra cả lưới |
| `astar-heuristic.json` | A* | S → G | Cạnh B–G rẻ mà dài kéo hệ số k xuống thấp; A* vẫn tìm đúng S → B → G, chi phí 3 |
| `edmonds-karp.json` | Edmonds–Karp | s → t | Luồng cực đại 23, có cặp cung ngược chiều v1 ⇄ v2; tổng lát cắt cũng bằng 23 |
| `edmonds-karp-rut-luong.json` | Edmonds–Karp | S → T | Lần tăng thứ hai đi ngược A → B để rút luồng; luồng cực đại 2 |

Bạn cũng có thể tạo đồ thị trong tab **Soạn** và lưu thành tệp JSON ở tab **Lưu / mở**.

## Từ mã nguồn

Cài .NET SDK 10 và chạy từ thư mục gốc của repo.

```sh
dotnet run --project src/UI -c Release
```

Để tạo bốn gói trong `dist/`, chạy `bash scripts/package.sh` trên Linux có `bsdtar`, `tar`, `gzip` và `sha256sum`.
