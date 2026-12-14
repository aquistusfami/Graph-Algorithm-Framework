# NOTE

- Trực quan hóa tìm đường và luồng đồ thị.
- Need a overview of ts. decide which graph algorithms should i do a visualization. maybe dijkstra, ford-bellman, A*, DFS, BFS, ford-fulkerson.
- gõ bằng [Scratch](https://github.com/erictli/scratch): open-source markdown note.
- xây dựng project theo lặp tăng trưởng nên trong giai đoạn đầu này chỉ xuất phát với 3 thuật toán chính là DFS, BFS, dijkstra

## To-do

- [x] research selected algorithms, consider changing if it's not suitable or difficult to implement.
- [x] use cases (min 5 use cases), analyse the whole picture of this project, what to do, how to do, microservice. business process. (min 8 classes) class's attributes... (min 5 business rules) methods can cai dat tuong ung class. seperate the responsibility of each class (like in-output interface vs business processing class) comply with the system barrier.
- [x] uml(min 10 classes) sync with the codebase. design and setup right (inherit, implement, aggregation, composition, depend).
- [x] draw sequence diagram? activity diagram (min 2 diagrams) **khop voi thu tu goi ham thuc te** khi execute.
- [x] design kiến trúc phân tầng kiểu tách bạch trách nhiệm của từng khối maybe UI - nghiệp vụ - kho dữ liệu.... (min 3 tầng) khớp với code.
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
  7. tên đồ thị không được rỗng hoặc chỉ chứa khoảng trắng
  8. khi khởi động đồ thị mặc định có tên "Untitled" vô hướng, không trọng số và rỗng.
- Đỉnh:
  1. nhãn của đỉnh không được rỗng hoặc chỉ chứa khoảng trắng, nhãn được cắt khoảng trắng ở 2 đầu.
  2. tọa độ X, Y của đỉnh phải là số hữu hạn
- Cạnh:
  1. trọng số cạnh là hữu hạn, đồ thị không trọng số thì cạnh bằng 1
  2. không được đổi trọng số cạnh của đồ  thị không trọng số
- phiên chạy, thuật toán, lưu trữ:
  1. chỉ lưu khi có ít nhất 1 đỉnh
  2. đỉnh nguồn và đích phải thuộc đồ thị (đích nếu thuật toán cần)
  3. đang có phiên chạy thì không được soạn đồ thị
  4. vị trí phiên chạy từ mốc 0 đến n: ở 0 không lùi được, ở n không tiến được; tiến từ 0 thực thi bước 1, lùi từ 1 hoàn tác bước 1 về mốc 0
  5. mỗi bước từ 1 đến n có chỉ số dòng hợp lệ trong mã giả của thuật toán; mốc 0 không có dòng mã giả
  6. tệp đọc được và có đủ trường dữ liệu cần thiết
  7. Dijkstra và A* từ chối đồ thị có cạnh trọng số âm.
  8. khi tự chạy, UI vô hiệu hóa tới lùi, controller cũng từ chối 2 lệnh thủ công. timer vẫn được tiến bước
  9. tốc độ chạy phải là hữu hạn và > 0.
  10. Edmonds–Karp từ chối đồ thị vô hướng, đồ thị không trọng số, cung có sức chứa âm hoặc nguồn trùng đích. Trọng số là sức chứa, cho phép 0.
- Cấu hình:
  1. thiếu tệp cấu hình thì dùng giá trị mặc định
  2. tệp sai cú pháp thì dùng giá trị mặc định và thông báo
  3. một giá trị sai thì đặt giá trị đó về mặc định và thông báo kèm tên khóa


| stt | lớp                      | thuộc tính chính                                                                                                                                                                                      |
| --- | ------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Đồ thị                   | tên, có hướng, có trọng số (cả hai cố định lúc tạo), danh sách đỉnh, danh sách cạnh                                                                                                                   |
| 2   | Đỉnh                     | nhãn, vị trí X,Y                                                                                                                                                                                      |
| 3   | Cạnh                     | đỉnh đầu, đỉnh cuối, trọng số                                                                                                                                                                         |
| 4   | Thuật toán               | tên, mã giả, cần đỉnh đích                                                                                                                                                                            |
| 5   | Mã giả                   | danh sách dòng                                                                                                                                                                                        |
| 6   | trạng thái đỉnh          | chưa xét, đang chờ, đang xét, đã xong, thuộc đường đi                                                                                                                                                 |
| 7   | bước                     | số thứ tự, chỉ số dòng mã giả, câu giải thích, danh sách thay đổi (trạng thái đỉnh, ghi chú đỉnh, ghi chú cạnh, cạnh nổi bật: lưu giá trị trước/sau nếu đổi; nội dung cấu trúc: thao tác chèn/xóa, vị trí, phần tử) |
| 8   | phiên chạy               | đồ thị, thuật toán, tham số chạy, danh sách bước, vị trí hiện tại (0..n, với n là số bước), trạng thái chạy, trạng thái phiên (enum), tốc độ, kết quả                                                 |
| 9   | Kết quả chạy (abstract)  | none                                                                                                                                                                                                  |
| 9a  | Kết quả duyệt            | thứ tự duyệt                                                                                                                                                                                          |
| 9b  | Kết quả đường đi         | đường đi, tổng trọng số, tìm thấy hay không                                                                                                                                                           |
| 9c  | Kết quả luồng cực đại    | giá trị luồng cực đại, tập S, các cung cắt và sức chứa từng cung |
| 10  | Tham số chạy             | đỉnh nguồn, đỉnh đích (có thể rỗng)                                                                                                                                                                   |
| 11  | trạng thái chạy          | trạng thái từng đỉnh (theo nhãn), ghi chú đỉnh (theo nhãn), ghi chú cạnh, cạnh nổi bật (cặp nhãn), tên cấu trúc, nội dung cấu trúc (danh sách chuỗi)                                                                |
| 12  | kết quả sinh thuật toán  | danh sách bước, kết quả chạy                                                                                                                                                                          |
| 13  | kết quả đọc cấu hình     | cấu hình, danh sách cảnh báo                                                                                                                                                                          |
| 14  | bản sao trạng thái phiên | vị trí, trạng thái phiên, trạng thái và ghi chú đỉnh, ghi chú cạnh, cạnh nổi bật, cấu trúc, mã giả, dòng tô sáng, lời giải thích                                                                                    |


- 24/11/2026: tách trách nhiệm: lớp biên, lớp điều khiển, lớp thực thể


| stt | nhóm    | lớp                        | trách nhiệm                                                                                                                                                                                                                                                  | use case |
| --- | ------- | -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------- |
| 1   | biên    | soạn đồ thị                | nhận thao tác soạn, hiển thị đồ thị đang soạn                                                                                                                                                                                                                | 1        |
| 2   | biên    | lưu đồ thị                 | nhận tên tệp, xác nhận ghi đè, báo kết quả lưu                                                                                                                                                                                                               | 2        |
| 3   | biên    | mở đồ thị                  | nhận tệp được chọn, xác nhận thay đồ thị, báo lỗi tệp                                                                                                                                                                                                        | 3        |
| 4   | biên    | chọn thuật toán            | hiển thị danh sách thuật toán và tham số cần nhập, nhận thuật toán, đỉnh nguồn, đỉnh đích, báo lỗi đầu vào                                                                                                                                                   | 4        |
| 5   | biên    | chạy thuật toán            | hiển thị đồ thị khi chạy và kết quả cuối                                                                                                                                                                                                                     | 5        |
| 6   | biên    | điều khiển phiên chạy      | nhận lệnh tới, lùi, tự chạy, tạm dừng, dừng, tốc độ                                                                                                                                                                                                          | 6        |
| 7   | biên    | xem trạng thái             | hiển thị bảng trạng thái, mã giả, câu giải thích                                                                                                                                                                                                             | 7        |
| 8   | control | Điều khiển soạn đồ thị     | tạo đồ thị mới, thêm đỉnh, thêm cạnh, di chuyển đỉnh, xóa đỉnh, xóa cạnh, đặt trọng số, kiểm tra có phiên đang chạy, theo dõi đã sửa chưa lưu                                                                                                                | 1        |
| 9   | control | Điều khiển lưu đồ thị      | đồ thị có rỗng?, kiểm tra đồ thị có thể lưu, ghi đồ thị ra tệp                                                                                                                                                                                               | 2        |
| 10  | control | Điều khiển mở đồ thị       | đọc tệp,kiểm tra tệp hợp lệ?, thay đồ thị hiện tại                                                                                                                                                                                                           | 3        |
| 11  | control | Điều khiển chọn thuật toán | lấy danh sách thuật toán, dựng tham số chạy                                                                                                                                                                                                                  | 4        |
| 12  | control | Điều khiển chạy thuật toán | tạo, kết thúc phiên; đồng bộ thao tác tiến/lùi, trạng thái, tốc độ; cung cấp snapshot và kết quả                                                                                                                                                             | 5,6,7    |
| 13  | control | Điều khiển phiên chạy      | nhận lệnh tới/lùi/tự chạy/tạm dừng/dừng, quản lý timer, ủy quyền thao tác phiên và phát thông báo thay đổi                                                                                                                                                   | 6        |
| 14  | control | Điều khiển xem trạng thái  | Đọc snapshot để hiển thị trạng thái, mã giả và giải thích. Ở mốc 0, hiện “Chưa bắt đầu” và chưa tô dòng nào. Ở bước cuối n, lấy thêm kết quả chạy để hiển thị. Khi kết thúc phiên, xóa phần hiển thị phiên.                                                  | 7        |
| 15  | entity  | đồ thị                     | thêm, xóa đỉnh, thêm, xóa cạnh, tạo nhãn mới, kiểm tra các quy tắc nv về đồ thị, cho biết đồ thị rỗng                                                                                                                                                        | 1,2,3    |
| 16  | entity  | đỉnh                       | cho biết nhãn, vị trí                                                                                                                                                                                                                                        | 1        |
| 17  | entity  | cạnh                       | cho biết 2 đỉnh, trọng số, kiểm tra trọng số hữu hạn                                                                                                                                                                                                         | 1        |
| 18  | entity  | thuật toán                 | BFS, DFS và Dijkstra hiện thực `IGraphAlgorithm`. Dự kiến bổ sung `AStarAlgorithm` theo cùng giao diện. Phiên chạy dùng `IGraphAlgorithm` để kiểm tra đầu vào và chạy thuật toán. Mỗi lần chạy trả về danh sách Bước và một Kết quả chạy. Thuật toán cung cấp mã giả và cho biết có cần đỉnh đích                  | 4,5      |
| 19  | entity  | mã giả                     | cho biết dòng theo chỉ số , kiểm tra chỉ số hợp lệ                                                                                                                                                                                                           | 7        |
| 20  | entity  | bước                       | Command: Execute() áp dụng các thay đổi theo thứ tự lên trạng thái chạy, Undo() đảo theo thứ tự ngược; cho biết dòng mã giả, câu giải thích                                                                                                                  | 5,7      |
| 21  | entity  | phiên chạy                 | tạo từ thuật toán, tạo trạng thái chạy ở mốc 0, tới (Execute bước kế), lùi (Undo bước hiện tại), cho biết vị trí hiện tại và Bước tương ứng nếu vị trí > 0, kiểm tra giới hạn tới lùi, cho biết đang chạy, đổi trạng thái (chạy, tạm dừng, dừng), đặt tốc độ | 5,6      |
| 22  | entity  | kết quả chạy               | cho biết kết quả, tóm tắt                                                                                                                                                                                                                                    | 5        |
| 23  | entity  | tham số chạy               | cho biết đỉnh nguồn, đích                                                                                                                                                                                                                                    | 4        |
| 24  | infra   | cấu hình                   | đọc tệp 1 lần khi khởi động, kiểm tra giá trị hợp lệ, trả về cấu hình kèm danh sách cảnh báo; thư mục dữ liệu truyền cho lớp lưu JSON, tốc độ mặc định (số) truyền cho điều khiển chạy thuật toán                                                            | 2,3,5    |
| 25  | entity  | trạng thái chạy            | receiver của bước, do phiên chạy sở hữu (composition): giữ trạng thái và ghi chú theo đỉnh, ghi chú cạnh, cạnh nổi bật, tên cấu trúc, nội dung cấu trúc; nhận thay đổi từ bước, cung cấp trạng thái hiện tại chỉ để đọc                                                    | 5,7      |
| 26  | DTO     | bản sao trạng thái phiên   | cung cấp dữ liệu chỉ đọc, nhất quán tại một thời điểm cho phần xem trạng thái                                                                                                                                                                                | 7        |
| 27  | DTO     | kết quả sinh thuật toán    | chứa danh sách bước và kết quả chạy                                                                                                                                                                                                                          | 5        |
| 28  | DTO     | kết quả đọc cấu hình       | chứa cấu hình và cảnh báo khi đọc tệp                                                                                                                                                                                                                        | 2,3,5    |


build theo phân tầng: Application, Core,Infrastructure, UI, Tests.

- 24/11/2026: chia phiên bản theo use case:
  - v1.0: use case 1, 2, 3 (soạn, lưu, mở đồ thị)
  - v1.1: use case 4, 5, 6, 7 với BFS, DFS, Dijkstra (3 thuật toán nền tảng, mở rộng thêm dần ở bản sau)
- 26/11/2026: bước dùng Command pattern thay cho ảnh chụp trạng thái:
  - cả bước là 1 command, receiver là trạng thái chạy do phiên chạy sở hữu
  - bước chỉ lưu phần thay đổi; nội dung cấu trúc dùng chung thao tác chèn/xóa tại vị trí i cho cả hàng đợi, ngăn xếp, hàng đợi ưu tiên (thuật toán vẫn dùng cấu trúc thật riêng)
  - mốc 0 do phiên chạy tạo: mọi đỉnh chưa xét, danh sách rỗng, chưa có ghi chú, cạnh nổi bật, dòng mã giả; UI hiện đồ thị không có ký hiệu đang xét nào
  - thuật toán chạy thật và ghi lại thay đổi thành các bước
  - đánh đổi: tốn ít bộ nhớ hơn; Undo() phải khôi phục đúng giá trị và thứ tự; nhảy tới bước xa phải đi qua các bước giữa
- 27/11/2026: chốt khung lớp cho sơ đồ UML:
  - interface thuật toán tên `IGraphAlgorithm` (theo gợi ý của thầy); `BfsAlgorithm`, `DfsAlgorithm`, `DijkstraAlgorithm` hiện thực nó (Strategy)
  - ngoại lệ tự tạo: `GraphRuleException`, `RunRuleException` ở Core; `GraphFileFormatException` ở Application (Core không biết tệp)
  - lưu trữ: `IGraphStorage` ở Application, điều khiển lưu/mở đồ thị dùng nó; `JsonGraphStorage` ở Infrastructure hiện thực save/load (Dependency Inversion)
  - `StepChange` là lớp cha của `VertexStatusChange`, `VertexNoteChange`, `HighlightedEdgeChange`, `StructureNameChange`, `StructureItemChange` (lưu thao tác chèn/xóa, vị trí, phần tử); mỗi lớp con tự ghi đè cách áp dụng/hoàn tác (đa hình); `Step` giữ danh sách `StepChange` có thứ tự
  - vai Command: `IStepCommand` (Command), `Step` (ConcreteCommand), `RunState` (Receiver), `RunSession` (Invoker), các thuật toán (Client, tạo ra Step)
  - `Step` không giữ receiver: nhận `RunState` làm tham số lúc `Execute`/`Undo`, vì thuật toán tạo Step trước khi phiên chạy tạo `RunState`
  - `RunSession` sở hữu danh sách bước (composition, kiểu phần tử `IStepCommand`)
  - `IGraphAlgorithm` khai báo thuộc tính chỉ đọc `Pseudocode`; mỗi lớp hiện thực tự giữ mã giả của mình
- 28/11/2026: chốt lưu trữ và tự chạy:
  - `Save`/`Open`/`Load` nhận tên tệp; `JsonGraphStorage` ghép tên tệp với thư mục dữ liệu để lưu và mở đồ thị trong thư mục đó
  - `RunSessionController` ở Application quản lý timer .NET và phát event `StateChanged` sau khi trạng thái phiên thay đổi; UI đăng ký event để cập nhật đồ thị, bảng trạng thái và mã giả
  - UI chuyển việc cập nhật giao diện lên luồng giao diện bằng `Dispatcher.UIThread.Post` hoặc `InvokeAsync` khi nhận event từ luồng nền; Application không phụ thuộc Avalonia
  - `Play` tiến theo nhịp; tới bước cuối thì timer tự dừng; `Pause` và `Stop` dừng timer; `SetSpeed` cập nhật nhịp cả khi đang tự chạy
  - các thao tác trên phiên và việc đọc trạng thái phải được đồng bộ để UI nhận trạng thái nhất quán; callback timer cũ không được tiến tiếp sau khi dừng, kết thúc phiên hoặc đổi tốc độ
  - `Running` nghĩa là đang tự chạy. Khi tạm dừng hoặc tới bước cuối, phiên không còn ở trạng thái `Running`.
  - `RunSessionController.Stop()` dừng timer và gọi `EndSession()`. `EndSession()` dừng phiên và xóa phiên hiện tại.
  - `JsonGraphStorage` kiểm tra tên tệp trước khi ghép với thư mục dữ liệu. Tên chứa đường dẫn như `../x` hoặc `a/b.json` không hợp lệ.
  - `GetRunState()` tạo snapshot dưới khóa và sao chép các bộ sưu tập. UI đọc snapshot thay vì trạng thái đang thay đổi.
  - Tên tệp không hợp lệ gây `GraphFileNameException`. Nội dung tệp sai định dạng hoặc thiếu trường gây `GraphFileFormatException`.
- 30/11/2026:
  - thêm `IReadOnlyGraph` và đồ thị mặc định Untitled.
- 1/12/2026:
  - `JsonGraphStorage` dùng các lớp DTO `private` lồng bên trong (`GraphDto`, `VertexDto`, `EdgeDto`) với kiểu nullable để phát hiện thiếu trường ở mọi cấp.
  - Tệp JSON luôn lưu trọng số cạnh; khi đọc đồ thị không trọng số mà tệp ghi trọng số khác 1 thì bỏ qua, để `Graph.AddEdge` ép về 1.
  - `Save` ghi qua tệp tạm `.tmp` rồi đổi tên để không làm hỏng tệp cũ khi lỗi giữa chừng; xóa tệp `.tmp` nếu ghi lỗi.
  - `Load` bọc lỗi đọc tệp, sai cú pháp JSON, thiếu trường và vi phạm quy tắc đồ thị vào `GraphFileFormatException`; lỗi ghi tệp ở `Save` ném `GraphStorageException` để UI chỉ bắt ngoại lệ tự tạo.
- 8/12/2026:
  - Thêm `IGraphStorage.Exists(fileName)` (hiện thực qua `ResolvePath` + `File.Exists` trong `JsonGraphStorage`) và `SaveGraphController.FileExists(fileName)` để kiểm tra trùng tệp trước khi hỏi xác nhận ghi đè.
  - `JsonGraphStorage.ListFiles` bọc `IOException`/`UnauthorizedAccessException` vào `GraphStorageException` thống nhất với `Save`.
  - Hoàn thiện UI v1.0 (`App.axaml.cs`, `MainWindow.axaml.cs`, `GraphRenderer`, `ConfirmDialog`) và thêm tệp cấu hình mẫu `src/UI/config.json` (tự sao chép vào thư mục đầu ra khi build; không đặt sẵn `dataDirectory` để mặc định dùng `SpecialFolder.ApplicationData`, tránh lỗi quyền ghi khi cài ứng dụng ở thư mục chỉ đọc).
  - Quyết định kéo đỉnh ở UI: mỗi sự kiện `PointerMoved` khi đang kéo gọi ngay `GraphEditorController.MoveVertex`, nên chỉ cần bắt đầu kéo là bật cờ `HasUnsavedChanges`.
- 10/12/2026:
  - Thống nhất trách nhiệm v1.1: `RunSession` trực tiếp gọi `IGraphAlgorithm.ValidateInput` và `Run` khi khởi tạo phiên; `AlgorithmSelectionController` chỉ lấy danh sách thuật toán và dựng `RunParameters`.
  - Đổi kiểu tham số đồ thị trong `IGraphAlgorithm`, `RunSession` và `AlgorithmRunController.CreateSession` sang `IReadOnlyGraph` (đúng ISP và khớp `GraphEditorController.CurrentGraph`).
  - Kết quả cuối (`RunResult`) chỉ hiển thị trên UI khi `Position == n` (bước cuối); bấm Tự chạy khi đã ở mốc `n` sẽ bị từ chối và không bật timer.
- 11/12/2026:
  - Quy ước `RunSessionStatus`: `Ready` (mới tạo ở mốc 0), `Running` (đang tự chạy), `Paused` (tạm dừng hoặc tự chạy xong chạm mốc `n`, phiên vẫn tồn tại để xem kết quả và bấm lùi), `Stopped` (chỉ dùng khi gọi `Stop()` / `EndSession()` để kết thúc phiên).
  - `Pause()` khi phiên đang `Ready` hoặc `Paused` giữ nguyên trạng thái (idempotent, không báo lỗi); `Start()` khi đang `Running` và `Stop()` khi đã `Stopped` cũng idempotent (không báo lỗi; `RunSessionController` luôn hủy timer cũ và tăng `timerGeneration` trước khi bật timer mới nên không bao giờ sinh hai timer); khi phiên đã `Stopped`, mọi lệnh `Next`, `Previous`, `Start`, `Pause`, `SetSpeed` đều ném `RunRuleException`. Cả `Pause()` và `Stop()` cập nhật/kết thúc phiên ở `AlgorithmRunController` trước rồi mới dừng timer (nếu có nhịp lọt giữa, `AdvanceAutomatically` thấy trạng thái không còn `Running` dưới khóa và bỏ qua).
  - Kiểm tra tồn tại phiên và đọc `RunSession.Status` thực hiện trong cùng một lời gọi đồng bộ dưới khóa `syncRoot` (không tách lời gọi `HasSession` riêng trước khi gọi thao tác).
  - Chốt mã giả tiếng Việt cho BFS, DFS (đệ quy / Call Stack) và Dijkstra; chỉ số dòng `0`-based trong `Pseudocode`, duyệt đỉnh kề theo thứ tự nhãn tăng dần (`StringComparer.Ordinal`).
  - Chốt chữ ký v1.1 khớp sơ đồ tuần tự:
    - `RunSession(graph, algorithm, parameters, speed)` tự gọi `ValidateInput`, `Run` và kiểm tra tốc độ ngay trong constructor; thêm `Speed`, `TotalSteps`, `AdvanceAutomatically(): bool` (tách khỏi `Next()`/`Previous()` vốn từ chối khi `Running` theo QT8). `AdvanceAutomatically()` trả `true` nếu đã tiến được 1 bước (`false` nếu không còn `Running` hoặc không còn bước kế), và tự chuyển `Running -> Paused` khi chạm mốc `n`; `AlgorithmRunController` đọc luôn `shouldStopTimer = currentSession.Status != RunSessionStatus.Running` trong cùng khóa `syncRoot` để trả `(advanced, shouldStopTimer)`. Không giữ lại `graph`/`algorithm`/`parameters` sau khởi tạo, chỉ giữ `Pseudocode`.
    - `Pseudocode` bổ sung `Lines: IReadOnlyList<string>` để đổ sang `RunStateSnapshot`. `Step` sao chép danh sách `changes` trong constructor để tránh bị sửa từ bên ngoài. Nếu có thuật toán sinh `0` bước thì mốc `0` đồng thời là mốc `n`, hiển thị luôn `ResultSummary` (cả 3 thuật toán BFS/DFS/Dijkstra trên đồ thị hợp lệ đều sinh ít nhất 1 bước).
    - `AlgorithmRunController`: `Start(): double` trả tốc độ hiện tại, `SetSpeed(speed): bool` trả `isRunning`, `AdvanceAutomatically()` trả `(advanced, shouldStopTimer)` — đều trả gọn trong một lần khóa `syncRoot`; bỏ `GetResult()`, đưa `TotalSteps` và `ResultSummary: string?` (chỉ điền khi `Position == TotalSteps`) vào `RunStateSnapshot`; bỏ `IsPlaying` trên `RunSessionController`. Mọi lệnh trên phiên (`Next`, `Previous`, `Start`, `Pause`, `SetSpeed`, `EndSession`) khi chưa có phiên đều ném `RunRuleException` (khớp `seq-analysis-autoplay`); `CreateSession` khi đã có phiên cũng ném `RunRuleException` (khớp `seq-analysis-start`). Mốc `0` có `Explanation = "Chưa bắt đầu"` và `HighlightedLine = null`.
    - Đơn vị `speed` và `timerGeneration`: `speed` tính bằng **bước/giây**, chu kỳ `System.Threading.Timer` là `1000 / speed` ms được kẹp hai đầu trong `[1, int.MaxValue]` ms (không phải đổi QT9 ở `Core`/`AppConfiguration`, đồng thời tránh `ArgumentOutOfRangeException` khi tốc độ quá nhỏ hoặc quá lớn); mọi thao tác bật, đổi nhịp hay dừng timer (`Play`, `Pause`, `Stop`, `SetSpeed`, chạm mốc `n`) đều tăng `timerGeneration` để loại bỏ nhịp cũ đã xếp hàng.
    - Quy ước ngoại lệ v1.1: tham số `null` ném `ArgumentNullException` (đồng nhất v1.0); mọi nhánh từ chối nghiệp vụ ở `Pseudocode`, `IGraphAlgorithm`, `RunSession` và `AlgorithmRunController` đều ném `RunRuleException`, `RunSessionController` để nổi thẳng lên UI bắt; riêng `RunState`, `Step` và các lớp con `StepChange` ném `ArgumentException`/`ArgumentOutOfRangeException` vì sai lệch ở đó là lỗi lập trình nội bộ từ thuật toán, không phải lỗi thao tác người dùng (`Step.Execute`/`Undo` không rollback nửa chừng khi xảy ra lỗi lập trình ở một `StepChange`).

- v1.2: thêm A* cho UC-04 đến UC-07. Đăng ký `AStarAlgorithm` trong `App`, dùng lại `RunSession`, `StepRecorder` và `PathResult`.

- v1.3: `RunState.EdgeNotes` lưu ghi chú theo cặp nhãn có thứ tự `(From, To)`. `StepRecorder.SetEdgeNote` ghi `EdgeNoteChange : StepChange` để áp dụng/hoàn tác (`null` xóa ghi chú). `RunStateSnapshot.EdgeNotes` là bản sao chỉ đọc. [Sơ đồ lớp](diagram/class_diagram.puml).

Quy ước chung cho các thuật toán:
- Mã giả viết bằng tiếng Việt; `Pseudocode` đánh chỉ số `0`-based (`0..Count-1`), UI hiển thị `1..Count`.
- Duyệt đỉnh kề theo nhãn tăng dần (`StringComparer.Ordinal`). Dùng `GraphAdjacency` cho đồ thị gốc, riêng Edmonds–Karp xét mạng dư.
- Với thuật toán có `RequiresTarget = false` (BFS, DFS), nếu người dùng vẫn truyền `Target != null` thì bỏ qua, không báo lỗi.
- `Run(graph, parameters)` luôn gọi lại `ValidateInput(graph, parameters)` ở đầu hàm để vẫn bảo vệ đầu vào khi thuật toán được gọi độc lập ngoài `RunSession`.
- Dùng lớp hỗ trợ `internal` `StepRecorder` (giữ một `RunState` bóng nội bộ để tự lấy `before`, áp ngay lên bản bóng và đánh số bước `1..n` liên tiếp) nhằm tránh sai lệch cặp `before`/`after` khi `Undo`.

### BFS (`BfsAlgorithm`, `RequiresTarget = false`, trả `TraversalResult`)
- Tên cấu trúc: `Hàng đợi (Queue)` · Ghi chú đỉnh: thứ tự duyệt (`#1`, `#2`, ...).
- Ánh xạ bước gọn (không sinh bước trống cho hai dòng tiêu đề vòng lặp `1` và `3`): `0` (khởi tạo `Hàng đợi (Queue)`, `s -> Queued`, `Enqueue(s)`), `2` (bỏ cạnh nổi bật, `RemoveAt(0)`, `u -> Visiting`, ghi chú `#k`), `4` (tô sáng cạnh `(u, v)` và kiểm tra `v` chưa xét hay bỏ qua), `5` (nếu `v` là `Unvisited`: `v -> Queued`, `Enqueue(v)`), `6` (bỏ cạnh nổi bật, `u -> Finished`).
- Các dòng mã giả (`0..6`):
  - `0`: `Khởi tạo hàng đợi Q rỗng; đánh dấu s là Đang chờ, đưa s vào Q`
  - `1`: `Lặp khi Q khác rỗng:`
  - `2`: `    Lấy đỉnh u ở đầu Q, đánh dấu Đang xét và ghi vào thứ tự duyệt`
  - `3`: `    Với mỗi đỉnh kề v của u:`
  - `4`: `        Nếu v là Chưa xét:`
  - `5`: `            Đánh dấu v là Đang chờ, đưa v vào cuối Q`
  - `6`: `    Đánh dấu u là Đã xong`

### DFS (`DfsAlgorithm`, `RequiresTarget = false`, trả `TraversalResult`, dạng đệ quy)
- Tên cấu trúc: `Ngăn xếp gọi (Call Stack)` · Ghi chú đỉnh: thứ tự duyệt (`#1`, `#2`, ...).
- Ánh xạ bước gọn (bỏ dòng tiêu đề vòng lặp `2`): `0` (đặt tên cấu trúc `Ngăn xếp gọi (Call Stack)` và bắt đầu `DFS(s)`), `1` (bỏ cạnh nổi bật, `u -> Visiting`, ghi chú `#k`, đẩy `u` vào cuối Call Stack bằng `Enqueue`), `3` (tô cạnh `(u, v)` và kiểm tra `v` là `Chưa xét` hay bỏ qua), `4` (giữ riêng trước khi vào dòng `1` của `v`, giữ cạnh `(u, v)` nổi bật với giải thích `"Gọi đệ quy DFS(v)."`), `5` (bỏ cạnh nổi bật, `u -> Finished`, lấy `u` khỏi đỉnh Call Stack bằng `RemoveAt(StructureCount - 1)`). Khi quay về từ đệ quy `DFS(v)` không sinh bước trung gian riêng (Call Stack đã lộ sẵn `u` ở đỉnh ngăn xếp sau bước `5` của `v`).
- Các dòng mã giả (`0..5`):
  - `0`: `Gọi DFS(s)`
  - `1`: `DFS(u): Đánh dấu u là Đang xét, ghi thứ tự duyệt, đưa u vào Call Stack`
  - `2`: `    Với mỗi đỉnh kề v của u:`
  - `3`: `        Nếu v là Chưa xét:`
  - `4`: `            Gọi đệ quy DFS(v)`
  - `5`: `    Đánh dấu u là Đã xong, lấy u ra khỏi Call Stack`

### Dijkstra (`DijkstraAlgorithm`, `RequiresTarget = true`, trả `PathResult`)
- Tên cấu trúc: `Hàng đợi ưu tiên (PQ)` (phần tử dạng `v (d=5)`, định dạng số bằng `CultureInfo.InvariantCulture`, sắp tăng theo `d` rồi theo nhãn `StringComparer.Ordinal`) · Ghi chú đỉnh: `d = inf`, `d = 0`, `d = ...`.
- Ánh xạ bước gọn (bỏ hai dòng tiêu đề vòng lặp `1` và `5`): `0` (đặt tên cấu trúc `Hàng đợi ưu tiên (PQ)`, gán `d = inf` cho mọi đỉnh, `d[s] = 0`, `s -> Queued`, chèn `s (d=0)` vào PQ), `2` (bỏ cạnh nổi bật, `RemoveAt(0)` lấy đỉnh `u` có `d` nhỏ nhất), `3` (nếu `u` đã `Finished` thì bỏ qua), `4` (`u -> Visiting`; nếu `u == target` thì dừng vòng lặp tìm kiếm), `6` (tô cạnh `(u, v)`, nếu `d[u] + w < d[v]` thì cập nhật `d[v]`, `prev[v] = u`, `v -> Queued` nếu đang `Unvisited`, chèn vào PQ đúng vị trí sắp tăng; ngược lại giữ nguyên), `7` (bỏ cạnh nổi bật, `u -> Finished`), `8` (bỏ cạnh nổi bật; nếu tìm thấy đường đi thì truy vết `prev[]` và đổi các đỉnh trên đường đi sang `OnPath`, ngược lại thông báo không tìm thấy).
- Các dòng mã giả (`0..8`):
  - `0`: `Khởi tạo d[v] = inf với mọi v; d[s] = 0; đưa (s, 0) vào PQ`
  - `1`: `Lặp khi PQ khác rỗng:`
  - `2`: `    Lấy đỉnh u có d[u] nhỏ nhất khỏi PQ`
  - `3`: `    Nếu u đã ở trạng thái Đã xong thì bỏ qua`
  - `4`: `    Đánh dấu u là Đang xét; nếu u là đích thì dừng tìm kiếm`
  - `5`: `    Với mỗi cạnh (u, v) có trọng số w:`
  - `6`: `        Nếu d[u] + w < d[v]: cập nhật d[v], prev[v] = u, đưa (v, d[v]) vào PQ`
  - `7`: `    Đánh dấu u là Đã xong`
  - `8`: `Truy vết từ đích về nguồn qua prev[] và tô đường đi ngắn nhất (nếu tìm thấy)`

### A* — v1.2 (`AStarAlgorithm`, `RequiresTarget = true`, trả `PathResult`)

- Đầu vào như Dijkstra (QT2, QT7). Trong `Run`, tính một lần $k=\min_{d(u,v)>0} w(u,v)/d(u,v)$ trên các cạnh, với $d$ là khoảng cách Euclid. Bỏ cạnh dài 0 khi tính $k$ nhưng vẫn xét khi tìm đường. Nếu không còn cạnh để tính hoặc có cạnh dài dương với trọng số 0, đặt $k=0$.
- $g(v)$ là chi phí tốt nhất đã biết từ nguồn, $h(v)=k\,d(v,t)$ và $f(v)=g(v)+h(v)$. Theo bất đẳng thức tam giác, $h(u)\le k\,d(u,v)+h(v)\le w(u,v)+h(v)$. Vì $h(t)=0$, ước lượng nhất quán và chấp nhận được.
- Tên cấu trúc: `Hàng đợi ưu tiên (PQ)`. Phần tử dạng `B (g=2, h=1, f=3)`, sắp tăng theo `f` rồi theo nhãn `StringComparer.Ordinal`. Chỉ làm tròn đến 2 chữ số sau dấu phẩy khi hiển thị. Ghi chú đỉnh: `g = inf`, `g = 0`, `f = ...`.
- Ánh xạ bước như Dijkstra, bỏ hai dòng `1` và `5`. Mốc 0 hiện “Chưa bắt đầu”. Bước 1 (dòng `0`) giải thích giá trị `k`. Nếu `k = 0`, A* xét đỉnh theo `g` như Dijkstra.
- Các dòng mã giả (`0..8`):
  - `0`: `Tính k và h, đặt g[v] = inf với mọi v, g[s] = 0, đưa (s, h[s]) vào PQ`
  - `1`: `Lặp khi PQ khác rỗng:`
  - `2`: `    Lấy đỉnh u có f[u] nhỏ nhất khỏi PQ`
  - `3`: `    Nếu u đã ở trạng thái Đã xong thì bỏ qua`
  - `4`: `    Đánh dấu u là Đang xét, nếu u là đích thì dừng tìm kiếm`
  - `5`: `    Với mỗi cạnh (u, v) có trọng số w:`
  - `6`: `        Nếu g[u] + w < g[v], cập nhật g[v], prev[v] = u và đưa (v, g[v] + h[v]) vào PQ`
  - `7`: `    Đánh dấu u là Đã xong`
  - `8`: `Truy vết từ đích về nguồn qua prev[] và tô đường đi ngắn nhất (nếu tìm thấy)`


### Edmonds–Karp — v1.3 (`EdmondsKarpAlgorithm`, `RequiresTarget = true`, trả `FlowResult`)

- Tên hiển thị: `Edmonds–Karp` (Ford–Fulkerson dùng BFS). Đầu vào theo QT2, QT10.
- Mạng dư: $r(u,v)=c(u,v)-f(u,v)+f(v,u)$, cung không tồn tại có $c=f=0$. Xét cả cung vào và ra, lấy mỗi $v$ có $r(u,v)>0$ một lần theo `Ordinal`. Không dùng trực tiếp `GraphAdjacency.GetNeighbors` vì có thể chỉ có cung ngược mang luồng.
- Với mỗi chiều trên đường tăng $P$, rút $x=\min(\Delta,f(v,u))$ khỏi cung ngược trước, rồi đẩy $\Delta-x$ trên cung thuận. Vì $\Delta\le r(u,v)$ nên $\Delta-x\le c(u,v)-f(u,v)$.
- Ghi chú cung gốc: `f/c` (ví dụ `2/5`), định dạng từng số bằng `"0.##"` với `CultureInfo.InvariantCulture` khi hiển thị. Mốc 0 chưa có ghi chú.
- `FlowResult : RunResult` lưu `MaxFlow`, `SourceSide` (tập S) và `CutEdges` (các cung gốc từ S sang T kèm sức chứa). `GetSummary()` trả các giá trị này và tổng sức chứa lát cắt để đối chiếu với luồng cực đại.
- Ánh xạ bước theo `HighlightedLine` (mỗi mục một bước, bỏ dòng lặp `1`):
  - `0` Khởi tạo mỗi vòng: chỉ lần đầu đặt luồng bằng 0 và ghi `0/c`. Xóa tô cạnh, đặt mọi đỉnh về `Unvisited`, đổi cấu trúc thành `Hàng đợi (Queue)` chỉ chứa nguồn `Queued`.
  - `2` Mỗi lần lấy một đỉnh: đỉnh trước sang `Finished`, đỉnh vừa lấy sang `Visiting`, gộp các lần thêm đỉnh mới (`Queued`). Dừng ngay khi đưa đích vào hàng đợi.
  - `3` Nếu hàng đợi cạn mà chưa gặp đích, chuyển đỉnh cuối sang `Finished`. S gồm các đỉnh `Finished`, T gồm các đỉnh `Unvisited`. Hiện `ResultSummary`.
  - `4` Tô `OnPath`, đổi cấu trúc thành `Đường tăng luồng` chứa dãy đỉnh từ nguồn đến đích và báo $\Delta$.
  - `5` Cập nhật mọi ghi chú cung thay đổi trong cùng một bước. `Explanation` liệt kê các thay đổi và tổng luồng mới. Tổng luồng là biến cục bộ trong `Run`, không thêm vào `RunState`.
- Các dòng mã giả (`0..5`):
  - `0`: `Lần đầu đặt f = 0, F = 0. Mỗi vòng xóa bảng cha, đặt Q = [s] và tập đã thăm = {s}`
  - `1`: `Lặp khi Q khác rỗng và chưa gặp t:`
  - `2`: `    Lấy u ở đầu Q. Với mỗi v kề dư chưa thăm, đánh dấu v, ghi cha u, thêm v vào Q và dừng nếu v = t`
  - `3`: `Nếu chưa gặp t, trả F và lát cắt với S là tập đỉnh đã thăm`
  - `4`: `Truy vết từ t về s để dựng đường P, đặt Δ = min r(u,v) trên P`
  - `5`: `Rút ngược rồi đẩy thuận trên P với lượng Δ, tăng F thêm Δ và quay lại dòng đầu`
