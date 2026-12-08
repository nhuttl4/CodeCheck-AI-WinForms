using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using KiemTraCodeAI.Models;
using KiemTraCodeAI.Services;

int passed = 0, failed = 0;
void Check(bool ok, string title)
{
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {title}");
    if (ok) passed++; else failed++;
}
bool Throws<T>(Action run) where T : Exception
{
    try { run(); return false; } catch (T) { return true; }
}
using var testDir = new ScratchDirectory();
var app = new DemoApp(testDir.Path);
var auth = app.Auth;
const string pass = "Tester@8";
string Register(string user = "Tester1", string email = "abc@example.org", string phone = "0912345678",
    string password = pass, string? confirm = null) => auth.Register(user, email, phone, password, confirm ?? password);

Check(app.Session.CurrentUser == null, "No active account");
Check(Throws<InvalidOperationException>(() => app.History.ListMine()),"Anonymous history blocked");
foreach (string n in new[] {"1","Abcd1","abc123","Abcdef","ABCD_1","Ab2 ef","A12345678901234567890"})
    Check(Register(user:n).Length > 0,"Reject invalid username / "+n);
foreach (string p in new[] {"1","Abcd1!","Abcdefg!","12345678!","Abc12345","Abc1234 ",new string('z',127)+"8!"})
    Check(Register(password:p).Length > 0, "Reject invalid password, length "+p.Length);
Check(Register(confirm:"mismatch")!="", "Confirm password");
foreach(string e in new[]{"","a@b","abc","a..b@test.com","<a@abc.org>"})
    Check(Register(email:e).Length>0,"Reject invalid email / "+e);
foreach(string t in new[]{"","09012","abcdefghij","09123456789","1234567890"})
    Check(Register(phone:t).Length>0,"Reject invalid phone / "+t);
Check(Register()=="","Register");
Check(Register("TESTER1","abc1@example.org","0900000002")!="","Duplicate username");
Check(Register("Tester2","ABC@example.org","0900000002")!="","Duplicate email");
Check(Register("Tester2","abc1@example.org","+84912345678")!="","Duplicate phone");
Check(Register("TestA1","abc1@example.org","0900000002")=="","Minimum username and password");
Check(Register("A1234567890123456789","abc2@example.org","0900000003",new string('a',126)+"1!")=="","Maximum username and password");
Check(!auth.Login("Tester1","Wrong!123"),"Wrong password");
foreach (string s in new[]{"Tester1","tEsTer1","ABC@example.org","0912345678","+84 912 345 678"})
{
    Check(auth.Login(s,pass) && app.Session.CurrentUser?.Username=="Tester1","Login alias "+s);
    app.Logout();
}
Check(auth.Login("CodeCheck1","Demo@123") && app.History.ListMine().Count==0, "No sample code or history");
Check(Throws<ArgumentException>(()=>AIService.Analyze("   ","C++")), "Blank code");
Check(Throws<ArgumentException>(()=>AIService.Analyze(new string('x',100001),"Python")), "Input limit");
Check(Throws<ArgumentException>(()=>AIService.Analyze("binary\0data","Java")),"Binary rejected");

const string primeSource = """
using System;

class Program
{
    static bool LaNguyenTo(int n)
    {
        if (n < 2) return
        for (int i = 2; i <= n /
        {
            if (n % i == 0)
                return true;
        }
        return false;
    }
    static void Main()
    {
        foreach (int n in new int[] {-10, 0, 1, 2, 3, 4, 9, 17, 25, 97, 2147483647})
            Console.WriteLine($"{n} {LaNguyenTo(n)}");
    }
}
""";
var primeResult = AIService.Analyze(primeSource,"C#");
Check(primeResult.FixedCode.Contains("if (n < 2) return false;") && primeResult.FixedCode.Contains("n / i; i++)"),"Repair incomplete prime test");
Check(primeResult.FixedCode.Contains("return false;\n        }\n        return true;"),"Correct both inverted boolean results");
Check(!primeResult.Partial && primeResult.FixedCode.Contains("static void Main()"),"Keep original caller and repair entire code");
Check(primeResult.Errors.Select(e=>e.LineNumber).Order().SequenceEqual(new[]{7,8,11,13}),"Report original lines for prime test");
if (primeResult.FixedCode.Length!=0) Check(AIService.Analyze(primeResult.FixedCode,"C#").Errors.Count==0,"Correct prime function does not change");

