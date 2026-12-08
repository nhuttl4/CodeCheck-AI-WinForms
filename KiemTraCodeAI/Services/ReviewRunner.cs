using System.Net.Http;
using System.Text.Json;
using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Services;

internal sealed record ReviewOutcome(Review Result, string Notice = "");

internal sealed class ReviewRunner(OllamaReviewer api)
{
    public async Task<ReviewOutcome> RunAsync(string source, string language, bool useAi,
        string model, CancellationToken token)
    {
        AIService.Validate(source);
        token.ThrowIfCancellationRequested();
        Task<Review> Local() => Task.Run(() => AIService.Analyze(source, language), token);
        if (!useAi) return new(await Local());

        Review? ai = null;
        string notice;
        try
        {
            ai = await api.AnalyzeAsync(source, language, model, token);
            token.ThrowIfCancellationRequested();
            if (ai.FixedCode.Length != 0 || ai.Errors.Count == 0) return new(ai);
            notice = "Ollama đã nhận xét. Bộ kiểm tra cục bộ đề xuất phần mã sửa.";
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or
            InvalidOperationException or JsonException or KeyNotFoundException or FormatException or ArgumentException)
        {
            notice = OllamaReviewer.Explain(ex);
        }

        token.ThrowIfCancellationRequested();
        var local = await Local();
        token.ThrowIfCancellationRequested();
        if (ai != null)
        {
            if (local.FixedCode.Length == 0) return new(ai);
            return new(ai with { FixedCode = local.FixedCode, Engine = "Ollama + cục bộ",
                Partial = true, Errors = ai.Errors.Concat(local.Errors).Distinct().ToList() }, notice);
        }
        return new(local, notice + (local.Supported ? " Đã dùng kiểm tra cục bộ." : ""));
    }
}
