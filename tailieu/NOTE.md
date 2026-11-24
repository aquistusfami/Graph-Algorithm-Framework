# NOTE

- Trực quan hóa tìm đường và luồng đồ thị.
- Need a overview of ts. decide which graph algorithms should i do a visualization. maybe dijkstra, ford-bellman, A*, DFS, BFS, ford-fulkerson.
- gõ bằng [Scratch](https://github.com/erictli/scratch): open-source markdown note.
- xây dựng project theo lặp tăng trưởng nên trong giai đoạn đầu này chỉ xuất phát với 3 thuật toán chính là DFS, BFS, dijkstra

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


- 24/11/2026: tách trách nhiệm: lớp biên, lớp điều khiển, lớp thực thể


| stt | nhóm    | lớp                        | trách nhiệm                                                                                                                                            | use case |
| --- | ------- | -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ | -------- |
| 1   | biên    | soạn đồ thị                | nhận thao tác soạn, hiển thị đồ thị đang soạn                                                                                                          | 1        |
| 2   | biên    | lưu đồ thị                 | nhận tên tệp, xác nhận ghi đè, báo kết quả lưu                                                                                                         | 2        |
| 3   | biên    | mở đồ thị                  | nhận tệp được chọn, xác nhận thay đồ thị, báo lỗi tệp                                                                                                  | 3        |
| 4   | biên    | chọn thuật toán            | hiển thị danh sách thuật toán và tham số cần nhập, nhận thuật toán, đỉnh nguồn, đỉnh đích, báo lỗi đầu vào                                             | 4        |
| 5   | biên    | chạy thuật toán            | hiển thị đồ thị khi chạy và kết quả cuối                                                                                                               | 5        |
| 6   | biên    | điều khiển phiên chạy      | nhận lệnh tới, lùi, tự chạy, tạm dừng, dừng, tốc độ                                                                                                    | 6        |
| 7   | biên    | xem trạng thái             | hiển thị bảng trạng thái, mã giả, câu giải thích                                                                                                       | 7        |
| 8   | control | Điều khiển soạn đồ thị     | tạo đồ thị mới, thêm đỉnh, thêm cạnh, di chuyển đỉnh, xóa đỉnh, xóa cạnh, đặt trọng số, kiểm tra có phiên đang chạy, theo dõi đã sửa chưa lưu          | 1        |
| 9   | control | Điều khiển lưu đồ thị      | đồ thị có rỗng?, kiểm tra đồ thị có thể lưu, ghi đồ thị ra tệp                                                                                         | 2        |
| 10  | control | Điều khiển mở đồ thị       | đọc tệp,kiểm tra tệp hợp lệ?, thay đồ thị hiện tại                                                                                                     | 3        |
| 11  | control | Điều khiển chọn thuật toán | lấy danh sách thuật toán, dựng tham số chạy, thuật toán kiểm tra đầu vào?                                                                              | 4        |
| 12  | control | Điều khiển chạy thuật toán | tạo phiên chạy, lấy kết quả                                                                                                                            | 5        |
| 13  | control | Điều khiển phiên chạy      | tới, lùi, tự chạy, tạm dừng, dừng, đổi tốc độ                                                                                                          | 6        |
| 14  | control | Điều khiển xem trạng thái  | lấy bước hiện tại, lấy mã giả                                                                                                                          | 7        |
| 15  | entity  | đồ thị                     | thêm, xóa đỉnh, thêm, xóa cạnh, tạo nhãn mới, kiểm tra các quy tắc nv về đồ thị, cho biết đồ thị rỗng                                                  | 1,2,3    |
| 16  | entity  | đỉnh                       | cho biết nhãn, vị trí                                                                                                                                  | 1        |
| 17  | entity  | cạnh                       | cho biết 2 đỉnh, trọng số, kiểm tra trọng số hữu hạn                                                                                                   | 1        |
| 18  | entity  | thuật toán                 | kiểm tra đầu vào, sinh các bước, tạo kết quả, cung cấp mã giả, cho biết có cần đỉnh đích                                                               | 4,5      |
| 19  | entity  | mã giả                     | cho biết dòng theo chỉ số , kiểm tra chỉ số hợp lệ                                                                                                     | 7        |
| 20  | entity  | bước                       | cho biết trạng thái đỉnh, cạnh nổi bật, cấu trúc đang dùng, dòng mã giả, câu giải thích                                                                | 5,7      |
| 21  | entity  | phiên chạy                 | tạo từ thuật toán, tới, lùi , cho biết bước hiện tại, kiểm tra giới hạn tới lùi, cho biết đang chạy, đổi trạng thái (chạy, tạm dừng, dừng), đặt tốc độ | 5,6      |
| 22  | entity  | kết quả chạy               | cho biết kết quả, tóm tắt                                                                                                                              | 5        |
| 23  | entity  | tham số chạy               | cho biết đỉnh nguồn, đích                                                                                                                              | 4        |


build theo phân tầng: Application, Core,Infrastructure, UI, Tests.