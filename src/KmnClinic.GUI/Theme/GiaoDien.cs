using System.Drawing.Drawing2D;

namespace KmnClinic.GUI.Theme;

/// <summary>Chế độ của khung nhập liệu trên các màn hình danh mục.</summary>
public enum CheDoNhap { Xem, Them, Sua }

/// <summary>
/// Các hàm giao diện dùng chung: màu thương hiệu KMN Clinic (giống bản web), nút phẳng, lưới, badge trạng thái.
/// Màn hình không tự tô màu: frmChinh gọi <see cref="ApDung"/> cho trang vừa mở, form hộp thoại gọi trong constructor.
/// </summary>
public static class GiaoDien
{
    public static readonly Font ChuTieuDe = new("Segoe UI Semibold", 15F);
    public static readonly Font ChuTieuDeNho = new("Segoe UI Semibold", 11.5F);
    public static readonly Font ChuDam = new("Segoe UI Semibold", 9F);
    public static readonly Font ChuNho = new("Segoe UI", 9F);

    public enum KieuNut { Chinh, Phu, Nguy, ThanhCong }

    /// <summary>Định dạng nút phẳng theo màu thương hiệu; nút bị khóa chuyển sang màu xám nhạt.</summary>
    public static void Nut(Button nut, KieuNut kieu = KieuNut.Chinh)
    {
        nut.FlatStyle = FlatStyle.Flat;
        nut.FlatAppearance.BorderSize = kieu == KieuNut.Phu ? 1 : 0;
        nut.Cursor = Cursors.Hand;
        nut.Font = ChuDam;
        nut.UseVisualStyleBackColor = false;
        var (nen, chu, vien) = kieu switch
        {
            KieuNut.Chinh => (Mau.Blue, Color.White, Mau.Blue),
            KieuNut.Nguy => (Mau.Red, Color.White, Mau.Red),
            KieuNut.ThanhCong => (Mau.Green, Color.White, Mau.Green),
            _ => (Color.White, Mau.Navy, Mau.Border)
        };
        nut.FlatAppearance.BorderColor = vien;
        nut.FlatAppearance.MouseOverBackColor = kieu == KieuNut.Phu ? Mau.Sky : ControlPaint.Dark(nen, 0.05f);
        void CapNhat()
        {
            nut.BackColor = nut.Enabled || kieu == KieuNut.Phu ? nen : Mau.Border;
            nut.ForeColor = nut.Enabled ? chu : Mau.Gray;
        }
        CapNhat();
        nut.EnabledChanged += (_, _) => CapNhat();
    }

    /// <summary>Cấu hình DataGridView cho danh sách chỉ đọc: chọn cả dòng, không thêm/xóa trực tiếp trên lưới.</summary>
    public static void Luoi(DataGridView g)
    {
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.AutoGenerateColumns = false;
        MauLuoi(g);
    }

    /// <summary>Tô màu lưới: nền trắng, tiêu đề xanh nhạt, dòng cao, chọn dòng màu xanh. Không đổi hành vi của lưới.</summary>
    public static void MauLuoi(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Mau.Border;
        g.RowHeadersVisible = false;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 36;
        g.ColumnHeadersDefaultCellStyle.BackColor = Mau.Sky;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Mau.Navy;
        g.ColumnHeadersDefaultCellStyle.Font = ChuDam;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Mau.Sky;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Mau.Navy;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        g.DefaultCellStyle.ForeColor = Mau.Text;
        g.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#d6e8fb");
        g.DefaultCellStyle.SelectionForeColor = Mau.Navy;
        g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        if (g.RowTemplate.Height < 30) g.RowTemplate.Height = 32;
    }

