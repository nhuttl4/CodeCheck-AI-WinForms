using System.Text;
using System.Text.RegularExpressions;
using KiemTraCodeAI.Models;
using TreeSitter;

namespace KiemTraCodeAI.Services;

// Phân tích cây cú pháp trên máy. Không biên dịch hoặc thực thi mã người dùng.
internal static class AIService
{
    public const int MaxLength = 100_000;

    public static void Validate(string source)
    {
        if (string.IsNullOrWhiteSpace(source)) throw new ArgumentException("Hãy nhập mã, dán mã hoặc mở tệp nguồn.");
        if (source.Length > MaxLength) throw new ArgumentException("Mã vượt quá 100.000 ký tự. Hãy kiểm tra từng phần.");
        if (source.Contains('\0')) throw new ArgumentException("Tệp có dữ liệu nhị phân. Hãy chọn tệp văn bản.");
    }

    public static Review Analyze(string source, string name)
    {
        Validate(source);
        if (!Languages.Local.TryGetValue(name, out string? grammar))
            return new(name, "Cục bộ", "", [], false);

        if (grammar == "c-sharp") return CSharpReview.Analyze(source.ReplaceLineEndings("\n"));

        try
        {
            using var language = new Language(grammar);
            using var parser = new Parser(language);
            return AnalyzeTree(source.ReplaceLineEndings("\n"), name, grammar, parser);
        }
        catch (Exception ex) when (ex is DllNotFoundException or BadImageFormatException or EntryPointNotFoundException)
        {
            throw new InvalidOperationException($"Không tải được bộ phân tích {name}. Hãy giải nén đủ thư mục ứng dụng hoặc chọn AI.", ex);
        }
    }

