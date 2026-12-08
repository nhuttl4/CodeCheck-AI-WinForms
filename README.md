# CodeCheck · Kiểm tra mã với Ollama và SQL Server

Bản này được sửa từ CodeCheck V3 SQL trong gói nguồn. Chương trình dùng C# WinForms, .NET 8 và SQL Server. AI dùng mô hình đã tải về máy qua Ollama. Không cần khóa API hoặc nạp tiền.

## 1. Chuẩn bị một lần trên Windows x64

1. Giải nén toàn bộ gói vào **thư mục mới**. Không chạy tệp EXE từ bản cũ.
2. Cài [Ollama cho Windows](https://ollama.com/download/windows) và mở ứng dụng Ollama.
3. Nhấp đúp **01_TaiMoHinh.cmd** để tải Qwen2.5-Coder 3B (khoảng 1,9 GB). Có thể thay bước này bằng lệnh PowerShell dưới đây.

```powershell
ollama pull qwen2.5-coder:3b
ollama list
```

4. Đảm bảo máy có .NET 8 SDK, .NET Desktop Runtime 8 x64 và SQL Server. Nếu dùng Visual Studio, chọn bộ công cụ **.NET desktop development**. Lần đầu khôi phục NuGet và tải mô hình cần Internet.
5. Nhấp đúp **02_Chay_CodeCheck.cmd** hoặc mở **KiemTraCodeAI.sln** trong Visual Studio và nhấn **F5**. Tệp lệnh sẽ biên dịch mã nguồn trên máy rồi mở ứng dụng. Để tránh mở nhầm phiên bản cũ, gói không chứa bản EXE cũ.

## 2. Kết nối SQL Server

Nếu đang dùng đúng cơ sở dữ liệu cũ, giữ nguyên kết nối. Nếu chưa có cấu hình, ứng dụng thử LocalDB với tài khoản Windows trước. Để dùng SQL Server mặc định trên máy, bấm **Cấu hình CSDL** ở cuối màn hình đăng nhập.

| Trường | Giá trị |
| --- | --- |
| Máy chủ | `localhost` nếu SQL Server của bạn dùng phiên bản mặc định. Nếu khác, nhập đúng tên trong SSMS. |
| Cơ sở dữ liệu | `CodeCheckDB` hoặc tên cơ sở dữ liệu CodeCheck V3 SQL đã dùng |
| Xác thực | SQL Server (tên đăng nhập và mật khẩu) hoặc Windows tùy máy |
| Tài khoản SQL | Tự nhập thông tin trên máy mình. Sau đó bấm **Kiểm tra kết nối → Lưu và kết nối**. |

Tài khoản SQL có quyền phù hợp sẽ cho phép ứng dụng tạo CSDL và nạp dữ liệu mẫu khi cần. Nếu không có quyền tạo CSDL, nhờ quản trị viên chạy **CodeCheckDB.sql** trong SSMS trên đúng máy chủ. Script ở thư mục gốc và bản nhúng trong `KiemTraCodeAI/Database` có cùng nội dung. Chỉ dùng một bản.

Với CSDL mẫu, đăng nhập CodeCheck bằng **CodeCheck1** và **Demo@123** hoặc đăng ký tài khoản mới. Đây là tài khoản ứng dụng dùng thử. Dùng tài khoản SQL của bạn ở màn hình kết nối.

## 3. Thử AI

1. Chọn **Cấu hình AI → Mô hình đã cài**, chọn `qwen2.5-coder:3b`. Có thể dùng ngay tên mặc định.
2. Bấm **Kiểm tra kết nối**. Chương trình kiểm tra danh sách mô hình trên máy rồi yêu cầu Ollama trả lời một mẫu JSON ngắn. Khi thấy thông báo Ollama đã trả lời, bấm **Lưu cấu hình**.
3. Mở **Kiểm tra mã**, chọn **C#**, dán ví dụ thiếu dấu chấm phẩy dưới đây, bấm **Kiểm tra với AI**.

```csharp
using System;
int a = 5;
int b = 10;
Console.WriteLine(a + b)
```

4. Xem tên bộ kiểm tra, danh sách lỗi và mã đề xuất. Ví dụ trên thiếu `;` ở dòng 4. Khi bổ sung dấu này và chạy bằng C#, kết quả mong đợi là `15`. CodeCheck chỉ phân tích mã, không thực thi mã bạn dán. Mô hình có thể nhận xét sai hoặc bỏ sót lỗi.
5. Mở **Lịch sử** và chọn kết quả vừa tạo. Thử đăng xuất, đăng nhập lại cùng tài khoản và kiểm tra xem bản ghi còn ở đó hay không.

| Nhãn trên giao diện | Nguồn kết quả |
| --- | --- |
| Ollama | Mô hình trên máy trả kết quả kiểm tra. |
| Ollama + cục bộ | Mô hình đưa ra nhận xét và bộ kiểm tra cú pháp đề xuất phần sửa. |
| Cục bộ | Bộ phân tích cú pháp chạy trực tiếp. Nếu AI gặp sự cố, giao diện hiện lý do chuyển sang chế độ này. |
| Chưa kiểm tra được | AI không trả kết quả và ngôn ngữ chưa có bộ kiểm tra cục bộ phù hợp. |

## 4. Xử lý sự cố

- **Không kết nối được Ollama**. Mở Ollama trên Windows. Chạy `ollama list` trong cửa sổ PowerShell mới. Nếu dịch vụ chưa chạy, có thể mở `ollama serve` và giữ cửa sổ đó. Không khởi động thêm máy chủ khi cổng 11434 đang được Ollama sử dụng.
- **Máy chạy chậm hoặc thiếu bộ nhớ**. Tải bản nhỏ hơn bằng `ollama pull qwen2.5-coder:1.5b`, sau đó chọn đúng tên mô hình ở **Cấu hình AI**, kiểm tra và lưu lại. Chất lượng gợi ý phụ thuộc mô hình và đoạn mã.
- **AI trả lời chậm**. Ứng dụng giữ mô hình trong bộ nhớ 30 phút sau lần dùng cuối và tự nạp sẵn khi bạn mở **Kiểm tra mã**, nên chỉ lần kiểm tra đầu tiên sau khi mở Ollama là chậm hơn. Thời gian mỗi lần kiểm tra hiện ở cuối dòng kết quả, ví dụ `Đã lưu • 12,3 giây`. Nếu vẫn chậm, thử lần lượt các cách sau.
  1. Trong lúc kiểm tra, chạy `ollama ps` trong PowerShell. Cột PROCESSOR cho biết mô hình chạy bằng GPU hay CPU. Chạy bằng CPU thường chỉ được vài token mỗi giây nên các câu trả lời dài sẽ mất cả phút.
  2. Dùng `qwen2.5-coder:1.5b` thay cho bản 3B. Bản này thường nhanh gần gấp đôi, đổi lại gợi ý kém chính xác hơn.
  3. Kiểm tra từng hàm hoặc từng đoạn ngắn. AI phải viết lại toàn bộ mã sửa trong ô **Mã đề xuất**, nên mã càng dài thì càng chờ lâu.
  4. Tùy chọn: đặt biến môi trường `OLLAMA_NUM_PARALLEL=1` (và có thể thử thêm `OLLAMA_FLASH_ATTENTION=1`) cho tài khoản Windows, rồi thoát và mở lại Ollama. Cách đặt biến xem trong [Ollama FAQ](https://docs.ollama.com/faq).
- **Mã quá dài hoặc phản hồi thiếu**. Thử từng hàm hoặc từng đoạn mã ngắn. Ứng dụng nhận tối đa 100.000 ký tự. Khi dữ liệu đã đóng gói vượt 32.000 ký tự, phần AI chuyển sang bộ phân tích cục bộ nếu ngôn ngữ được hỗ trợ. Thời gian chờ một yêu cầu sinh kết quả là 5 phút. Có thể nhấn **Hủy kiểm tra**.
- **Không thấy mô hình**. Dùng phiên bản Ollama mới, mô hình GGUF đã tải trên máy và tên đúng như `ollama list`. CodeCheck lọc mô hình đám mây. Nếu chỉ cần kiểm tra cú pháp, chọn **Kiểm tra cục bộ**.
- **Lỗi NuGet hoặc .NET**. Chạy `dotnet --list-sdks` để kiểm tra SDK. Bật nguồn nuget.org trong Visual Studio rồi khôi phục các gói của solution. Máy cần .NET Desktop Runtime 8 để chạy.
- **Lỗi SQL Server**. Đối chiếu tên máy chủ và xác thực với SSMS. Biến môi trường `CODECHECK_SQL`, nếu đã đặt, được ưu tiên hơn cấu hình trong giao diện.

## 5. Dữ liệu và quyền riêng tư

- Phần AI chỉ gọi `http://127.0.0.1:11434/api/tags` và `http://127.0.0.1:11434/api/chat`. Ứng dụng không tự tải mô hình, không dùng dịch vụ AI bên ngoài và không đọc khóa AI cũ để gọi dịch vụ. Có thể tắt tính năng đám mây của Ollama theo [tài liệu chính thức](https://docs.ollama.com/faq).
- Lịch sử gồm mã gốc và mã đề xuất được lưu vào SQL Server đã cấu hình. Nếu máy chủ SQL đặt ở máy khác thì dữ liệu lịch sử cũng nằm ở đó. Chỉ dùng mã được phép lưu, xóa thông tin bí mật trước khi dán.
- Tên mô hình được lưu theo người dùng Windows trong `%LOCALAPPDATA%\CodeCheck\settings.json`. Mật khẩu SQL được bảo vệ bằng DPAPI. Không tải tệp cấu hình cá nhân lên GitHub.
- Ứng dụng giữ nguyên các bảng và lịch sử cũ. Trang chủ tự tính cả kết quả AI cũ và Ollama mới. Nếu cần cập nhật riêng view thống kê của CSDL cũ, chọn đúng CSDL trong SSMS rồi chạy `KiemTraCodeAI/Database/CapNhatView_Ollama.sql` một lần. Bước này là tùy chọn. Khi tạo CSDL mới, view đã được cập nhật sẵn.

## 6. Kiểm thử và xuất bản

Chạy **03_KiemThu.cmd** để biên dịch ứng dụng và chạy bộ kiểm thử độc lập. Phần kiểm thử dùng dữ liệu tạm và giả lập HTTP, không thay đổi CSDL SQL Server của bạn. Để thử thêm một yêu cầu thật trên mô hình mặc định, chạy lệnh sau trong thư mục chứa solution.

```powershell
dotnet run --project KiemThu/KiemThu.csproj -c Release -- --ollama
```

Để tạo thư mục chạy thử mới sau khi cài .NET 8 SDK, chạy **04_Xuat_ChayThu.cmd**. Khi thành công, mở `ChayThu/KiemTraCodeAI.exe` và giữ nguyên các tệp đi kèm. Máy chạy bản xuất vẫn cần .NET Desktop Runtime 8 x64, SQL Server và Ollama cùng mô hình cục bộ nếu sử dụng AI.

Xem thêm [mô hình Qwen2.5-Coder](https://ollama.com/library/qwen2.5-coder:3b), [API Ollama](https://docs.ollama.com/api/chat) và [định dạng phản hồi](https://docs.ollama.com/capabilities/structured-outputs).
