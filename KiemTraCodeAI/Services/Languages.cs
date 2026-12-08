using System.Text.RegularExpressions;

namespace KiemTraCodeAI.Services;

internal static class Languages
{
    public const string Auto = "Tự nhận diện";
    public const string Unknown = "Chưa xác định";

    // Chỉ truyền mã bộ phân tích trong danh sách cho thư viện native.
    public static readonly Dictionary<string, string> Local = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C++"]="cpp", ["C"]="c", ["C#"]="c-sharp", ["Python"]="python", ["Java"]="java",
        ["JavaScript"]="javascript", ["TypeScript"]="typescript", ["TSX"]="tsx", ["PHP"]="php",
        ["Go"]="go", ["Rust"]="rust", ["Ruby"]="ruby", ["Bash"]="bash", ["HTML"]="html",
        ["CSS"]="css", ["JSON"]="json", ["Scala"]="scala", ["Julia"]="julia", ["OCaml"]="ocaml",
        ["Haskell"]="haskell", ["Agda"]="agda", ["Verilog"]="verilog", ["QL"]="ql",
        ["Razor"]="razor", ["Swift"]="swift", ["TOML"]="toml"
    };
    public static readonly Dictionary<string,string> Extension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".c"]="C", [".h"]="C", [".cpp"]="C++", [".cc"]="C++", [".hpp"]="C++", [".cxx"]="C++",
        [".hxx"]="C++", [".cs"]="C#", [".csx"]="C#", [".py"]="Python", [".pyw"]="Python",
        [".java"]="Java", [".js"]="JavaScript", [".jsx"]="JavaScript", [".mjs"]="JavaScript", [".cjs"]="JavaScript",
        [".ts"]="TypeScript", [".tsx"]="TSX", [".php"]="PHP", [".go"]="Go", [".rs"]="Rust",
        [".rb"]="Ruby", [".sh"]="Bash", [".bash"]="Bash", [".htm"]="HTML", [".html"]="HTML",
        [".css"]="CSS", [".json"]="JSON", [".scala"]="Scala", [".jl"]="Julia", [".ml"]="OCaml",
        [".hs"]="Haskell", [".agda"]="Agda", [".v"]="Verilog", [".sv"]="Verilog", [".ql"]="QL",
        [".cshtml"]="Razor", [".razor"]="Razor", [".swift"]="Swift", [".toml"]="TOML",
        [".kt"]="Kotlin", [".kts"]="Kotlin", [".sql"]="SQL", [".dart"]="Dart", [".lua"]="Lua",
        [".r"]="R", [".m"]="MATLAB / Objective-C", [".ps1"]="PowerShell", [".vb"]="Visual Basic",
        [".fs"]="F#", [".pas"]="Pascal", [".asm"]="Assembly", [".pl"]="Perl", [".ex"]="Elixir",
        [".zig"]="Zig", [".groovy"]="Groovy", [".yaml"]="YAML", [".yml"]="YAML", [".xml"]="XML"
    };

    public static string Resolve(string selected, string file, string source)
    {
        if (!string.IsNullOrWhiteSpace(selected) && selected.Trim() != Auto)
        {
            string name = selected.Trim();
            if (Extension.TryGetValue("." + name.TrimStart('.'), out var byShortName)) return byShortName;
            return Local.Keys.FirstOrDefault(x => x.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name;
        }
        string ext = Path.GetExtension(file);
        if (ext == ".C") return "C++";
        if (Extension.TryGetValue(ext, out string? language)) return language;
        string code = source[..Math.Min(6000, source.Length)].TrimStart();
        code = Regex.Replace(code, @"/\*[\s\S]*?\*/|(?m:^[ \t]*//[^\n]*)", " ",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(150));
        bool Has(string regex) => Regex.IsMatch(code, regex, RegexOptions.Multiline | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(200));
        if (Has(@"#\s*include\s*[<""](?:iostream|bits/|vector|string>|algorithm|cstdio)|\b(std::|using\s+namespace\s+std|cout\s*<<|cin\s*>>)")) return "C++";
        if (Has(@"\busing\s+System\b|\b[Cc]onsole\.(Write|Read)|\bnamespace\s+\w+\s*;|static\s+void\s+Main\b")) return "C#";
        if (Has(@"\bSystem\.out\.|\bimport\s+java\.|\bpublic\s+(?:static\s+void\s+main|class\s+)")) return "Java";
        if (Has(@"#\s*include|\b(printf|scanf|puts|int\s+main)\s*\(")) return "C";
        if (Has(@"<\?php\b")) return "PHP";
        if (Has(@"^\s*(?:<![Dd][Oo][Cc][Tt][Yy][Pp][Ee]|<html|<div|<body|<h[1-6]|<script)\b")) return "HTML";
        if (Has(@"^\s*(?:async\s+)?def\s+\w+.*:\s*$|^\s*(?:from\s+\w+\s+import|import\s+\w+\s*$|print\s*\(|if\s+__name__|for\s+\w+\s+in\s+|def\s+\w+\s*\()|^#!.*python")) return "Python";
        if (Has(@"\bfn\s+\w+\s*\(|println!\(|\blet\s+mut\b")) return "Rust";
        if (Has(@"^\s*package\s+main\b|\bfunc\s+main\s*\(|\bfmt\.Print")) return "Go";
        if (Has(@"^\s*(interface|type)\s+\w+|\b(?:let|const|var)\s+\w+\s*:\s*\w+")) return "TypeScript";
        if (Has(@"\bconsole\.(?:log|warn|error)\s*\(|\b(?:const|let|var|function)\s+\w+|=>\s*\{")) return "JavaScript";
        if (Has(@"^#!.*\b(bash|sh)\b|^\s*echo\s+")) return "Bash";
        if (Has(@"^\s*(?:puts\s|require\s+['""]|def\s+\w+\s*$)")) return "Ruby";
        if (Has(@"^\s*\{\s*""|^\s*\[\s*[\d{""\]]")) return "JSON";
        if (Has(@"(?i)^\s*(SELECT|INSERT\s+INTO|UPDATE|CREATE\s+TABLE|DELETE\s+FROM)\b")) return "SQL";
        if (Has(@"^\s*fun\s+main\(")) return "Kotlin";
        return Unknown;
    }
}