const string incomplete = """
#include <iostream>
using namespace std;
int timMax(int a[], int n) {
    int max = 0;
    for (int i = 0; i <= n;
        if (a[i] >
            max
    }
}
int main() {
    int a[] = {-5, -2, -9,
    cout << timMax(a, 4);  // Mong doi: -1
}
""";
Check(Languages.Resolve(Languages.Auto,"",incomplete)=="C++","Auto C++ paste");
var damaged = AIService.Analyze(incomplete, "C++");
foreach (var word in new[]{"Vòng for","Điều kiện","vượt mảng","Mảng chưa","giá trị lớn nhất"})
    Check(damaged.Errors.Any(e=>e.Message.Contains(word)), "C++ screenshot / "+word);
Check(damaged.FixedCode.Length==0, "Never invent missing data");
const string cpp = """
#include <iostream>
int timMax(int a[], int n) {
    int max = 0;
    for (int i = 0; i <= n; i++) {
        if (a[i] > max) max = a[i];
    }
    return max;
}
int main() {
    int a[] = {-5, -2, -9, -1};
    std::cout << timMax(a, 4);
}
""";
var fixedCpp = AIService.Analyze(cpp,"C++");
Check(fixedCpp.FixedCode.Contains("i < n") && fixedCpp.FixedCode.Contains("? a[0]"),"C++ negative array and loop repair");
Check(AIService.Analyze(fixedCpp.FixedCode,"C++").Errors.Count==0,"C++ corrected syntax");
foreach (var (file, lang, good, bad) in new (string,string,string,string)[] {
    ("test.cpp","C++","int main() { return 0; }","int main( {"),
    ("test.c","C","int main(void){return 0;}","int main(){ int a = ; }"),
    ("test.cs","C#","int x = 1;\nConsole.WriteLine(x);","int x = ;"),
    ("test.py","Python","def f(x):\n    return x * 2","if True\n    print(1)"),
    ("test.java","Java","class A { int x = 1; }","class A { int x = ; }"),
    ("test.js","JavaScript","const text = 'a > b';","const x = ;"),
    ("demo.ts","TypeScript","let x: number = 3;","let x: number = ;"),
    ("test.tsx","TSX","const x = <p>Test</p>;","const x = <p>bad;"),
    ("test.php","PHP","<?php echo 5;","<?php echo (1;"),
    ("test.rs","Rust","fn main() { let a = 1; }","fn main( {"),
    ("test.go","Go","package main\nfunc main() {}\n","package main\nfunc main( {"),
    ("test.rb","Ruby","puts 'Xin chào'","def broken( ;"),
    ("test.sh","Bash","echo hello","if true; then\n echo yes"),
    ("test.json","JSON","{\"a\":1}","{\"a\":1,}"),
    ("test.html","HTML","<p>Hi</p>","<div><b></x></div>"),
    ("test.css","CSS","p { color: blue; }","p { color: ;"),
    ("test.scala","Scala","object A { val x = 1 }","object A { val x = }"),
    ("test.jl","Julia","x = 1","x = (3 + "),
    ("test.ml","OCaml","let x = 1","let x ="),
    ("test.hs","Haskell","module Main where\nmain = print 1\n","main = ("),
    ("test.agda","Agda","module Main where\n","module Main where\nx = ("),
    ("test.v","Verilog","module test; endmodule","module test( ;"),
    ("test.ql","QL","select 1","select ("),
    ("test.razor","Razor","<p>Hello</p>","@{ int x = ;"),
    ("test.swift","Swift","let x = 1","let x = ("),
    ("test.toml","TOML","x = 1","x = [")
})
{
    Check(Languages.Resolve(Languages.Auto,file,"")==lang, "Detect "+lang);
    if ((lang=="Swift" || lang=="TOML") && !OperatingSystem.IsWindows()) {Console.WriteLine("SKIP native Windows-only "+lang);continue;}
    try
    {
        var review = AIService.Analyze(good,lang);
        Check(review.Supported && review.Errors.Count==0 && review.FixedCode.Length==0,"Valid "+lang);
        var broken = AIService.Analyze(bad,lang);
        Check(broken.Errors.Count>0,"Invalid "+lang);
    }
    catch(Exception ex) {Check(false,lang+" "+ex.Message);}
}
Check(AIService.Analyze("int tinh(){ /* return 1; */ int a=1; }","C++").Errors.Any(e=>e.Message.Contains("trả về")),"Missing nonvoid return");
Check(AIService.Analyze("int main(){ int a=1; }","C++").Errors.Count==0,"C++ main is special");
Check(AIService.Analyze("int f(){ return 2; }","C++").Errors.Count==0,"C++ valid return");
Check(AIService.Analyze("<div><b></x></div>","HTML").FixedCode == "<div><b></b></div>", "HTML repair");
Check(AIService.Analyze("if True\n    print('Nhựt')","Python").FixedCode.Contains("True:"),"Python colon fix");
Check(AIService.Analyze("print('chào'","Python").FixedCode=="print('chào')","Python close call");
Check(AIService.Analyze("int a=1\nconsole.WriteLine(a);","C#").FixedCode=="int a=1;\nConsole.WriteLine(a);","C# two fixes");
Check(AIService.Analyze("class Demo {void f(){ int x=1 }}","Java").FixedCode.Contains("x=1;"),"Java semicolon");
Check(AIService.Analyze("{\"x\":1,}","JSON").FixedCode=="{\"x\":1}","JSON trailing comma");
Check(AIService.Analyze("// Tiếng Việt 🎧\nint main(){ int n = 1\nreturn 0; }","C++").FixedCode.Contains("n = 1;"),"Unicode offsets");
Check(AIService.Analyze("/* console.WriteLine(4) */\nstring msg = \"console.WriteLine(1)\";","C#").Errors.Count==0,"No changes inside comments or strings");
Check(Languages.Resolve("Python","old.cs","")=="Python","Explicit language takes precedence");
Check(Languages.Resolve("","", "console.log(1)")=="JavaScript","JavaScript paste");
Check(Languages.Resolve("","", "print(1)")=="Python","Python paste");
Check(Languages.Resolve("","", "using System;")=="C#","C# paste");
Check(Languages.Resolve("","", "#include <stdio.h>")=="C","C paste");
Check(Languages.Resolve("","", "public class Demo {}")=="Java","Java paste");
Check(Languages.Resolve("","", "a := b") == Languages.Unknown, "Ambiguous paste");
var unknown=AIService.Analyze("abc","MyLanguage");
Check(!unknown.Supported && unknown.Status=="Chưa kiểm tra","No false green status");
Check(Throws<InvalidOperationException>(()=>app.History.Save("a","abc",unknown)),"Unknown not saved");
var item=app.History.Save("timMax.cpp",incomplete,damaged);
Check(app.History.GetMine(item.Id)==item,"Save analysis");
app.Config.Model="local-test:1b";
app.Logout();
Check(app.Config.Model == AiConfig.DefaultModel, "Reset session model on logout");
auth.Login("Tester1",pass);
Check(app.History.ListMine().Count==0 && !app.History.DeleteMine(item.Id) && app.History.GetMine(item.Id)==null,"History isolated");
app.Logout();
auth.Login("demo@example.com","Demo@123");
Check(app.History.DeleteMine(item.Id) && app.History.ListMine().Count==0,"Delete own history");

