using System.ComponentModel;
using System.Drawing.Drawing2D;
using KmnClinic.GUI.Theme;

namespace KmnClinic.GUI.Controls;

/// <summary>Thẻ số liệu (giống thẻ thống kê ở dashboard web): nền trắng bo góc, dải màu nhấn, tiêu đề nhỏ, con số lớn, ghi chú.</summary>
public class TheThongKe : Control
{
    private string _tieuDe = "Tiêu đề";
    private string _giaTri = "0";
    private string _ghiChu = "";
    private Color _mauNhan = Mau.Blue;

    public TheThongKe()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(200, 84);
        Margin = new Padding(0, 0, 12, 0);
    }

    [Category("KMN"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string TieuDe { get => _tieuDe; set { _tieuDe = value; Invalidate(); } }

    [Category("KMN"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string GiaTri { get => _giaTri; set { _giaTri = value; Invalidate(); } }

    [Category("KMN"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string GhiChu { get => _ghiChu; set { _ghiChu = value; Invalidate(); } }

    [Category("KMN"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color MauNhan { get => _mauNhan; set { _mauNhan = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var p = GiaoDien.VienBo(r, 10))
        {
            using var nen = new SolidBrush(Color.White);
            g.FillPath(nen, p);
            using var vien = new Pen(Mau.Border);
            g.DrawPath(vien, p);
        }
        // Dải màu nhấn bên trái
        using (var nhan = new SolidBrush(_mauNhan))
            g.FillRectangle(nhan, 0, 14, 4, Math.Max(8, Height - 28));

        // Chia chiều cao: tiêu đề 22%, con số 46%, ghi chú phần còn lại.
        int h = Height, w = Width - 26;
        int dong1 = Math.Max(18, h * 22 / 100), dong2 = Math.Max(26, h * 46 / 100);
        TextRenderer.DrawText(g, _tieuDe, GiaoDien.ChuNho, new Rectangle(16, 8, w, dong1), Mau.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        using var so = new Font("Segoe UI Semibold", 16F);
        TextRenderer.DrawText(g, _giaTri, so, new Rectangle(14, 8 + dong1, w, dong2), Mau.Navy, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _ghiChu, GiaoDien.ChuNho, new Rectangle(16, 8 + dong1 + dong2, w, Math.Max(16, h - 12 - dong1 - dong2)), _mauNhan, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
