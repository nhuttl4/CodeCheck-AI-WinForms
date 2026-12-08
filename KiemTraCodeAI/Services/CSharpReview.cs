using System.Globalization;
using System.Text.RegularExpressions;
using KiemTraCodeAI.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace KiemTraCodeAI.Services;

// Roslyn chỉ đọc văn bản và cây cú pháp. Không chạy mã của người dùng.
internal static class CSharpReview
{
    private sealed record Edit(int Start, int Length, string Replacement);
    private static readonly CSharpParseOptions Options = new(LanguageVersion.CSharp12);
    private static readonly TimeSpan MaxTime = TimeSpan.FromMilliseconds(250);

    private static readonly Lazy<MetadataReference[]> References = new(() =>
    {
        var assemblies = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "System.Private.CoreLib.dll", "System.Console.dll", "System.Runtime.dll",
            "System.Collections.dll", "System.Linq.dll", "System.Runtime.Extensions.dll",
            "System.Threading.Tasks.dll", "netstandard.dll"
        };
        string paths = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? "";
        return paths.Split(Path.PathSeparator).Where(p=>assemblies.Contains(Path.GetFileName(p)))
            .Distinct().Select(p=>(MetadataReference)MetadataReference.CreateFromFile(p)).ToArray();
    });

    public static Review Analyze(string original)
    {
        var issues = new List<CodeError>();
        var syntax = CSharpSyntaxTree.ParseText(original, Options);
        var source = syntax.GetText();
        void Note(int pos, string title, string reason, string fix)
        {
            int row = source.Lines.GetLineFromPosition(Math.Clamp(pos, 0, original.Length)).LineNumber + 1;
            if (issues.Count < 100 && !issues.Any(x => x.LineNumber == row && x.Message == title))
                issues.Add(new CodeError(row, title, reason, fix));
        }

        string code = original;
        var edits = new List<Edit>();
        // Chỉ xét các thành phần mã, bỏ qua chuỗi và chú thích.
        var masked = original.Select(c => c == '\n' ? '\n' : ' ').ToArray();
        foreach (var token in SyntaxFactory.ParseTokens(original, options: Options))
        {
            if (token.IsKind(SyntaxKind.StringLiteralToken) || token.IsKind(SyntaxKind.CharacterLiteralToken)
                || token.Kind().ToString().Contains("String",StringComparison.Ordinal)) continue;
            original.AsSpan(token.SpanStart, token.Span.Length).CopyTo(masked.AsSpan(token.SpanStart));
        }
        string clean = new(masked);
        void Change(Group g, string value, string title, string why, string suggestion)
        {
            if (!g.Success || g.Value.Trim() == value.Trim() || edits.Count >= 100) return;
            edits.Add(new(g.Index, g.Length, value));
            Note(g.Index, title, why, suggestion);
        }
        foreach (Match m in Regex.Matches(clean, @"(?<![\w.])(console)(?=\s*\.\s*(?:Write|Read)(?:Line)?\s*\()", RegexOptions.None, MaxTime))
            if (!Regex.IsMatch(clean, @"\b(?:var|class|object|[A-Z]\w*)\s+console\b", RegexOptions.None, MaxTime))
                Change(m.Groups[1],"Console","Sai chữ hoa","Lớp Console trong .NET bắt đầu bằng chữ hoa.","Đổi console thành Console.");
        foreach (Match m in Regex.Matches(clean, @"\bif\s*\(\s*\w+\s*(=)\s*-?\d+\s*\)",RegexOptions.None,MaxTime))
            Change(m.Groups[1],"==","Gán trong điều kiện","Phép gán số không cho giá trị bool.","Dùng == nếu muốn so sánh.");

        // Sửa từng vị trí khi nhận diện đủ mẫu thử ước của một hàm kiểm tra số nguyên tố.
        // Giữ nguyên tên hàm, tham số, chú thích và những hàm khác trong tệp.
        var primePattern = new Regex(
            @"\bbool\s+(?:IsPrime(?:Number)?|(?:La|KiemTra|Check)(?:So)?NguyenTo|SoNguyenTo)\s*\(\s*int\s+(?<n>\w+)\s*\)\s*\{\s*" +
            @"if\s*\(\s*\k<n>\s*<\s*2\s*\)\s*\{?\s*return(?<guard>[ \t]*(?:(?:true|false)\s*)?;?)\s*\}?\s*" +
            @"for\s*\(\s*int\s+(?<i>\w+)\s*=\s*2\s*;\s*\k<i>\s*<=\s*\k<n>\s*/(?<tail>[ \t]*(?:(?:\k<i>|2)\s*;\s*(?:\k<i>\+\+|\+\+\k<i>)\s*\))?)\s*\{?\s*" +
            @"if\s*\(\s*\k<n>\s*%\s*\k<i>\s*==\s*0\s*\)\s*\{?\s*return\s+(?<factor>true|false)\s*;\s*\}?\s*\}?\s*" +
            @"return\s+(?<end>true|false)\s*;", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MaxTime);
        foreach (Match m in primePattern.Matches(clean))
        {
            var g = m.Groups;
            string i = g["i"].Value;
            if (!g["guard"].Value.Contains("false",StringComparison.Ordinal) || !g["guard"].Value.Contains(';'))
                Change(g["guard"]," false;","Điều kiện dưới 2","Số nhỏ hơn 2 không phải số nguyên tố.","Trả về false và kết thúc lệnh bằng dấu ;.");
            if (!g["tail"].Value.Contains(')'))
                Change(g["tail"],$" {i}; {i}++)","Vòng for thiếu phần cuối","Thiếu số chia, bước tăng và dấu đóng ngoặc.",
                    $"Dùng {i} <= {g["n"].Value} / {i}; {i}++) để thử ước tới căn bậc hai.");
            Change(g["factor"],"false","Sai kết quả khi có ước","Số có ước khác 1 và chính nó là hợp số.","Trả về false khi chia hết.");
            Change(g["end"],"true","Sai kết quả sau vòng lặp","Không tìm thấy ước nào và số đã lớn hơn 1.","Trả về true sau khi thử hết các ước.");
        }

        foreach (Match m in Regex.Matches(clean, @"\bfor\s*\(\s*(?:int|var)\s+(?<i>\w+)\s*=\s*0\s*;\s*\k<i>\s*(?<op><=)\s*(?<arr>\w+)\.Length\s*;", RegexOptions.None, MaxTime))
        {
            string tail = clean.Substring(m.Index, Math.Min(800, clean.Length - m.Index));
            if (Regex.IsMatch(tail, @"\b"+Regex.Escape(m.Groups["arr"].Value)+@"\s*\[\s*"+Regex.Escape(m.Groups["i"].Value)+@"\s*\]", RegexOptions.None, MaxTime))
                Change(m.Groups["op"],"<","Nguy cơ vượt mảng","Chỉ số cuối cùng là Length - 1.","Đổi <= thành < khi duyệt toàn bộ mảng.");
        }

        // Không xóa chú thích nếu chúng nằm giữa các thành phần cần sửa.
        foreach (var edit in edits.OrderByDescending(x=>x.Start))
        {
            var before = original.Substring(edit.Start, edit.Length);
            if (before.Contains("/*") || before.Contains("//")) continue;
            code = code.Remove(edit.Start,edit.Length).Insert(edit.Start,edit.Replacement);
        }

        // Roslyn xác định dấu câu bị thiếu, kể cả nhiều dấu đóng ở cùng một vị trí.
        for (int pass = 0; pass < 4; pass++)
        {
            var current = CSharpSyntaxTree.ParseText(code, Options);
            var diagnostics = SyntaxErrors(current);
            if (diagnostics.Length == 0) break;
            var fixes = current.GetRoot().DescendantTokens().Where(t => t.IsMissing)
                .Where(t => t.Kind() is SyntaxKind.SemicolonToken or SyntaxKind.CloseParenToken or
                    SyntaxKind.CloseBracketToken or SyntaxKind.CloseBraceToken)
                .Select(t => new Edit(t.IsKind(SyntaxKind.SemicolonToken) ? t.GetPreviousToken().Span.End : t.SpanStart,
                    0, SyntaxFacts.GetText(t.Kind()))).Take(100).ToList();
            // Roslyn có thể yêu cầu dấu phẩy khi hai lệnh khai báo thiếu dấu ; bị đọc liền nhau.
            foreach (var d in diagnostics.Where(d => d.Id is "CS1003" or "CS1002"))
            {
                int pos = d.Location.SourceSpan.Start;
                var row = current.GetText().Lines.GetLineFromPosition(pos);
                string line = row.ToString().TrimEnd();
                if (line.Length == 0 || pos < row.Start + line.Length || line.EndsWith(';')) continue;
                if (Regex.IsMatch(line, @"^\s*(?:(?:int|long|float|bool|double|decimal|string|var)\s+\w+\s*=|return\b|Console\.(?:Write|Read)).*[\w""')\]]$", RegexOptions.None, MaxTime)
                    && !fixes.Any(e => e.Start == row.Start + line.Length && e.Replacement == ";"))
                    fixes.Add(new(row.Start + line.Length,0,";"));
            }
            if (fixes.Count == 0) break;
            string candidate = code;
            foreach (var group in fixes.GroupBy(x=>x.Start).OrderByDescending(x=>x.Key))
                candidate = candidate.Insert(group.Key, string.Concat(group.Select(x=>x.Replacement)));
            if (SyntaxErrors(CSharpSyntaxTree.ParseText(candidate,Options)).Length >= diagnostics.Length) break;
            foreach (var f in fixes)
            {
                int line = current.GetText().Lines.GetLineFromPosition(f.Start).LineNumber;
                Note(source.Lines[Math.Min(line,source.Lines.Count-1)].Start,"Thiếu "+f.Replacement,
                    "Câu lệnh hoặc khối lệnh chưa kết thúc.", $"Thêm dấu {f.Replacement} ở vị trí còn thiếu.");
            }
            code = candidate;
        }
        var final = CSharpSyntaxTree.ParseText(code, Options);
        var remaining = SyntaxErrors(final);
        foreach (var d in remaining.Take(30))
        {
            var pos = d.Location.GetLineSpan().StartLinePosition;
            string detail = d.Id switch
            {
                "CS1525" => "Thiếu hoặc sai biểu thức.",
                "CS1002" => "Thiếu dấu ; ở cuối lệnh.",
                "CS1026" => "Thiếu dấu đóng ngoặc tròn.",
                "CS1513" => "Thiếu dấu đóng khối lệnh.",
                "CS1001" => "Thiếu tên của biến hoặc thành phần khai báo.",
                "CS1003" => "Cú pháp chưa hoàn chỉnh.",
                _ => d.GetMessage(CultureInfo.InvariantCulture)
            };
            Note(source.Lines[Math.Min(pos.Line, source.Lines.Count-1)].Start,"C# · "+d.Id,detail,
                $"Kiểm tra cột {pos.Character+1} và câu lệnh trước đó.");
        }
        // Chỉ xét lỗi có thể xác định trong một tệp. Không nạp dự án hoặc chạy bộ sinh mã từ bên ngoài.
        bool unresolved = remaining.Length != 0;
        if (remaining.Length == 0 && References.Value.Length > 0)
        {
            var compilation = CSharpCompilation.Create("CodeCheckInput", [final], References.Value,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, concurrentBuild: false));
            var conversions = new List<Edit>();
            foreach (var d in compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error &&
                         d.Location.SourceTree == final && d.Id is ("CS0029" or "CS0266" or "CS0019" or "CS0161" or
                         "CS0126" or "CS0136" or "CS0128" or "CS0165" or "CS0020" or "CS0103")).Take(40))
            {
                var range = d.Location.SourceSpan;
                var node = final.GetRoot().FindNode(range, getInnermostNodeForTie:true);
                var line = d.Location.GetLineSpan().StartLinePosition.Line;
                int at = source.Lines[Math.Min(line,source.Lines.Count-1)].Start;
                if (d.Id == "CS0103" && (node.ToString() is "Console" or "Math" or "Array" or "Task" or "Environment" or "DateTime"
                    || !final.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Any())) continue;
                if (d.Id == "CS0029" && node is LiteralExpressionSyntax literal && literal.Token.Value is string value
                    && literal.Parent is EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax decl } }
                    && decl.Type.ToString() == "int" && Regex.IsMatch(value, @"^-?(?:0|[1-9][0-9]*)$") &&
                    int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                {
                    conversions.Add(new(range.Start,range.Length,value));
                    Note(at,"C# · CS0029","Biến int được gán một chuỗi chữ số.","Bỏ dấu nháy nếu muốn gán số nguyên.");
                    continue;
                }
                var info = d.Id switch
                {
                    "CS0029" or "CS0266" => ("Kiểu dữ liệu không tương thích.", "Đổi giá trị hoặc chuyển kiểu phù hợp trước khi gán."),
                    "CS0019" => ("Toán tử không phù hợp với hai toán hạng.", "Kiểm tra kiểu hai vế của phép tính."),
                    "CS0161" or "CS0126" => ("Hàm cần trả về một giá trị.", "Bổ sung return đúng kiểu cho các nhánh còn thiếu."),
                    "CS0136" or "CS0128" => ("Tên biến bị trùng trong phạm vi hiện tại.", "Đổi tên hoặc bỏ khai báo trùng."),
                    "CS0165" => ("Biến được sử dụng khi chưa gán giá trị.", "Gán giá trị trước khi đọc biến."),
                    "CS0020" => ("Phép chia có mẫu số bằng 0.", "Kiểm tra mẫu số trước phép chia."),
                    _ => ("Tên chưa được định nghĩa trong tệp.", "Kiểm tra chính tả, khai báo hoặc phần mã ở tệp khác.")
                };
                Note(at, "C# · " + d.Id, info.Item1, info.Item2);
                unresolved = true;
            }
            if (conversions.Count > 0)
            {
                var next = code;
                foreach (var e in conversions.OrderByDescending(e=>e.Start)) next = next.Remove(e.Start,e.Length).Insert(e.Start,e.Replacement);
                if (SyntaxErrors(CSharpSyntaxTree.ParseText(next,Options)).Length == 0) code = next;
                else unresolved = true;
            }
        }
        string proposal = code == original ? "" : code;
        return new Review("C#", "Cục bộ", proposal, issues.OrderBy(i=>i.LineNumber).ToArray(),
            Partial: proposal.Length != 0 && unresolved);
    }
    private static Diagnostic[] SyntaxErrors(SyntaxTree tree) =>
        tree.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).Take(120).ToArray();
}