// Kiểm tra lại dữ liệu khi tạo phiên ứng dụng mới trên cùng một thư mục.
var restart = new DemoApp(testDir.Path);
Check(restart.Session.CurrentUser == null && restart.Config.Model == AiConfig.DefaultModel, "Clean session with default local model");
Check(restart.Auth.Login("Tester1",pass), "Persistent login by name");
restart.Logout();
Check(restart.Auth.Login("ABC@example.org",pass), "Persistent login by email");
restart.Logout();
Check(restart.Auth.Login("0912345678",pass), "Persistent login by phone");
restart.Logout();
Check(!restart.Auth.Login("Tester1","BadPass@1"),"Reject bad password after restart");
Check(restart.Auth.Register("Tester1","zzz@example.com","0990000000",pass,pass)!="", "No duplicate after relaunch");
var savedFile=Path.Combine(testDir.Path,"accounts.json");
var storedText=File.ReadAllText(savedFile);
Check(!storedText.Contains(pass) && !storedText.Contains("Demo@123") && !storedText.Contains("temporary") &&
    storedText.Contains("PasswordHash") && storedText.Contains("Salt"), "No plaintext password or API key");
Check(restart.Auth.Register("NewUser8","new@example.com","0990000000",pass,pass)=="","Save a second user");
Check(auth.Login("NewUser8",pass),"First instance reads account from another instance");
var damagedPath=Path.Combine(testDir.Path,"damaged");
Directory.CreateDirectory(damagedPath);
File.WriteAllText(Path.Combine(damagedPath,"accounts.json"),"{broken");
Check(Throws<AccountStorageException>(()=>new DemoApp(damagedPath)) &&
    File.ReadAllText(Path.Combine(damagedPath,"accounts.json"))=="{broken","Corruption does not overwrite user data");

