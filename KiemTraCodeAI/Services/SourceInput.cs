using System.Text;
using System.Text.RegularExpressions;

namespace KiemTraCodeAI.Services;

internal static class SourceInput
{
    public static string ReadFile(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        if (stream.Length > 4L * AIService.MaxLength + 4)
            throw new ArgumentException("Tệp quá lớn. Hãy kiểm tra từng phần tối đa 100.000 ký tự.");
        var bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new IOException("Tệp đang thay đổi.");
        ReadOnlySpan<byte> data = bytes;
        Encoding encoding = new UTF8Encoding(false, true);
        int skip = 0;
        if (data.StartsWith(new byte[]{255,254,0,0})) { encoding = new UTF32Encoding(false,true,true); skip = 4; }
        else if (data.StartsWith(new byte[]{0,0,254,255})) { encoding = new UTF32Encoding(true,true,true); skip = 4; }
        else if (data.StartsWith(new byte[]{255,254})) { encoding = new UnicodeEncoding(false,true,true); skip = 2; }
        else if (data.StartsWith(new byte[]{254,255})) { encoding = new UnicodeEncoding(true,true,true); skip = 2; }
        else if (data.StartsWith(new byte[]{239,187,191})) skip = 3;
        string text = encoding.GetString(data[skip..]);
        if (text.Any(c => char.IsControl(c) && c is not ('\t' or '\r' or '\n' or '\f')))
            throw new ArgumentException("Tệp có dữ liệu nhị phân. Chọn tệp mã nguồn dạng văn bản.");
        AIService.Validate(text);
        return text;
    }

    // Thay toàn bộ nội dung thì không giữ tên tệp và lựa chọn ngôn ngữ của đoạn mã trước.
    public static string Detect(string file, string source)
    {
        string initial = Languages.Resolve(Languages.Auto, file, source);
        string signature = Signature(source);
        if (signature.Length == 0) return initial;
        if (initial == "C++" && signature == "C") return initial;
        if (initial is "TypeScript" or "TSX" && signature == "JavaScript") return initial;
        return signature;
    }

    public static string ResolveForCheck(string choice, string file, string source)
    {
        if (string.IsNullOrWhiteSpace(choice) || choice == Languages.Auto) return Detect(file, source);
        string selected = Languages.Resolve(choice, file, source);
        string strong = Signature(source);
        // Ưu tiên dấu hiệu rõ ràng trong mã khi lựa chọn cũ sai ngôn ngữ.
        if (strong != "" && strong != selected && Languages.Local.ContainsKey(selected) &&
            !(selected is "TypeScript" or "TSX" && strong == "JavaScript") &&
            !(selected == "C++" && strong == "C")) return strong;
        return selected;
    }

    private static string Signature(string source)
    {
        string sample = source[..Math.Min(12000, source.Length)].TrimStart('\uFEFF');
        // Bỏ qua dấu hiệu ngôn ngữ trong chú thích.
        sample = Regex.Replace(sample, @"/\*[\s\S]*?\*/|(?m:^[ \t]*//[^\n]*)", " ",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(150));
        bool Has(string pattern) => Regex.IsMatch(sample, pattern,
            RegexOptions.Multiline | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(150));
        if (Has(@"^[ \t]*(?:global\s+)?using\s+System(?:\.\w+)*\s*;|^[ \t]*(?:public\s+|private\s+)?static\s+(?:void|int)\s+Main\s*\(|^[ \t]*Console\.(?:Write|Read)(?:Line)?\s*\(")) return "C#";
        if (Has(@"^[ \t]*#\s*include\s*[<""](?:iostream|bits/|vector[>""]|algorithm|cstdio)|^[ \t]*using\s+namespace\s+std\s*;|^[ \t]*(?:std::)?(?:cout\s*<<|cin\s*>>)")) return "C++";
        if (Has(@"^[ \t]*#\s*include\s*[<""](?:stdio|stdlib|string)\.h")) return "C";
        if (Has(@"^[ \t]*(?:import\s+java\.|public\s+static\s+void\s+main\s*\(\s*String|System\.out\.print)")) return "Java";
        if (Has(@"^#!.*\bpython|^[ \t]*(?:async\s+)?def\s+\w+\s*\([^\n]*\)\s*:|^[ \t]*if\s+__name__\s*==")) return "Python";
        if (Has(@"^[ \t]*<\?php\b")) return "PHP";
        if (Has(@"^[ \t]*package\s+main\s*$|^[ \t]*func\s+main\s*\(")) return "Go";
        if (Has(@"^[ \t]*(?:pub\s+)?fn\s+main\s*\(")) return "Rust";
        if (Has(@"^[ \t]*(?:let|const)\s+\w+\s*:\s*(?:number|string|boolean)\b")) return "TypeScript";
        if (Has(@"^[ \t]*console\.(?:log|warn|error)\s*\(")) return "JavaScript";
        return "";
    }
}
