using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using KiemTraCodeAI.Services;
using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Forms;

public partial class FrmAnalysis : Form
{
    private readonly DemoApp? app;
    private const string Pasted = "Mã đã dán";
    private string fileName = Pasted;
    private bool dirty;
    private bool loading;
    private CancellationTokenSource? run;
    private readonly ReviewRunner reviewer = new(new OllamaReviewer());
    public FrmAnalysis() => InitializeComponent();

    internal FrmAnalysis(DemoApp app) : this()
    {
        this.app = app;
        Ui.PrepareGrid(gridErrors, true);
        Resize += (_, _) => Ui.Split(this, pnlInput, pnlOutput);
        Shown += (_, _) => Ui.Split(this, pnlInput, pnlOutput);
        gridErrors.CellDoubleClick += SelectLine;
        cboLanguage.Items.Add(Languages.Auto);
        foreach (string language in Languages.Local.Keys) cboLanguage.Items.Add(language);
        foreach (string language in Languages.Extension.Values.Distinct().Where(x=>!Languages.Local.ContainsKey(x)))
            cboLanguage.Items.Add(language);
        cboLanguage.SelectedIndex = 0;
        cboLanguage.TextChanged += SourceChanged;
        txtSource.KeyDown += OnEditorKey;
        btnCopy.Enabled = false;
        lblErrors.Text = "Dán mã hoặc mở tệp. Có thể chọn hoặc gõ tên ngôn ngữ.";
    }