Check(SourceInput.ResolveForCheck("C++","Mã đã dán",primeSource)=="C#","Wrong C++ selection corrected for C#");
Check(SourceInput.ResolveForCheck("C#","Mã đã dán",cpp)=="C++","Wrong C# selection corrected for C++");
Check(SourceInput.Detect("prime.cpp", primeSource)=="C#","Wrong file extension corrected");
Check(SourceInput.Detect("prime.cs", cpp)=="C++","Wrong extension in opposite direction");
Check(SourceInput.Detect("prime.txt", primeSource)=="C#","Text file with source recognized");
Check(SourceInput.Detect("test.py", "# test\nprint(7)")=="Python","Python file");
Check(SourceInput.Detect("test.cpp","#include <stdio.h>\nint main(){return 0;}")=="C++","Keep C++ extension for shared C headers");
Check(SourceInput.Detect("input.txt","// using System;\nprint(42)")=="Python","Ignore comment when file has no language extension");
Check(SourceInput.Detect("test.ts","console.log('abc')")=="TypeScript","Do not downgrade TypeScript");
Check(SourceInput.Detect("test.cpp","// using System;\nint main() {return 0;}")=="C++","Ignore misleading comment");
Check(SourceInput.ResolveForCheck("Python","","x = 3")=="Python","Keep choice for ambiguous source");
foreach (var enc in new Encoding[] {new UTF8Encoding(false),new UTF8Encoding(true),Encoding.Unicode,Encoding.BigEndianUnicode,Encoding.UTF32})
{
    string path=Path.Combine(testDir.Path, "Đoạn mã C#.cs");
    var sample="// Nhựt\r\n"+primeSource;
    File.WriteAllText(path,sample,enc);
    var loaded=SourceInput.ReadFile(path);
    Check(loaded==sample && SourceInput.Detect(path,loaded)=="C#" && AIService.Analyze(loaded,"C#").FixedCode.Contains("return false;"),"File load + patch "+enc.WebName);
}
string other=Path.Combine(testDir.Path,"test.txt");
File.WriteAllBytes(other,[0,1,2,3]);
Check(Throws<ArgumentException>(()=>SourceInput.ReadFile(other)),"Reject binary before changing editor");
File.WriteAllText(other,new string('x',100001));
Check(Throws<ArgumentException>(()=>SourceInput.ReadFile(other)),"Reject oversized file");
File.WriteAllText(other,"");
Check(Throws<ArgumentException>(()=>SourceInput.ReadFile(other)),"Reject empty file");
Check(AIService.Analyze("int a = \"123\";","C#").FixedCode=="int a = 123;","Int conversion");
Check(AIService.Analyze("int a = \"abc\";","C#").Errors.Any(e=>e.Message.Contains("CS0029")),"Type mismatch");
Check(AIService.Analyze("int a = 5 / 0;","C#").Errors.Any(e=>e.Message.Contains("CS0020")),"C# division by zero");
Check(AIService.Analyze("class A { static int F(){ int x=2; } }","C#").Errors.Any(e=>e.Message.Contains("CS0161")),"C# missing return");
Check(AIService.Analyze("using System;\nclass A { static void Main() { Console.WriteLine(1) } }","C#").FixedCode.Contains("WriteLine(1);"),"Semicolon before brace");
Check(AIService.Analyze("int x = ;","C#").FixedCode.Length==0,"Do not invent a value");
Check(AIService.Analyze("string s = \"if (n < 2) return console.WriteLine()\";","C#").Errors.Count==0,"Ignore text in strings");

