namespace KmnClinic.GUI.Forms;

partial class frmChinh
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlMenu = new Panel();
        flpMenu = new FlowLayoutPanel();
        pnlLogo = new Panel();
        picLogo = new PictureBox();
        pnlDau = new Panel();
        lblTieuDe = new Label();
        pnlTaiKhoan = new Panel();
        lblNguoiDung = new Label();
        lblVaiTro = new Label();
        pnlKhoangCach = new Panel();
        btnDangXuat = new Button();
        pnlNoiDung = new Panel();
        pnlMenu.SuspendLayout();
        pnlLogo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        pnlDau.SuspendLayout();
        pnlTaiKhoan.SuspendLayout();
        SuspendLayout();
        //
        // pnlMenu
        //
        pnlMenu.BackColor = Color.FromArgb(23, 54, 111);
        pnlMenu.Controls.Add(flpMenu);
        pnlMenu.Controls.Add(pnlLogo);
        pnlMenu.Dock = DockStyle.Left;
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new Size(236, 700);
        //
        // pnlLogo
        //
        pnlLogo.BackColor = Color.White;
        pnlLogo.Controls.Add(picLogo);
        pnlLogo.Dock = DockStyle.Top;
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Padding = new Padding(20, 8, 20, 8);
        pnlLogo.Size = new Size(236, 68);
        //
        // picLogo
        //
        picLogo.Dock = DockStyle.Fill;
        picLogo.Name = "picLogo";
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabStop = false;
        //
        // flpMenu
        //
        flpMenu.AutoScroll = true;
        flpMenu.Dock = DockStyle.Fill;
        flpMenu.FlowDirection = FlowDirection.TopDown;
        flpMenu.Name = "flpMenu";
        flpMenu.Padding = new Padding(10, 8, 0, 12);
        flpMenu.WrapContents = false;
        //
        // pnlDau
        //
        pnlDau.BackColor = Color.White;
        pnlDau.Controls.Add(lblTieuDe);
        pnlDau.Controls.Add(pnlTaiKhoan);
        pnlDau.Dock = DockStyle.Top;
        pnlDau.Name = "pnlDau";
        pnlDau.Padding = new Padding(24, 0, 20, 0);
        pnlDau.Size = new Size(864, 68);
        //
        // lblTieuDe
        //
        lblTieuDe.Dock = DockStyle.Fill;
        lblTieuDe.Font = new Font("Segoe UI Semibold", 15F);
        lblTieuDe.ForeColor = Color.FromArgb(23, 54, 111);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(400, 68);
        lblTieuDe.Text = "Tổng quan";
        lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlTaiKhoan: hai dòng tên + vai trò, khoảng trống, nút Đăng xuất (Dock Right để không bị đẩy khuất)
        //
        pnlTaiKhoan.Controls.Add(lblNguoiDung);
        pnlTaiKhoan.Controls.Add(lblVaiTro);
        pnlTaiKhoan.Controls.Add(pnlKhoangCach);
        pnlTaiKhoan.Controls.Add(btnDangXuat);
        pnlTaiKhoan.Dock = DockStyle.Right;
        pnlTaiKhoan.Name = "pnlTaiKhoan";
        pnlTaiKhoan.Padding = new Padding(0, 16, 0, 16);
        pnlTaiKhoan.Size = new Size(420, 68);
        //
        // lblNguoiDung
        //
        lblNguoiDung.Dock = DockStyle.Fill;
        lblNguoiDung.Font = new Font("Segoe UI Semibold", 10F);
        lblNguoiDung.ForeColor = Color.FromArgb(43, 52, 69);
        lblNguoiDung.Name = "lblNguoiDung";
        lblNguoiDung.Size = new Size(280, 18);
        lblNguoiDung.Text = "Họ tên nhân viên";
        lblNguoiDung.TextAlign = ContentAlignment.BottomRight;
        //
        // lblVaiTro
        //
        lblVaiTro.Dock = DockStyle.Bottom;
        lblVaiTro.ForeColor = Color.FromArgb(107, 118, 134);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(280, 18);
        lblVaiTro.Text = "Vai trò";
        lblVaiTro.TextAlign = ContentAlignment.TopRight;
        //
        // pnlKhoangCach
        //
        pnlKhoangCach.Dock = DockStyle.Right;
        pnlKhoangCach.Name = "pnlKhoangCach";
        pnlKhoangCach.Size = new Size(14, 36);
        //
        // btnDangXuat
        //
        btnDangXuat.Dock = DockStyle.Right;
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Size = new Size(104, 36);
        btnDangXuat.Text = "Đăng xuất";
        btnDangXuat.Click += btnDangXuat_Click;
        //
        // pnlNoiDung
        //
        pnlNoiDung.BackColor = Color.FromArgb(245, 249, 254);
        pnlNoiDung.Dock = DockStyle.Fill;
        pnlNoiDung.Name = "pnlNoiDung";
        pnlNoiDung.Padding = new Padding(20, 16, 20, 16);
        //
        // frmChinh
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(pnlNoiDung);
        Controls.Add(pnlDau);
        Controls.Add(pnlMenu);
        MinimumSize = new Size(1000, 640);
        Name = "frmChinh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "KMN Clinic";
        WindowState = FormWindowState.Maximized;
        pnlMenu.ResumeLayout(false);
        pnlLogo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        pnlTaiKhoan.ResumeLayout(false);
        pnlDau.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlMenu;
    private Panel pnlLogo;
    private PictureBox picLogo;
    private FlowLayoutPanel flpMenu;
    private Panel pnlDau;
    private Label lblTieuDe;
    private Panel pnlTaiKhoan;
    private Label lblNguoiDung;
    private Label lblVaiTro;
    private Panel pnlKhoangCach;
    private Button btnDangXuat;
    private Panel pnlNoiDung;
}