    private static Review AnalyzeTree(string source, string name, string grammar, Parser parser)
    {
        if (grammar == "php" && !source.Contains("<?"))
            return new(name, "Cục bộ", "", [new(1, "Thiếu thẻ PHP", "Đoạn mã có thể bị đọc thành văn bản.", "Thêm <?php trước đoạn mã rồi kiểm tra lại.")]);
        using var tree = parser.Parse(source) ?? throw new InvalidOperationException("Không phân tích được mã.");
        var findings = new List<CodeError>();
        bool more = false;
        var edits = new List<(int Start, int Length, string Text)>();
        void Report(int line, string message, string why, string how)
        {
            if (findings.Count >= 100) { more = true; return; }
            if (!findings.Any(x => x.LineNumber == line && x.Message == message))
                findings.Add(new(line, message, why, how));
        }
        // Bỏ qua nội dung chuỗi và chú thích khi áp dụng các quy tắc bổ sung.
        var mask = source.ToCharArray();
        var pending = new Stack<Node>();
        pending.Push(tree.RootNode);
        while (pending.TryPop(out var node))
        {
            int line = node.StartPosition.Row + 1;
            if (grammar is "c" or "cpp" && node.Type == "function_definition")
            {
                var type = node.GetChildForField("type");
                var declarator = node.GetChildForField("declarator");
                var body = node.GetChildForField("body");
                if (type?.Text is "int" or "float" or "double" or "bool" or "char" or "long" &&
                    declarator != null && !Regex.IsMatch(declarator.Text, @"^\s*main\s*\(") && body != null)
                {
                    // Chỉ đếm câu lệnh thực, tránh nhầm từ "return" trong chú thích.
                    var search = new Stack<Node>();
                    search.Push(body);
                    bool returns = false;
                    while (search.TryPop(out var part))
                    {
                        if (part.Type is "return_statement" or "throw_statement" or "co_return_statement")
                        { returns = true; break; }
                        if (part.Type != "lambda_expression")
                            foreach (var child in part.NamedChildren) search.Push(child);
                    }
                    if (!returns)
                        Report(line, "Kiểm tra giá trị trả về", $"Hàm khai báo kiểu {type.Text} nhưng chưa thấy lệnh return.",
                            "Nếu hàm có thể kết thúc, hãy trả về kết quả phù hợp với kiểu đã khai báo.");
                }
            }
            if (grammar == "html" && node.Type == "erroneous_end_tag")
            {
                string expected = "";
                if (node.Parent is { } parent)
                {
                    var open = parent.Children.FirstOrDefault(c => c.Type == "start_tag");
                    if (open is not null)
                        expected = Regex.Match(open.Text, @"^<([A-Za-z][A-Za-z0-9.:-]*)").Groups[1].Value;
                }
                Report(line, "Thẻ đóng không khớp", $"Không tìm được thẻ mở tương ứng với {node.Text}.",
                    expected == "" ? "Đối chiếu lại tên và thứ tự các thẻ." : $"Kiểm tra xem có phải đóng bằng </{expected}> hay không.");
                if (expected != "") edits.Add((node.StartIndex, node.EndIndex - node.StartIndex, $"</{expected}>"));
            }
            else if (node.IsMissing)
            {
                string token = node.Type;
                Report(line, "Thiếu " + token, $"Bộ phân tích {name} cần thêm “{token}” ở cột {node.StartPosition.Column + 1}.",
                    $"Kiểm tra vị trí của “{token}” và câu lệnh phía trước.");
                if (token is ";" or ")" or "]" or "}" or ":" or ",") edits.Add((node.StartIndex, 0, token));
            }
            else if (node.IsError)
            {
                string near = source.Substring(node.StartIndex, Math.Min(42, node.EndIndex - node.StartIndex)).Replace('\n',' ').Trim();
                string why = near is "=" or "= ;" ? "Phép gán thiếu giá trị hoặc sai vị trí."
                    : $"Cú pháp {name} chưa hoàn chỉnh gần “{near}”.";
                Report(line, "Lỗi cú pháp", why, $"Kiểm tra từ cột {node.StartPosition.Column + 1}, kể cả câu lệnh ngay trước đó.");
                if (grammar == "json" && node.Text == "," && source[node.EndIndex..].TrimStart().FirstOrDefault() is '}' or ']')
                    edits.Add((node.StartIndex, 1, ""));
            }
            if (node.Type is "comment" or "line_comment" or "block_comment" or "string_literal" or "string"
                or "character_literal" or "verbatim_string_literal" or "raw_string_literal" or "interpolated_string_expression")
            {
                for (int i = node.StartIndex; i < node.EndIndex; i++)
                    if (mask[i] != '\n') mask[i] = node.Type.Contains("comment") ? ' ' : 'x';
                continue;
            }
            foreach (var child in node.Children.Reverse()) pending.Push(child);
        }
        string clean = new(mask);
        var lines = clean.Split('\n');
        // Chỉ áp dụng bản vá biên tự động cho vòng lặp nhận cặp tham số mảng và số phần tử.
        bool HasArrayCount(int pos, string array, string count)
        {
            int first = Math.Max(0, pos - 1200);
            string prefix = clean[first..pos];
            return Regex.IsMatch(prefix, @"\b" + Regex.Escape(array) + @"\s*\[\s*\]\s*,\s*(?:int|size_t|long)\s+" +
                Regex.Escape(count) + @"\s*\)\s*\{[^}]*$", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(150));
        }
        int offset = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            string row = lines[i].TrimEnd();
            int start = offset;
            offset += lines[i].Length + 1;
            if (row.Length == 0) continue;
            int line = i + 1;
            Match Find(string pattern) => Regex.Match(row, pattern, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(150));
            if (tree.RootNode.HasError && grammar is ("c" or "cpp" or "java"))
            {
                if (Find(@"^\s*(?:[Cc]onsole\.Write(?:Line)?\s*\(.*\)|(?:int|double|float|decimal|string|bool|var|long)\s+\w+\s*=[^;{}]*[\w\)\]])$").Success
                    && !edits.Any(x => x.Start == start + row.Length))
                {
                    Report(line, "Có thể thiếu ;", "Lệnh có dấu hiệu chưa kết thúc.", "Kiểm tra dấu ; ở cuối dòng.");
                    edits.Add((start + row.Length, 0, ";"));
                }
            }
            if (grammar == "python" && tree.RootNode.HasError)
            {
                if (Find(@"^\s*(?:if|elif|else|for|while|def|class|try|except|finally|with)\b[^:#]*[\w\)\]]$").Success
                    && i+1 < lines.Length && lines[i+1].TakeWhile(char.IsWhiteSpace).Count() > row.TakeWhile(char.IsWhiteSpace).Count())
                {
                    Report(line, "Thiếu dấu hai chấm", "Dòng tiếp theo mở một khối thụt lề.", "Thêm : ở cuối dòng này.");
                    edits.Add((start + row.Length, 0, ":"));
                }
            }
            if (grammar is "cpp" or "c" or "java" or "javascript" or "typescript")
            {
                var loop = Find(@"\bfor\s*\(\s*(?:(?:int|long|size_t|var|let)\s+)?(\w+)\s*=\s*0\s*;\s*\1\s*(<=)\s*(\w+(?:\.[Ll]ength)?)\s*;");
                if (loop.Success)
                {
                    string counter = loop.Groups[1].Value, bound = loop.Groups[3].Value;
                    string near = clean.Substring(start, Math.Min(600, clean.Length-start));
                    var access = Regex.Match(near, @"\b(\w+)\s*\[\s*"+Regex.Escape(counter)+@"\s*\]");
                    if (access.Success)
                    {
                        Report(line, "Nguy cơ vượt mảng", $"Nếu {bound} là số phần tử, chỉ số {bound} nằm ngoài mảng.", $"Khi đó dùng {counter} < {bound}.");
                        if (bound == access.Groups[1].Value+".length" || bound == access.Groups[1].Value+".Length" ||
                            (grammar is "c" or "cpp" && HasArrayCount(start + loop.Index, access.Groups[1].Value, bound)))
                            edits.Add((start + loop.Groups[2].Index, 2, "<"));
                    }
                }
                if (tree.RootNode.HasError && Find(@"\bfor\s*\(.*;\s*$").Success && i+1 < lines.Length
                    && Regex.IsMatch(lines[i+1], @"^\s*(if|for|while|\{)"))
                    Report(line, "Vòng for chưa đủ", "Chưa thấy phần cập nhật và dấu ) trước thân vòng lặp.", "Bổ sung bước cập nhật chỉ số và đóng ngoặc trước thân vòng lặp.");
                if (tree.RootNode.HasError && Find(@"\bif\s*\([^)]*(?:>|<|==|!=)\s*$").Success)
                    Report(line, "Điều kiện chưa đủ", "Thiếu vế so sánh hoặc dấu đóng ngoặc.", "Bổ sung biểu thức còn thiếu và đóng dấu ).");
                if (grammar is "cpp" or "c")
                {
                    var max = Find(@"\b(?:int|float|double|long)\s+(max|maximum|maxVal|largest)\s*=\s*(0)\s*;");
                    if (max.Success)
                    {
                        int pos = start + max.Index;
                        string body = clean.Substring(pos, Math.Min(clean.Length - pos, 1400));
                        string best = Regex.Escape(max.Groups[1].Value);
                        var read = Regex.Match(body, @"\b(\w+)\s*\[\s*(\w+)\s*\]\s*>\s*" + best + @"\b");
                        if (read.Success)
                        {
                            string arr = read.Groups[1].Value, idx = read.Groups[2].Value;
                            Report(line, "Kiểm tra giá trị lớn nhất", "Khởi tạo bằng 0 có thể cho kết quả sai khi mảng toàn số âm.",
                                "Kiểm tra mảng không rỗng rồi khởi tạo từ phần tử đầu tiên.");
                            var range = Regex.Match(body, @"\b" + Regex.Escape(idx) + @"\s*<=?\s*(\w+)\s*;");
                            if (range.Success && HasArrayCount(pos, arr, range.Groups[1].Value) &&
                                Regex.IsMatch(body, best + @"\s*=\s*" + Regex.Escape(arr) + @"\s*\[\s*" + Regex.Escape(idx) + @"\s*\]"))
                                edits.Add((start + max.Groups[2].Index, 1, $"{range.Groups[1].Value} > 0 ? {arr}[0] : 0"));
                        }
                    }
                    if (tree.RootNode.HasError && Find(@"\[\s*\d*\s*\]\s*=\s*\{[^}]*,\s*$").Success &&
                        i+1 < lines.Length && Regex.IsMatch(lines[i+1], @"^\s*(?:std::)?(?:cout\b|printf\b|return\b)"))
                        Report(line, "Mảng chưa hoàn chỉnh", "Danh sách phần tử chưa kết thúc trước câu lệnh kế tiếp.", "Kiểm tra phần tử bị thiếu, đóng bằng }; và đối chiếu số phần tử truyền vào hàm.");
                }
            }
        }
        if (tree.RootNode.HasError && findings.Count == 0)
            Report(1, "Lỗi cú pháp", "Có vùng mã chưa phân tích được.", "Kiểm tra ngôn ngữ và tính đầy đủ của đoạn mã.");
        string proposed = "";
        if (tree.RootNode.HasError && grammar is ("python" or "javascript" or "typescript") &&
             lines.Count(l=>!string.IsNullOrWhiteSpace(l)) == 1 && clean.Count(c=>c=='(')-clean.Count(c=>c==')')==1)
        {
            edits.Add((clean.TrimEnd().Length,0,")"));
            Report(1, "Thiếu ngoặc đóng", "Số ngoặc tròn chưa cân bằng.", "Kiểm tra dấu ) ở cuối lời gọi.");
        }
        // Không chép lại mã gốc thành 'đã sửa'. Chỉ hiển thị bản vá cục bộ qua được bước phân tích lại.
        if (edits.Count is > 0 and <= 100)
        {
            var candidate = new StringBuilder(source);
            foreach (var (pos,len,value) in edits.Distinct().OrderByDescending(x=>x.Start))
                candidate.Remove(pos,len).Insert(pos,value);
            using var verify = parser.Parse(candidate.ToString());
            if (verify is not null && !verify.RootNode.HasError && candidate.ToString() != source)
                proposed = candidate.ToString();
        }
        if (more) findings.Add(new(0, "Đã giới hạn hiển thị", "Còn các vấn đề khác trong đoạn mã.", "Kiểm tra lại sau khi sửa các vấn đề đã liệt kê."));
        return new(name, "Cục bộ", proposed, findings.OrderBy(x=>x.LineNumber).ToList());
    }
}