// Kiểm thử HTTP bằng dữ liệu giả lập, không gọi dịch vụ thật và không cần tải mô hình.
var fake = new FakeOllama();
using var http = new HttpClient(fake);
var api = new OllamaReviewer(http);
var runner = new ReviewRunner(api);
const string modelName = "qwen2.5-coder:3b";
Check(AiConfig.DefaultModel == modelName, "Default is local Qwen");
foreach (string invalidModel in new[] { "bad model", "abc:cloud", "abc:10b-cloud", "", "https://example.org", "a & calc", "../../bad" })
    Check(!OllamaReviewer.IsModelName(invalidModel), "Reject invalid or cloud model " + invalidModel);
Check(OllamaReviewer.IsModelName("user/coder:1.5b"), "Allow local namespace and tag");
Check((await api.ListModelsAsync(default)).SequenceEqual(new[]{ modelName }), "Only installed, local GGUF models");
Check(fake.LastUrl == "http://127.0.0.1:11434/api/tags" && fake.LastBody == "", "List needs no source");
// Nạp sẵn: yêu cầu rỗng, không kèm mã nguồn, và không lặp lại khi mô hình còn nóng.
await api.WarmUpAsync(modelName, default);
Check(fake.LoadCount == 1 && fake.ChatCount == 0 && fake.LastBody.Contains("\"messages\":[]") && !fake.LastBody.Contains("source"),
    "Warm-up loads the model with an empty request and no code");
await api.WarmUpAsync(modelName, default);
Check(fake.LoadCount == 1, "A warm model is not loaded twice");
await api.TestAsync(modelName, default);
Check(fake.ChatCount == 1 && fake.LastBody.Contains("ok"), "Test does a real generation with a synthetic prompt");
string connectionTestBody = fake.LastBody;
int beforeAi = fake.Count;
var offline = await runner.RunAsync(primeSource,"C#",false,modelName,default);
Check(offline.Result.FixedCode == primeResult.FixedCode && fake.Count == beforeAi, "Local mode makes zero HTTP requests");
var ai = await runner.RunAsync("local x =","Lua",true,modelName,default);
Check(ai.Result.Engine == "Ollama" && ai.Result.Language=="Lua" && ai.Result.Errors.Count==1 &&
    ai.Result.FixedCode=="local x = 3" && ai.Notice=="", "Structured review parsed");