    /// <summary>Vẽ ô ở cột tiêu đề "Trạng thái" thành badge bo tròn màu theo trạng thái (cả cột tự sinh).</summary>
    public static void BadgeTrangThai(DataGridView g)
    {
        g.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null) return;
            if (g.Columns[e.ColumnIndex].HeaderText != "Trạng thái") return;
            var text = e.FormattedValue?.ToString() ?? "";
            if (text.Length == 0) return;
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            var mau = Mau.TheoTrangThai(text);
            var kt = TextRenderer.MeasureText(e.Graphics, text, ChuNho);
            var cao = Math.Min(22, e.CellBounds.Height - 6);
            var rect = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + (e.CellBounds.Height - cao) / 2,
                Math.Min(kt.Width + 14, e.CellBounds.Width - 12), cao);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = VienBo(rect, cao / 2))
            using (var nen = new SolidBrush(Color.FromArgb(40, mau)))
                e.Graphics.FillPath(nen, path);
            TextRenderer.DrawText(e.Graphics, text, ChuNho, rect, ControlPaint.Dark(mau, 0.1f),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.Handled = true;
        };
    }

    /// <summary>
    /// Tô màu cả một màn hình (UserControl hoặc form hộp thoại): nền, nút theo vai trò (đặt theo tên nút),
    /// lưới, nhóm, thẻ số liệu. Gọi một lần sau InitializeComponent.
    /// </summary>
    public static void ApDung(Control goc)
    {
        if (goc is Form f) { f.BackColor = Color.White; f.ForeColor = Mau.Text; }
        else if (goc is UserControl) { goc.BackColor = Mau.Sky2; goc.ForeColor = Mau.Text; }
        var thu = 0;
        ApDungCon(goc, goc as Form ?? goc.FindForm(), ref thu);
    }

    private static readonly Color[] MauThe = [Mau.Blue, Mau.Green, Mau.Orange, Mau.Cyan, Mau.Navy, Mau.Red];

    private static void ApDungCon(Control cha, Form? form, ref int thuTuThe)
    {
        foreach (Control c in cha.Controls)
        {
            switch (c)
            {
                case Button b:
                    Nut(b, KieuTheoTen(b, form));
                    break;
                case DataGridView g:
                    MauLuoi(g);
                    BadgeTrangThai(g);
                    break;
                case GroupBox gb:
                    // Tiêu đề nhóm màu xanh đậm, chữ bên trong giữ màu chữ thường.
                    gb.ForeColor = Mau.Navy;
                    foreach (Control con in gb.Controls) con.ForeColor = Mau.Text;
                    break;
                case Label l when l.Font.Bold && l.ForeColor == cha.ForeColor:
                    l.ForeColor = Mau.Navy;
                    break;
                case Controls.TheThongKe the:
                    the.MauNhan = MauThe[thuTuThe++ % MauThe.Length];
                    break;
            }
            if (c is not DataGridView && c.HasChildren) ApDungCon(c, form, ref thuTuThe);
        }
    }

    private static KieuNut KieuTheoTen(Button b, Form? form)
    {
        if (form?.CancelButton == b) return KieuNut.Phu;
        var ten = b.Name;
        if (ten is "btnXoa" or "btnHuy") return KieuNut.Nguy;
        if (ten is "btnHoanTat" or "btnThu" or "btnXacNhan" or "btnTiepNhanHen" or "btnTiepNhanVangLai") return KieuNut.ThanhCong;
        if (ten is "btnDong" or "btnLamMoi" or "btnThoat" or "btnTruoc" or "btnSau" or "btnHomNay"
            or "btnXemAnh" or "btnXemIn" or "btnXuat" or "btnLuuNhap" or "btnBoQua") return KieuNut.Phu;
        return KieuNut.Chinh;
    }

    /// <summary>Chọn dòng đầu tiên thỏa điều kiện (vd. dòng vừa thêm/sửa); không có điều kiện thì giữ dòng đầu.</summary>
    public static void ChonDong(DataGridView g, Func<object, bool>? dieuKien)
    {
        if (dieuKien is null) return;
        foreach (DataGridViewRow r in g.Rows)
        {
            if (r.DataBoundItem is { } o && dieuKien(o))
            {
                g.CurrentCell = r.Cells[0];
                return;
            }
        }
    }

    /// <summary>Hiển thị số tiền dạng 150.000 đ.</summary>
    public static string Tien(decimal soTien) => soTien.ToString("#,0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đ";

    public static GraphicsPath VienBo(Rectangle r, int banKinh)
    {
        var d = Math.Max(1, banKinh * 2);
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    /// <summary>Logo KMN Clinic (nhúng trong file .exe).</summary>
    public static Image? Logo()
    {
        var s = typeof(GiaoDien).Assembly.GetManifestResourceStream("KmnClinic.logo.png");
        return s is null ? null : Image.FromStream(s);
    }
}
