using System.Runtime.InteropServices;
using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Forms;

// Các thiết lập dùng chung cho bảng, cửa sổ và vùng so sánh mã.
internal static class Ui
{
    internal static readonly Color Green = Color.FromArgb(20, 106, 89);
    internal static readonly Color Muted = Color.FromArgb(82, 101, 126);
    internal static readonly Color Red = Color.FromArgb(171, 56, 42);
    internal static readonly Color Accent = Color.FromArgb(39, 95, 223);
    internal static readonly Color Navy = Color.FromArgb(19, 36, 71);

    internal static void FitScreen(Form form)
    {
        var area = Screen.FromControl(form).WorkingArea;
        form.Size = new Size(Math.Min(area.Width, form.Width), Math.Min(area.Height, form.Height));
        form.CenterInArea(area);
    }

    private static void CenterInArea(this Form form, Rectangle area) =>
        form.Location = new Point(area.Left + Math.Max(0, (area.Width - form.Width) / 2),
                                  area.Top + Math.Max(0, (area.Height - form.Height) / 2));

    internal static int Px(Control control, int pixels) => (int)Math.Round(pixels * control.DeviceDpi / 96d);

    internal static void Split(Control owner, Panel left, Panel right)
    {
        int gap = Px(owner, 18), margin = Px(owner, 32);
        int width = Math.Max(1, owner.ClientSize.Width - 2 * margin - gap);
        left.SetBounds(margin, left.Top, width / 2, left.Height);
        right.SetBounds(margin + width / 2 + gap, right.Top, width - width / 2, right.Height);
    }

    internal static void Toggle(TextBox box, Button button)
    {
        box.UseSystemPasswordChar = !box.UseSystemPasswordChar;
        button.Text = box.UseSystemPasswordChar ? "Hiện" : "Ẩn";
    }

    internal static void Warn(Control owner, string message) =>
        MessageBox.Show(owner, message, "Kiểm tra mã nguồn", MessageBoxButtons.OK, MessageBoxIcon.Information);

    internal static bool Copy(Control owner, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        try { Clipboard.SetText(text); return true; }
        catch (ExternalException) { Warn(owner, "Bộ nhớ tạm đang bận. Hãy thử sao chép lại."); return false; }
    }

    internal static void PrepareGrid(DataGridView grid, bool errors = false)
    {
        grid.ColumnHeadersHeight = Px(grid, 36);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 251);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(Px(grid, 6), 0, 0, 0);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(34, 53, 83);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 238, 255);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 60, 143);
        grid.DefaultCellStyle.Padding = new Padding(Px(grid, 6), Px(grid, 4), Px(grid, 4), Px(grid, 4));
        grid.RowTemplate.Height = Px(grid, 46);
        grid.DefaultCellStyle.WrapMode = errors ? DataGridViewTriState.True : DataGridViewTriState.False;
        if (errors) grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
    }

    internal static void FillHistory(DataGridView grid, IEnumerable<CodeAnalysis> items, Label empty)
    {
        grid.Rows.Clear();
        foreach (var item in items)
        {
            int i = grid.Rows.Add(item.FileName + "  ·  " + item.Result.Language, item.CheckedAt.ToString("dd/MM/yyyy   HH:mm"),
                item.Status, $"#{item.Id:D4}");
            grid.Rows[i].Tag = item.Id;
            grid.Rows[i].Cells[2].Style.ForeColor = item.Errors.Count == 0 ? Green : Red;
        }
        empty.Visible = grid.Rows.Count == 0;
        if (empty.Visible) empty.BringToFront();
        if (grid.Rows.Count > 0) grid.CurrentCell = grid.Rows[0].Cells[0];
    }

    internal static void ShowProposal(RichTextBox output, Label heading, Button copy, Review result)
    {
        bool changed = !string.IsNullOrWhiteSpace(result.FixedCode);
        copy.Enabled = changed;
        copy.Text = "Sao chép";
        heading.Text = result.Partial ? "Sửa một phần" : "Mã đề xuất";
        output.ForeColor = changed ? Color.FromArgb(23, 54, 91) : Muted;
        output.WordWrap = !changed;
        output.Text = changed ? result.FixedCode
            : !result.Supported ? "Chưa nhận diện được bộ phân tích phù hợp. Hãy kiểm tra lại ngôn ngữ."
            : result.Errors.Count == 0 ? "Chưa thấy lỗi cần sửa trong phạm vi kiểm tra."
            : "Chưa đủ thông tin để tạo bản sửa đáng tin cậy.\n\n" + string.Join("\n\n",
                result.Errors.Take(4).Select(e => (e.LineNumber > 0 ? $"Dòng {e.LineNumber} — " : "") + e.Suggestion));
        output.Select(0, 0);
        output.ScrollToCaret();
    }

    internal static void FillErrors(DataGridView grid, Label title, CodeAnalysis item)
    {
        grid.Rows.Clear();
        foreach (var error in item.Errors)
            grid.Rows.Add(error.LineNumber > 0 ? error.LineNumber.ToString() : "—", error.Message, error.Explanation, error.Suggestion);
        grid.ClearSelection();
        title.ForeColor = item.Errors.Count == 0 ? Green : Red;
        title.Text = item.Result.Summary;
    }
}