Check(fake.LastUrl == "http://127.0.0.1:11434/api/chat" && !fake.EverAuth && !fake.EverRemote, "Only loopback, no credentials");
using (var body = JsonDocument.Parse(fake.LastBody))
{
    var root = body.RootElement;
    Check(!root.GetProperty("stream").GetBoolean() && root.GetProperty("model").GetString()==modelName, "Non-streamed local chat");
    Check(root.GetProperty("format").GetProperty("properties").TryGetProperty("fixedCode",out _), "Output uses JSON schema");
    using var payload = JsonDocument.Parse(root.GetProperty("messages")[1].GetProperty("content").GetString()!);
    Check(payload.RootElement.GetProperty("source").GetString()=="local x =", "Original code in user payload");
    Check(root.GetProperty("keep_alive").GetString()==OllamaReviewer.KeepAlive, "Model stays in memory between checks");
    using var connectionTest = JsonDocument.Parse(connectionTestBody);
    Check(connectionTest.RootElement.GetProperty("options").GetProperty("num_ctx").GetInt32()==
        root.GetProperty("options").GetProperty("num_ctx").GetInt32(),
        "Connection test and review share one context window, so Ollama does not reload the model");
}
int sentChats = fake.ChatCount;
foreach (string deniedModel in new[] { "other:3b", "abc:cloud", "alias:latest", "tiny:1b" })
{
    var fallback = await runner.RunAsync(primeSource,"C#",true,deniedModel,default);
    Check(fallback.Result.Engine=="Cục bộ" && fallback.Notice.Length>0 && fake.ChatCount==sentChats, "No code sent to "+deniedModel);
}
using (var cancelled = new CancellationTokenSource())
{
    cancelled.Cancel();
    int beforeCancel = fake.Count;
    try { await runner.RunAsync("x","C#",true,modelName,cancelled.Token); Check(false,"Cancelled check"); }
    catch (OperationCanceledException) { Check(fake.Count==beforeCancel,"Cancel before request"); }
}
fake.Offline=true;
var missing = await runner.RunAsync(primeSource,"C#",true,modelName,default);
Check(missing.Result.Engine=="Cục bộ" && missing.Result.FixedCode==primeResult.FixedCode && missing.Notice.Contains("Ollama"),"Offline fallback");
var unsupported = await runner.RunAsync("abc","SQL",true,modelName,default);
Check(!unsupported.Result.Supported && unsupported.Notice.Length>0, "No false success for unsupported language");
fake.Offline=false;
foreach (string bad in new[] { "{", "{}", "null", """{"done":true,"message":{"content":"invalid"}}""",
    """{"done":true,"done_reason":"length","message":{"content":"{}"}}""", """{"done":false}""" })
{
    fake.BodyOverride=bad;
    var fallback = await runner.RunAsync(primeSource,"C#",true,modelName,default);
    Check(fallback.Result.Engine == "Cục bộ" && fallback.Notice.Length>0, "Reject malformed or incomplete reply");
}
fake.Code=HttpStatusCode.InternalServerError;
fake.BodyOverride="private-internal-server-message";
var failedAi = await runner.RunAsync(primeSource,"C#",true,modelName,default);
Check(failedAi.Result.Engine=="Cục bộ" && !failedAi.Notice.Contains("private-internal"), "No raw error displayed");
fake.Code=HttpStatusCode.OK;
fake.BodyOverride = JsonSerializer.Serialize(new { done=true, message=new { content=JsonSerializer.Serialize(new
    { language="C#", errors=new[]{new {line=999,title="Lỗi",reason="Thiếu dấu",suggestion="Bổ sung"}}, fixedCode="" }) } });
var partialAi = await runner.RunAsync(primeSource,"C#",true,modelName,default);
Check(partialAi.Result.Engine=="Ollama + cục bộ" && partialAi.Result.Partial && partialAi.Result.Errors[0].LineNumber==0,
    "Combine AI feedback and local suggestion, clamp invalid line");
Check(OllamaReviewer.Parse("""{"language":"C#","errors":[],"fixedCode":"unexpected"}""", "C#", "x").FixedCode=="",
    "Never offer a patch without findings");

