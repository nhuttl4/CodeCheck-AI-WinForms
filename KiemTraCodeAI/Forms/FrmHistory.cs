using KiemTraCodeAI.Models;
using KiemTraCodeAI.Services;

namespace KiemTraCodeAI.Forms;

public partial class FrmHistory : Form
{
    private readonly DemoApp? app;
    public FrmHistory() => InitializeComponent();

    internal FrmHistory(DemoApp app) : this()
    {
        this.app = app;
        Ui.PrepareGrid(gridHistory);
        Ui.PrepareGrid(gridErrors, true);
        pnlDetail.Resize += (_, _) => Ui.Split(pnlDetail, pnlDetailInput, pnlDetailOutput);
    }

    internal void LoadHistory()
    {
        txtSearch.Clear();
        BackToList(this, EventArgs.Empty);
    }

    private void Search(object? sender, EventArgs e)
    {
        if (app is null) return;
        string term = txtSearch.Text.Trim();
        List<CodeAnalysis> all;
        try { all = app.History.ListMine(); }
        catch (AccountStorageException ex) { Ui.Warn(this, ex.Message); return; }
        var found = all.Where(i => i.FileName.Contains(term, StringComparison.OrdinalIgnoreCase)
                                || i.Result.Language.Contains(term, StringComparison.OrdinalIgnoreCase)
                                || i.SourceCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                                || i.FixedCode.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        lblCount.Text = $"Hiển thị {found.Count} / {all.Count} lần kiểm tra của {app.Session.CurrentUser!.Username}";
        lblEmpty.Text = all.Count == 0 ? "Tài khoản này chưa có lịch sử." : "Không tìm thấy kết quả phù hợp.";
        Ui.FillHistory(gridHistory, found, lblEmpty);
        SelectionChanged(this, EventArgs.Empty);
    }

    private int? SelectedId => gridHistory.CurrentRow?.Tag as int?;
    private void SelectionChanged(object? sender, EventArgs e) =>
        btnDetail.Enabled = btnDelete.Enabled = SelectedId.HasValue;

    private void HistoryDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && gridHistory.Rows[e.RowIndex].Tag is int id) OpenDetail(id);
    }
    private void OpenSelected(object? sender, EventArgs e)
    {
        if (SelectedId is int id) OpenDetail(id);
    }
    internal void OpenDetail(int id)
    {
        CodeAnalysis? item;
        try { item = app!.History.GetMine(id); }
        catch (AccountStorageException ex) { Ui.Warn(this, ex.Message); return; }
        if (item is null) { Ui.Warn(this, "Không tìm thấy lần kiểm tra."); return; }
        lblFile.Text = item.FileName;
        lblWhen.Text = $"{item.Result.Language}   •   {item.Result.Engine}   •   #{item.Id:D4}   •   {item.CheckedAt:dd/MM/yyyy   HH:mm}";
        txtOld.Text = item.SourceCode;
        Ui.ShowProposal(txtNew, lblDetailOutput, btnCopyDetail, item.Result);
        Ui.FillErrors(gridErrors, lblErrors, item);
        pnlList.Hide();
        pnlDetail.Show();
        pnlDetail.BringToFront();
        Ui.Split(pnlDetail, pnlDetailInput, pnlDetailOutput);
    }

    private void BackToList(object? sender, EventArgs e)
    {
        pnlDetail.Hide();
        pnlList.Show();
        pnlList.BringToFront();
        Search(sender, e);
    }

    private void DeleteSelected(object? sender, EventArgs e)
    {
        if (SelectedId is not int id) return;
        CodeAnalysis? item;
        try { item = app!.History.GetMine(id); }
        catch (AccountStorageException ex) { Ui.Warn(this, ex.Message); return; }
        if (item is null) return;
        if (MessageBox.Show(this, $"Xóa lần kiểm tra #{id:D4} của “{item.FileName}” khỏi lịch sử?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try { app.History.DeleteMine(id); }
        catch (AccountStorageException ex) { Ui.Warn(this, ex.Message); return; }
        Search(sender, e);
    }

    private void CopyFixed(object? sender, EventArgs e)
    {
        if (Ui.Copy(this, txtNew.Text)) btnCopyDetail.Text = "Đã sao chép";
    }
}
