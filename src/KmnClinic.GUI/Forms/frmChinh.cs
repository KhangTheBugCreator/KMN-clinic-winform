using KmnClinic.BUS;
using KmnClinic.DTO;
using KmnClinic.GUI.Theme;
using KmnClinic.GUI.Views;

namespace KmnClinic.GUI.Forms;

/// <summary>
/// Form chính: logo và menu bên trái theo vai trò, thanh tiêu đề (tên trang, người dùng, Đăng xuất), vùng nội dung thay UserControl.
/// Menu chỉ có chức năng của vai trò đang đăng nhập; BUS vẫn kiểm tra quyền lần nữa (từ W0).
/// </summary>
public partial class frmChinh : Form
{
    private sealed record MucMenu(string Nhom, string Ten, Func<UserControl>? Tao, Action? Lam = null);

    private Button? _nutDangChon;

    /// <summary>true khi người dùng chọn Đăng xuất (Program quay lại form đăng nhập).</summary>
    public bool DangXuat { get; private set; }

    public frmChinh()
    {
        InitializeComponent();
        GiaoDien.Nut(btnDangXuat, GiaoDien.KieuNut.Phu);
        picLogo.Image = GiaoDien.Logo();
        var nv = PhienDangNhap.NhanVien!;
        lblNguoiDung.Text = $"{nv.HoTenNv} ({nv.MaNv})";
        lblVaiTro.Text = (nv.TenKhoa is null ? nv.ChucVu : $"{nv.ChucVu} · {nv.TenKhoa}") + $" · {DateTime.Today:dd/MM/yyyy}";
        var menu = MenuTheoVaiTro(nv.ChucVu);
        menu.Add(new("Tài khoản", "Đổi mật khẩu", null, DoiMatKhau));
        DungMenu(menu);
    }

    private static List<MucMenu> MenuTheoVaiTro(string vaiTro) => vaiTro switch
    {
        ChucVu.QuanTriVien =>
        [
            new("Danh mục", "Khoa", () => new ucKhoa()),
            new("Danh mục", "Phòng làm việc", () => new ucPhong()),
            new("Danh mục", "Ca làm việc", () => new ucCa()),
            new("Danh mục", "Thuốc", () => new ucThuoc()),
            new("Nhân sự", "Nhân viên", () => new ucNhanVien()),
            new("Nhân sự", "Khách hàng", () => new ucKhachHang()),
            new("Nhân sự", "Lịch làm việc", () => new ucLichLamViec(true)),
            new("Tra cứu", "Lịch hẹn", () => new ucTraCuu(LoaiTraCuu.LichHen)),
            new("Tra cứu", "Hồ sơ khám", () => new ucTraCuu(LoaiTraCuu.HoSo)),
            new("Tra cứu", "Hóa đơn", () => new ucTraCuu(LoaiTraCuu.HoaDon)),
            new("Báo cáo", "Tổng quan", () => new ucTongQuanQuanTri()),
            new("Báo cáo", "Báo cáo thống kê", () => new ucBaoCao()),
        ],
        ChucVu.LeTan =>
        [
            new("Lễ tân", "Tổng quan hôm nay", () => new ucTongQuanLeTan()),
            new("Lễ tân", "Lịch hẹn", () => new ucLichHen()),
            new("Lễ tân", "Tiếp nhận khách", () => new ucTiepNhan()),
            new("Lễ tân", "Khách hàng", () => new ucKhachHang()),
        ],
        ChucVu.BacSi =>
        [
            new("Khám bệnh", "Hàng chờ khám", () => new ucHangChoKham()),
            new("Khám bệnh", "Hồ sơ đã khám", () => new ucHoSoCuaToi()),
            new("Lịch", "Lịch trực của tôi", () => new ucLichLamViec(false)),
            new("Lịch", "Lịch hẹn của tôi", () => new ucLichHenCuaToi()),
        ],
        ChucVu.ThuNgan =>
        [
            new("Thu ngân", "Hóa đơn chờ thu", () => new ucHoaDonChoThu()),
            new("Thu ngân", "Lịch sử thanh toán", () => new ucLichSuThanhToan()),
        ],
        _ => []
    };

    private void DungMenu(List<MucMenu> menu)
    {
        flpMenu.SuspendLayout();
        flpMenu.Controls.Clear();
        Button? dauTien = null;
        string? nhomTruoc = null;
        foreach (var muc in menu)
        {
            if (muc.Nhom != nhomTruoc)
            {
                nhomTruoc = muc.Nhom;
                flpMenu.Controls.Add(new Label
                {
                    Text = muc.Nhom.ToUpper(), AutoSize = false, Size = new Size(214, 30),
                    TextAlign = ContentAlignment.BottomLeft, ForeColor = Mau.Gray,
                    Font = GiaoDien.ChuNho, Margin = new Padding(0, 6, 0, 2), Padding = new Padding(10, 0, 0, 0)
                });
            }
            var nut = new Button
            {
                Text = muc.Ten, Tag = muc, Size = new Size(214, 38), TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat, ForeColor = Mau.SidebarChu, BackColor = Mau.SidebarNen,
                Font = new Font("Segoe UI", 10F), Padding = new Padding(10, 0, 0, 0), Margin = new Padding(0, 0, 0, 2),
                Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            nut.FlatAppearance.BorderSize = 0;
            nut.FlatAppearance.MouseOverBackColor = Mau.SidebarChon;
            nut.Click += (_, _) => BamMenu(nut);
            flpMenu.Controls.Add(nut);
            if (muc.Tao is not null) dauTien ??= nut;
        }
        flpMenu.ResumeLayout();
        if (dauTien is not null) BamMenu(dauTien);
    }

    private void BamMenu(Button nut)
    {
        var muc = (MucMenu)nut.Tag!;
        if (muc.Tao is null) { muc.Lam?.Invoke(); return; }

        if (_nutDangChon is not null)
        {
            _nutDangChon.BackColor = Mau.SidebarNen;
            _nutDangChon.ForeColor = Mau.SidebarChu;
        }
        nut.BackColor = Mau.SidebarChon;
        nut.ForeColor = Color.White;
        _nutDangChon = nut;

        lblTieuDe.Text = muc.Ten;
        Text = $"KMN Clinic - {muc.Ten}";
        var trang = muc.Tao();
        trang.Dock = DockStyle.Fill;
        GiaoDien.ApDung(trang);
        var cu = pnlNoiDung.Controls.Cast<Control>().ToArray();
        pnlNoiDung.SuspendLayout();
        pnlNoiDung.Controls.Clear();
        pnlNoiDung.Controls.Add(trang);
        pnlNoiDung.ResumeLayout();
        foreach (var c in cu) c.Dispose();
    }

    private void DoiMatKhau()
    {
        using var f = new frmDoiMatKhau();
        f.ShowDialog(this);
    }

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Đăng xuất khỏi phần mềm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        DangXuat = true;
        Close();
    }
}