// Mã dài làm cửa sổ tăng một lần. Sau đó mã ngắn vẫn dùng cửa sổ đó nên Ollama không phải nạp lại mô hình.
fake.BodyOverride = null;
int ContextOfLastRequest()
{
    using var last = JsonDocument.Parse(fake.LastBody);
    return last.RootElement.GetProperty("options").GetProperty("num_ctx").GetInt32();
}
await runner.RunAsync("local x =", "Lua", true, modelName, default);
int shortContext = ContextOfLastRequest();
string longSource = string.Join("\n", Enumerable.Repeat("local value = 1 -- padding line for a long file", 220));
await runner.RunAsync(longSource, "Lua", true, modelName, default);
int longContext = ContextOfLastRequest();
await runner.RunAsync("local x =", "Lua", true, modelName, default);
Check(shortContext == OllamaReviewer.BaseContext && longContext > shortContext && ContextOfLastRequest() == longContext,
    "Context window only grows, so a long file never causes a second model reload");

// ---- Tầng lưu trữ và script SQL Server ----
var memory = new MemoryHistoryRepository();
var localReview = new Review("C#", "Cục bộ", "", new List<CodeError>());
var aiReview = new Review("C#", "OpenAI", "", new List<CodeError>());
memory.Add(1, "a.cs", "x", localReview);
memory.Add(1, "b.cs", "y", aiReview);
memory.Add(2, "c.cs", "z", localReview);
memory.Add(1, "d.cs", "d", aiReview with { Engine = "Ollama" });
memory.Add(1, "e.cs", "e", aiReview with { Engine = "Ollama + cục bộ" });
var memoryStats = memory.Stats(1);
Check(memoryStats.Total == 4 && memoryStats.Ai == 3 && memoryStats.Local == 1, "Repository stats split AI and local");
Check(memory.List(2).Count == 1 && memory.Get(2, 1) == null && !memory.Delete(2, 1), "Repository isolates users");
Check(UserKeys.Matches(new User(1, "Abc123", "a@b.com", "0900000009", new byte[16], new byte[32]), "ABC123"), "User key match ignores case");

string? FindUp(string relative)
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
    {
        string candidate = Path.Combine(dir.FullName, relative);
        if (File.Exists(candidate)) return candidate;
    }
    return null;
}
string? sqlFile = FindUp(Path.Combine("KiemTraCodeAI", "Database", "CodeCheckDB.sql"));
Check(sqlFile != null, "SQL script found");
if (sqlFile != null)
{
    string sql = File.ReadAllText(sqlFile);
    foreach (string table in new[] { "dbo.Users", "dbo.CodeAnalyses", "dbo.AnalysisErrors", "dbo.AiRequests", "dbo.AppMeta", "dbo.vw_UserStats" })
        Check(sql.Contains(table), "SQL script defines " + table);
    Check(sql.Contains("LIKE N'Ollama%'") && sql.Contains("LIKE N'OpenAI%'"), "SQL stats include historical and new AI");
    var demo = System.Text.RegularExpressions.Regex.Match(sql, @"N'CodeCheck1'.*?(0x[0-9a-fA-F]{32}),\s*(0x[0-9a-fA-F]{64})",
        System.Text.RegularExpressions.RegexOptions.Singleline);
    Check(demo.Success, "SQL script seeds demo account");
    if (demo.Success)
    {
        byte[] seedSalt = Convert.FromHexString(demo.Groups[1].Value[2..]);
        byte[] seedHash = Convert.FromHexString(demo.Groups[2].Value[2..]);
        byte[] expected = System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2("Demo@123", seedSalt, 120_000,
            System.Security.Cryptography.HashAlgorithmName.SHA256, 32);
        Check(expected.SequenceEqual(seedHash), "SQL demo password hash matches application hashing");
    }
}