    private void OnEditorKey(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.V && !txtSource.ReadOnly)
        {
            e.SuppressKeyPress = true;
            try
            {
                string text = Clipboard.GetText();
                if (text.Length == 0) return;
                if (txtSource.TextLength - txtSource.SelectionLength + text.Length > AIService.MaxLength)
                { Ui.Warn(this, "Mã vượt quá 100.000 ký tự."); return; }
                if (txtSource.SelectionLength == txtSource.TextLength) SetSource(Pasted, text, false);
                else txtSource.SelectedText = text;
            }
            catch (ExternalException) { Ui.Warn(this, "Bộ nhớ tạm đang bận."); }
        }
    }

    private void SourceChanged(object? sender, EventArgs e)
    {
        if (app is null || loading) return;
        if (sender == txtSource) dirty = txtSource.TextLength != 0;
        if (txtSource.TextLength == 0) fileName = Pasted;
        lblFile.Text = txtSource.TextLength > 0 ? fileName : "Chưa chọn tệp";
        ClearReview();
        lblErrors.ForeColor = Ui.Muted;
        lblErrors.Text = txtSource.TextLength == 0 ? "Nhập mã hoặc mở tệp để bắt đầu."
            : "Chọn “Kiểm tra cục bộ” hoặc “Kiểm tra với AI”.";
        lblMode.Text = "Cục bộ mặc định";
    }

    private void ClearReview()
    {
        txtFixed.Clear();
        gridErrors.Rows.Clear();
        btnCopy.Enabled = false;
        btnCopy.Text = "Sao chép";
        lblOutput.Text = "Mã đề xuất";
        txtFixed.ForeColor = Ui.Muted;
        FeedbackLayout(false);
    }

    private void FeedbackLayout(bool notice)
    {
        lblErrors.Height = Ui.Px(this, notice ? 59 : 34);
        gridErrors.Top = Ui.Px(this, notice ? 70 : 48);
        gridErrors.Height = Math.Max(1, pnlErrors.ClientSize.Height - gridErrors.Top - Ui.Px(this, 13));
    }

    private void SetSource(string name, string text, bool confirmReplacement = true)
    {
        try { AIService.Validate(text); }
        catch (ArgumentException ex) { Ui.Warn(this, ex.Message); return; }
        if (confirmReplacement && dirty && MessageBox.Show(this, "Thay thế đoạn mã chưa kiểm tra?", "Thay mã nguồn",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        loading = true;
        try
        {
            fileName = name;
            string detected;
            try { detected = SourceInput.Detect(name, text); }
            catch (TimeoutException) { detected = Languages.Unknown; }
            if (detected != Languages.Unknown) cboLanguage.Text = detected;
            else if (name != Pasted || dirty || txtSource.TextLength != 0) cboLanguage.SelectedIndex = 0;
            txtSource.Text = text;
        }
        finally { loading = false; }
        SourceChanged(txtSource, EventArgs.Empty);
        if (cboLanguage.Text != Languages.Auto)
            lblMode.Text = cboLanguage.Text + "  ·  Đã nhận diện";
        txtSource.SelectionStart = 0;
        txtSource.ScrollToCaret();
        txtSource.Focus();
    }

    private void PasteCode(object? sender, EventArgs e)
    {
        try { SetSource(Pasted, Clipboard.GetText()); }
        catch (ExternalException) { Ui.Warn(this, "Chưa đọc được bộ nhớ tạm. Hãy thử lại."); }
    }

    private void OpenSourceFile(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp mã nguồn", Filter = "Mọi tệp (*.*)|*.*|Tệp mã nguồn|" +
                string.Join(";", Languages.Extension.Keys.Select(ext => "*"+ext)), CheckFileExists = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string code = SourceInput.ReadFile(dialog.FileName);
            SetSource(Path.GetFileName(dialog.FileName), code);
        }
        catch (DecoderFallbackException) { Ui.Warn(this, "Không đọc được bảng mã. Lưu tệp dạng UTF-8 hoặc UTF-16 có BOM rồi thử lại."); }
        catch (ArgumentException ex) { Ui.Warn(this, ex.Message); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Ui.Warn(this, "Không mở được tệp. Hãy kiểm tra quyền truy cập và thử lại."); }
    }

    private async void CheckAndFix(object? sender, EventArgs e) => await ReviewAsync(false);
    private async void CheckWithAI(object? sender, EventArgs e) => await ReviewAsync(true);
    internal void StopAnalysis() => run?.Cancel();

    private void SetBusy(bool busy)
    {
        txtSource.ReadOnly = busy;
        cboLanguage.Enabled = btnOpen.Enabled = btnPaste.Enabled = btnCheck.Enabled = !busy;
        btnOllama.Text = busy ? "Hủy kiểm tra" : "Kiểm tra với AI";
    }

    private async Task ReviewAsync(bool useAi)
    {
        if (run != null) { StopAnalysis(); return; }
        string source = txtSource.Text;
        string language;
        try
        {
            AIService.Validate(source);
            language = SourceInput.ResolveForCheck(cboLanguage.Text, fileName, source);
            if (language != Languages.Unknown && language != cboLanguage.Text)
            {
                loading = true;
                try { cboLanguage.Text = language; }
                finally { loading = false; }
            }
        }
        catch (Exception ex) when (ex is ArgumentException or TimeoutException)
        { Ui.Warn(this, ex is TimeoutException ? "Hãy chọn ngôn ngữ thủ công." : ex.Message); return; }
        string model = app!.Config.Model;
        if (useAi && !OllamaReviewer.IsModelName(model))
        {
            Ui.Warn(this, "Hãy mở Cấu hình AI để chọn một mô hình Ollama có trên máy.");
            return;
        }
        using var cancellation = new CancellationTokenSource();
        run = cancellation;
        int userId = app.Session.RequireUserId();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        ClearReview();
        SetBusy(true);
        lblMode.Text = language + (useAi ? "  ·  Ollama" : "  ·  Cục bộ");
        lblErrors.ForeColor = Ui.Muted;
        lblErrors.Text = useAi ? $"Ollama đang kiểm tra bằng {model}… Bấm Hủy kiểm tra để dừng." : "Đang phân tích cú pháp trên máy…";
        try
        {
            var outcome = await reviewer.RunAsync(source, language, useAi, model, cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();
            if (useAi)
                app.Usage.Record(userId, model, language, source.Length,
                    outcome.Result.Engine switch
                    {
                        "Ollama" => "Thành công",
                        "Ollama + cục bộ" => "AI và cục bộ",
                        _ => outcome.Result.Supported ? "Dự phòng cục bộ" : "Lỗi"
                    }, (int)watch.ElapsedMilliseconds);
            if (IsDisposed || app.Session.CurrentUser?.Id != userId || txtSource.Text != source) return;
            Review result = outcome.Result;
            lblMode.Text = result.Supported ? $"{result.Language}  ·  {result.Engine}" : "Chưa kiểm tra được";
            FeedbackLayout(outcome.Notice.Length != 0);
            Ui.ShowProposal(txtFixed, lblOutput, btnCopy, result);
            if (!result.Supported)
            {
                lblErrors.ForeColor = Ui.Red;
                lblErrors.Text = string.IsNullOrEmpty(outcome.Notice) ? result.Summary : outcome.Notice + "\n" + result.Summary;
                return;
            }
            CodeAnalysis item;
            try { item = app.History.Save(fileName, source, result); }
            catch (AccountStorageException storage)
            {
                // Vẫn hiển thị đề xuất và các dòng lỗi khi SQL Server tạm mất kết nối.
                Ui.FillErrors(gridErrors, lblErrors, new CodeAnalysis(0, userId, fileName, source, DateTime.Now, result));
                FeedbackLayout(true);
                lblErrors.ForeColor = Ui.Red;
                lblErrors.Text = result.Summary + "\n" + storage.Message;
                return;
            }
            dirty = false;
            Ui.FillErrors(gridErrors, lblErrors, item);
            if (outcome.Notice.Length != 0)
            {
                lblErrors.ForeColor = Color.FromArgb(145, 75, 19);
                lblErrors.Text = outcome.Notice + "\n" + result.Summary;
            }
            lblErrors.Text += $"  •  Đã lưu  •  {watch.Elapsed.TotalSeconds:0.0} giây";
        }
        catch (Exception ex)
        {
            if (useAi && ex is not AccountStorageException)
                app.Usage.Record(userId, model, language, source.Length,
                    ex is OperationCanceledException && cancellation.IsCancellationRequested ? "Hủy" : "Lỗi", (int)watch.ElapsedMilliseconds);
            if (IsDisposed || Disposing) return;
            lblErrors.ForeColor = Ui.Red;
            lblMode.Text = "Chưa hoàn tất";
            lblErrors.Text = ex switch
            {
                OperationCanceledException => cancellation.IsCancellationRequested ? "Đã hủy kiểm tra." : "Đã hết thời gian chờ AI.",
                HttpRequestException => "Hãy mở Ollama trên máy rồi thử lại.",
                AccountStorageException => ex.Message,
                ArgumentException or InvalidOperationException => ex.Message,
                _ => "Không thể phân tích đoạn mã. Hãy chọn lại ngôn ngữ hoặc rút ngắn mã."
            };
        }
        finally
        {
            run = null;
            if (!IsDisposed && !Disposing) SetBusy(false);
        }
    }

    private void SelectLine(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || !int.TryParse(gridErrors.Rows[e.RowIndex].Cells[0].Value?.ToString(), out var line) || line < 1) return;
        int start = txtSource.GetFirstCharIndexFromLine(line - 1);
        if (start < 0 || line > txtSource.Lines.Length) return;
        txtSource.Focus();
        txtSource.Select(start, txtSource.Lines[line - 1].Length);
        txtSource.ScrollToCaret();
    }

    private void CopyFixed(object? sender, EventArgs e)
    {
        if (Ui.Copy(this, txtFixed.Text)) btnCopy.Text = "Đã sao chép";
    }
}
