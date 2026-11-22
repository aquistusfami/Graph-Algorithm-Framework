# NOTE

- Trực quan hóa tìm đường và luồng đồ thị.
- Need a overview of ts. decide which graph algorithms should i do a visualization. maybe dijkstra, ford-bellman, A*, DFS, BFS, ford-fulkerson.
- gõ bằng [Scratch](https://github.com/erictli/scratch): open-source markdown note.

## To-do

- [x] research selected algorithms, consider changing if it's not suitable or difficult to implement.
- [x] use cases (min 5 use cases), analyse the whole picture of this project, what to do, how to do, microservice. business process. (min 8 classes) class's attributes... (min 5 business rules) methods can cai dat tuong ung class. seperate the responsibility of each class (like in-output interface vs business processing class) comply with the system barrier.
- [ ] uml(min 10 classes) sync with the codebase. design and setup right (inherit, implement, aggregation, composition, depend).
- [ ] draw sequence diagram? activity diagram (min 2 diagrams) **khop voi thu tu goi ham thuc te** khi execute.
- [ ] design kiến trúc phân tầng kiểu tách bạch trách nhiệm của từng khối maybe UI - nghiệp vụ - kho dữ liệu.... (min 3 tầng) khớp với code.
- [ ] tìm hiểu về design pattern (min 2 design pattern). xác định rõ vai trò của từng class trong DP khớp code. cơ chế phối hợp giữa các class trong DP - đa hình, ủy quyền, khởi tạo... khi chương trình chạy. rating độ hiệu quả của DP test xem khả năng mở rộng cnang/class ngay trên code.
- [ ] áp dụng tính đóng gói (các thuộc tính private...) kiểm tra dữ liệu hợp lệ các pthuc
- [ ] kế thừa, đa hình: xây dựng cây kế thừa, ghi đè pthuc lớp con thay đc lớp cha.
- [ ] tách bạch trách nhiệm các lớp, các interface tách nhỏ gọn và **CODING CONVENTION.**
- [ ] **các lớp** phụ thuộc qua interface dễ dàng mở rộng hoặc đổi chỗ lưu trữ mà hạn chế sửa code cũ
- [ ] Đóng gói - chạy được trên nhiều hệ điều hành, dễ dàng cài đặt cho user cuối.
- [ ] tạo bộ dữ liệu mẫu, viết test case (min 10 test cases) cho method chính.
- [ ] try-catch xử lý ngoại lệ, setup file riêng cấu hình config (tránh tính trạng đường dẫn ở máy mình gây ra tình trạng code không chạy được ở máy khác).
- [ ] viết báo cáo (tex ----), README (chủ yếu hướng dẫn cài đặt, sử dụng, các lỗi thường gặp khi cài đặt và giải pháp), kịch bản demo (kiểu show ra project), quản lý mã nguồn (min 10 commits)
- [ ] **FINAL: PRESENTATION (week 16)**
- [ ] that's it. (update to-do-list này nếu khi làm co gì thay đổi so với kế hoạch ban đầu

## change-log

- 9/11/2026: đọc yêu cầu, tạo ra to-do list cần phải làm. maybe trong tuần sẽ tìm hiểu về các graph-algorithm và tiến hành code thử các thuật toán trước.
- 15/11/2026: chọn dfs, bfs, dijkstra, A*, ford-fulkerson, welsh-powell.
- 22/11/2026: xây dựng các chức năng sơ bộ, maybe ta sẽ có các use case chính kiểu:
  1. soạn đồ thị
  2. lưu đồ thị
  3. mở đồ thị
  4. chọn thuật toán và các tham số nếu có
  5. chạy thuật toán từng bước
  6. điều khiển phiên chạy, kiểu tiến lùi dừng,...
  7. xem trạng thái, giải thích: cho phép hiển thị thông tin theo đúng thuật toán ở các bước, nói rõ các bước theo thuật toán kiểu show ra mã giả của thuật toán từng bước chạy sẽ in đậm thuật toán theo các bước.

quy tắc nghiệp vụ:

- Với đồ thị:
  1. Nhãn của đỉnh là duy nhất trong 1 đồ thị
  2. không có 2 cạnh/cung trùng nhau, cùng cặp đỉnh, đồ thị có hướng thì xét thêm hướng, vô hướng thì (a,b), (b,a) là 1
  3. không có khuyên (cạnh (a,a))
  4. xóa đỉnh thì xóa các cạnh liên quan đến nó
  5. cờ có hướng và cờ có trọng số do đồ thị quyết định lúc tạo và không đổi
  6. mọi cạnh trỏ tới đỉnh có thật
- Cạnh:
  1. trọng số cạnh là hữu hạn, đồ thị không trọng số thì cạnh bằng 1
- phiên chạy, thuật toán, lưu trữ:
  1. chỉ lưu khi có ít nhất 1 đỉnh
  2. đỉnh nguồn và đích phải thuộc đồ thị (đích nếu thuật toán cần)
  3. đang có phiên chạy thì không được soạn đồ thị 
  4. tiến lùi không được vượt quá bước đầu, cuối
  5. mỗi bước chạy có chỉ số dòng hợp lệ trong mã giả của thuật toán.
  6. tệp đọc được và có đủ trường dữ liệu cần thiết
  7. Dijkstra không chạy khi đồ thị có cạnh trọng số âm


| stt | lớp                     | thuộc tính chính                                                                                                                                                                      |
| --- | ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Đồ thị                  | tên, có hướng, có trọng số (cả hai cố định lúc tạo), danh sách đỉnh, danh sách cạnh                                                                                                   |
| 2   | Đỉnh                    | nhãn, vị trí X,Y                                                                                                                                                                      |
| 3   | Cạnh                    | đỉnh đầu, đỉnh cuối, trọng số                                                                                                                                                         |
| 4   | Thuật toán              | tên, mã giả, cần đỉnh đích                                                                                                                                                            |
| 5   | Mã giả                  | danh sách dòng                                                                                                                                                                        |
| 6   | trạng thái đỉnh         | chưa xét, đang chờ, đang xét, đã xong, thuộc đường đi                                                                                                                                 |
| 7   | bước                    | số thứ tự, trạng thái từng đỉnh (theo nhãn), ghi chú đỉnh (theo nhãn), cạnh nổi bật (cặp nhãn), tên cấu trúc, nội dung cấu trúc (danh sách chuỗi), chỉ số dòng mã giả, câu giải thích |
| 8   | phiên chạy              | đồ thị, thuật toán, tham số chạy, danh sách bước, bước hiện tại, trạng thái phiên (enum), tốc độ, kết quả                                                                             |
| 9   | Kết quả chạy (abstract) | none                                                                                                                                                                                  |
| 9a  | Kết quả duyệt           | thứ tự duyệt                                                                                                                                                                          |
| 9b  | Kết quả đường đi        | đường đi, tổng trọng số, tìm thấy hay không                                                                                                                                           |
| 10  | Tham số chạy            | đỉnh nguồn, đỉnh đích (có thể rỗng)                                                                                                                                                   |
| 11  | Cấu hình                | thư mục dữ liệu, tốc độ mặc định                                                                                                                                                      |


 