// Tùy chọn --ollama dùng mô hình trên máy với đoạn mã mẫu, không đọc mã của người dùng.
if (args.Contains("--ollama"))
{
    try
    {
        var real = new OllamaReviewer();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await real.TestAsync(AiConfig.DefaultModel, default);
        Console.WriteLine($"Connection test (includes loading the model if it was cold): {clock.Elapsed.TotalSeconds:0.0}s");
        clock.Restart();
        var sample = await real.AnalyzeAsync("using System;\nConsole.WriteLine(123)", "C#", AiConfig.DefaultModel, default);
        Console.WriteLine($"Review #1: {clock.Elapsed.TotalSeconds:0.0}s");
        clock.Restart();
        await real.AnalyzeAsync("using System;\nConsole.WriteLine(123)", "C#", AiConfig.DefaultModel, default);
        Console.WriteLine($"Review #2 (same code, model already warm): {clock.Elapsed.TotalSeconds:0.0}s");
        Check(sample.Engine == "Ollama", "Ollama answered a real sample in the requested schema");
        Console.WriteLine($"Model returned {sample.Errors.Count} finding(s). Review its suggestions manually.");
    }
    catch (Exception ex) { Check(false, OllamaReviewer.Explain(ex)); }
}
Console.WriteLine($"{passed} passed, {failed} failed");
return failed;
sealed class FakeOllama : HttpMessageHandler
{
    internal string? BodyOverride;
    internal int Count, ChatCount, LoadCount;
    internal string LastBody="", LastUrl="";
    internal bool EverAuth, EverRemote, Offline;
    internal HttpStatusCode Code=HttpStatusCode.OK;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
    {
        Count++;
        if (Offline) throw new HttpRequestException("offline");
        EverAuth |= req.Headers.Authorization != null;
        LastUrl=req.RequestUri!.ToString();
        EverRemote |= !LastUrl.StartsWith("http://127.0.0.1:11434/api/", StringComparison.Ordinal);
        LastBody=req.Content==null ? "" : await req.Content.ReadAsStringAsync(ct);
        if (req.Method==HttpMethod.Get && LastUrl.EndsWith("/api/tags"))
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""
                {"models":[
                  {"name":"qwen2.5-coder:3b","details":{"format":"gguf"},"size":1900000000},
                  {"name":"abc:cloud","details":{"format":"gguf"},"size":90000},
                  {"name":"alias:latest","remote_host":"example.org","details":{"format":"gguf"},"size":42},
                  {"name":"tiny:1b","details":{},"size":0}
                ]}
                """, Encoding.UTF8, "application/json") };
        if (req.Method != HttpMethod.Post || !LastUrl.EndsWith("/api/chat")) throw new Exception("Unexpected route");
        using var request=JsonDocument.Parse(LastBody);
        if (!request.RootElement.TryGetProperty("format", out var format))
        {
            // Yêu cầu nạp sẵn mô hình: không có mã nguồn và không sinh nội dung.
            LoadCount++;
            return new HttpResponseMessage(Code){Content=new StringContent("""{"done":true,"done_reason":"load","message":{"role":"assistant","content":""}}""", Encoding.UTF8, "application/json")};
        }
        ChatCount++;
        bool probe=format.GetProperty("properties").TryGetProperty("ok",out _);
        string content=probe ? """{"ok":true}""" : JsonSerializer.Serialize(new { language="Lua",fixedCode="local x = 3",
            errors=new[]{new {line=1,title="Thiếu giá trị",reason="Phép gán dở dang",suggestion="Bổ sung giá trị."}} });
        var payload=JsonSerializer.Serialize(new {done=true,done_reason="stop",message=new {role="assistant",content}});
        return new HttpResponseMessage(Code){Content=new StringContent(BodyOverride ?? payload, Encoding.UTF8, "application/json")};
    }
}

sealed class ScratchDirectory : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory("CodeCheckTests-").FullName;
    public void Dispose() => Directory.Delete(Path, true);
}
