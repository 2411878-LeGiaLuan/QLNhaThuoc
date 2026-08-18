using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PharmaDesk
{
    public partial class Form1 : Form
    {
        private List<Customer> danhSachKhachHang = new List<Customer>();
        private List<Medicine> danhSachThuoc = new List<Medicine>();
        private List<Transaction> danhSachHoaDon = new List<Transaction>();
        private List<Voucher> danhSachVoucher = new List<Voucher>();

        private Customer? khachHangDangChon = null;
        private List<CartItem> gioHang = new List<CartItem>();

        private Customer? khachHangDangSua = null;
        private Medicine? thuocDangSua = null;

        private TabControl tabChinh = new TabControl();

        // Controls TAB 1
        private TextBox txtTimKhachPos = new TextBox();
        private ListBox lstKhachPos = new ListBox();
        private Label lblThongTinKhachPos = new Label();
        private TextBox txtTimThuocPos = new TextBox();
        private ListBox lstThuocPos = new ListBox();
        private DataGridView dgvGioHang = new DataGridView();
        private CheckBox chkDoiDiem = new CheckBox();
        private ComboBox cboVoucherPos = new ComboBox();
        private Label lblTongTien = new Label();
        private Label lblGiamGia = new Label();
        private Label lblThanhToan = new Label();

        // Controls TAB 2
        private DataGridView dgvKhachHang = new DataGridView();
        private TextBox txtTimKhachTab2 = new TextBox();
        private TextBox txtTenKhach = new TextBox();
        private TextBox txtSdtKhach = new TextBox();
        private TextBox txtDiUngKhach = new TextBox();
        private Button btnLuuKhach = new Button();

        // Controls TAB 3
        private DataGridView dgvThuoc = new DataGridView();
        private TextBox txtTimThuocTab3 = new TextBox();
        private TextBox txtMaThuoc = new TextBox();
        private TextBox txtTenThuoc = new TextBox();
        private TextBox txtHoatChat = new TextBox();
        private NumericUpDown numDonGia = new NumericUpDown();
        private NumericUpDown numTonKho = new NumericUpDown();
        private DateTimePicker dtpHanSuDung = new DateTimePicker();
        private Button btnLuuThuoc = new Button();

        // Controls TAB 4
        private DataGridView dgvLichSu = new DataGridView();
        private DataGridView dgvChiTietLichSu = new DataGridView();
        private DateTimePicker dtpTuNgay = new DateTimePicker();
        private DateTimePicker dtpDenNgay = new DateTimePicker();

        // Controls TAB 5
        private DataGridView dgvQuanLyVoucher = new DataGridView();
        private DataGridView dgvThongKeQua = new DataGridView();
        private TextBox txtMaVoucher = new TextBox();
        private TextBox txtTenVoucher = new TextBox();
        private NumericUpDown numDiemDoi = new NumericUpDown();
        private NumericUpDown numPhanTramGiam = new NumericUpDown();
        private NumericUpDown numGiamToiDa = new NumericUpDown();
        private NumericUpDown numSoLuongVoucher = new NumericUpDown();
        private DateTimePicker dtpHanDungVoucher = new DateTimePicker();

        public Form1()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Text = "Hệ Thống Quản Lý Nhà Thuốc Chuyên Nghiệp";
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);

            KhoiTaoDuLieuMau();
            KhoiTaoGiaoDien();
            CapNhatToanBoDuLieu();
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachThuoc = new List<Medicine>
            {
                new Medicine { MaThuoc = "T01", TenThuoc = "Paracetamol 500mg", HoatChat = "Paracetamol", DonGia = 15000, SoLuongTon = 500, HanSuDung = DateTime.Now.AddMonths(24) },
                new Medicine { MaThuoc = "T02", TenThuoc = "Amoxicillin 500mg", HoatChat = "Amoxicillin", DonGia = 35000, SoLuongTon = 200, HanSuDung = DateTime.Now.AddMonths(18) },
                new Medicine { MaThuoc = "T03", TenThuoc = "Panadol Extra", HoatChat = "Paracetamol, Caffeine", DonGia = 28000, SoLuongTon = 350, HanSuDung = DateTime.Now.AddMonths(36) },
                new Medicine { MaThuoc = "T04", TenThuoc = "Berberin 50mg", HoatChat = "Berberin chloride", DonGia = 12000, SoLuongTon = 400, HanSuDung = DateTime.Now.AddMonths(24) },
                new Medicine { MaThuoc = "T05", TenThuoc = "Augmentin 625mg", HoatChat = "Amoxicillin + Acid Clavulanic", DonGia = 145000, SoLuongTon = 80, HanSuDung = DateTime.Now.AddMonths(12) }
            };

            danhSachKhachHang = new List<Customer>
            {
                new Customer { HoTen = "Nguyễn Văn An", SoDienThoai = "0905123456", DiemTichLuy = 550, TienSuDiUng = "Dị ứng Penicillin" },
                new Customer { HoTen = "Trần Thị Bình", SoDienThoai = "0914987654", DiemTichLuy = 1800, TienSuDiUng = "Không" },
                new Customer { HoTen = "Lê Hoàng Nam", SoDienThoai = "0988112233", DiemTichLuy = 3200, TienSuDiUng = "Dị ứng Aspirin" }
            };

            danhSachVoucher = new List<Voucher>
            {
                new Voucher { MaVoucher = "VCH10", TenVoucher = "Giảm 10% đơn hàng", DiemCoiDoi = 200, PhanTramGiam = 10, GiamToiDa = 50000, HanSuDung = DateTime.Now.AddMonths(2), SoLuongTon = 50 },
                new Voucher { MaVoucher = "VCH20", TenVoucher = "Giảm 20% Tri ân Khách Hàng", DiemCoiDoi = 500, PhanTramGiam = 20, GiamToiDa = 100000, HanSuDung = DateTime.Now.AddMonths(3), SoLuongTon = 30 }
            };
        }

        private void KhoiTaoGiaoDien()
        {
            this.Controls.Clear();

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.FromArgb(15, 30, 55) };
            Label lblTitle = new Label
            {
                Text = "❖ HỆ THỐNG QUẢN LÝ VÀ BÁN THUỐC ĐẠT CHUẨN GPP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            tabChinh = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Padding = new Point(12, 6) };

            TabPage tab1 = new TabPage("🛒 1. BÁN HÀNG & KÊ ĐƠN") { BackColor = Color.White };
            tab1.Controls.Add(TaoTabBanHang());

            TabPage tab2 = new TabPage("👥 2. DANH SÁCH KHÁCH HÀNG") { BackColor = Color.White };
            tab2.Controls.Add(TaoTabKhachHang());

            TabPage tab3 = new TabPage("💊 3. DANH MỤC KHO THUỐC") { BackColor = Color.White };
            tab3.Controls.Add(TaoTabThuoc());

            TabPage tab4 = new TabPage("📜 4. LỊCH SỬ ĐƠN THUỐC") { BackColor = Color.White };
            tab4.Controls.Add(TaoTabLichSu());

            TabPage tab5 = new TabPage("🎁 5. QUẢN LÝ ĐỔI ĐIỂM & VOUCHER") { BackColor = Color.White };
            tab5.Controls.Add(TaoTabDoiDiem());

            tabChinh.TabPages.AddRange(new TabPage[] { tab1, tab2, tab3, tab4, tab5 });

            this.Controls.Add(tabChinh);
            this.Controls.Add(pnlHeader);
        }

        // ================= TAB 1: BÁN HÀNG =================
        private Control TaoTabBanHang()
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            Panel pnlTrai = new Panel { Dock = DockStyle.Fill };

            GroupBox gbKhach = new GroupBox { Text = "🔍 1. Chọn khách hàng", Dock = DockStyle.Top, Height = 140, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtTimKhachPos.Location = new Point(15, 25); txtTimKhachPos.Width = 300; txtTimKhachPos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTimKhachPos.TextChanged += (s, e) => LocKhachPos();

            lstKhachPos.Location = new Point(15, 55); lstKhachPos.Size = new Size(300, 75); lstKhachPos.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lstKhachPos.HorizontalScrollbar = true;
            lstKhachPos.DoubleClick += (s, e) => ChonKhachPos();

            lblThongTinKhachPos.Location = new Point(330, 25); lblThongTinKhachPos.Size = new Size(320, 105);
            lblThongTinKhachPos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblThongTinKhachPos.ForeColor = Color.DarkBlue;
            lblThongTinKhachPos.Text = "Chưa chọn khách hàng";

            gbKhach.Controls.AddRange(new Control[] { txtTimKhachPos, lstKhachPos, lblThongTinKhachPos });

            GroupBox gbThuoc = new GroupBox { Text = "💊 2. Tìm & Thêm thuốc vào đơn", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtTimThuocPos.Location = new Point(15, 25); txtTimThuocPos.Width = 630; txtTimThuocPos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTimThuocPos.TextChanged += (s, e) => LocThuocPos();

            lstThuocPos.Location = new Point(15, 55); lstThuocPos.Size = new Size(630, 75); lstThuocPos.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lstThuocPos.HorizontalScrollbar = true;
            lstThuocPos.DoubleClick += (s, e) => ThemThuocVaoGio();

            dgvGioHang.Location = new Point(15, 140); dgvGioHang.Size = new Size(630, 220);
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            Button btnXoaMon = new Button { Text = "❌ Xóa thuốc đang chọn", Location = new Point(15, 370), Size = new Size(180, 32), BackColor = Color.MistyRose, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnXoaMon.Click += (s, e) => XoaKhoiGioHang();

            gbThuoc.Controls.AddRange(new Control[] { txtTimThuocPos, lstThuocPos, dgvGioHang, btnXoaMon });

            pnlTrai.Controls.Add(gbThuoc);
            pnlTrai.Controls.Add(gbKhach);

            GroupBox gbThanhToan = new GroupBox { Text = "💳 3. Thanh toán đơn hàng & Voucher", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            chkDoiDiem.Text = " Tự động quy đổi điểm trực tiếp (1 điểm = 50đ)";
            chkDoiDiem.Location = new Point(15, 30); chkDoiDiem.AutoSize = true; chkDoiDiem.Checked = false;
            chkDoiDiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkDoiDiem.CheckedChanged += (s, e) => { if (chkDoiDiem.Checked) cboVoucherPos.SelectedIndex = 0; TinhTienHoaDon(); };

            Label lblVoucher = new Label { Text = "🎟️ Chọn Voucher giảm giá:", Location = new Point(15, 65), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
            
            cboVoucherPos.Location = new Point(15, 88); 
            cboVoucherPos.Size = new Size(480, 28);
            cboVoucherPos.DropDownWidth = 550;
            cboVoucherPos.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVoucherPos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboVoucherPos.SelectedIndexChanged += (s, e) => { if (cboVoucherPos.SelectedIndex > 0) chkDoiDiem.Checked = false; TinhTienHoaDon(); };

            Panel pnlKetQua = new Panel { Location = new Point(15, 130), Size = new Size(480, 150), BackColor = Color.AliceBlue, BorderStyle = BorderStyle.FixedSingle };
            lblTongTien.Location = new Point(15, 15); lblTongTien.AutoSize = true; lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Regular); lblTongTien.Text = "Tổng tiền hàng: 0 VNĐ";
            lblGiamGia.Location = new Point(15, 50); lblGiamGia.AutoSize = true; lblGiamGia.Font = new Font("Segoe UI", 11F, FontStyle.Regular); lblGiamGia.ForeColor = Color.Firebrick; lblGiamGia.Text = "Giảm giá áp dụng: 0 VNĐ";
            lblThanhToan.Location = new Point(15, 95); lblThanhToan.AutoSize = true; lblThanhToan.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold); lblThanhToan.ForeColor = Color.DarkGreen; lblThanhToan.Text = "CẦN THANH TOÁN: 0 VNĐ";

            pnlKetQua.Controls.AddRange(new Control[] { lblTongTien, lblGiamGia, lblThanhToan });

            Button btnThanhToan = new Button
            {
                Text = "🖨️ HOÀN TẤT & IN HÓA ĐƠN",
                Location = new Point(15, 295),
                Size = new Size(480, 55),
                BackColor = Color.ForestGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnThanhToan.Click += BtnThanhToan_Click;

            gbThanhToan.Controls.AddRange(new Control[] { chkDoiDiem, lblVoucher, cboVoucherPos, pnlKetQua, btnThanhToan });

            tlp.Controls.Add(pnlTrai, 0, 0);
            tlp.Controls.Add(gbThanhToan, 1, 0);
            return tlp;
        }

        private void LocKhachPos()
        {
            lstKhachPos.Items.Clear();
            string key = txtTimKhachPos.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(key)) return;
            foreach (var k in danhSachKhachHang.Where(x => x.HoTen.ToLower().Contains(key) || x.SoDienThoai.Contains(key)))
                lstKhachPos.Items.Add(k);
        }

        private void ChonKhachPos()
        {
            if (lstKhachPos.SelectedItem is Customer k)
            {
                khachHangDangChon = k;
                lblThongTinKhachPos.Text = $"👤 Khách: {k.HoTen}\n📞 SĐT: {k.SoDienThoai}\n⭐ Hạng: {k.HangThanhVien} ({k.DiemTichLuy} pt)\n🎁 Quyền lợi: {k.QuyenLoiThanhVien}\n⚠️ Dị ứng: {k.TienSuDiUng}";
                TinhTienHoaDon();
            }
        }

        private void LocThuocPos()
        {
            lstThuocPos.Items.Clear();
            string key = txtTimThuocPos.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(key)) return;
            foreach (var t in danhSachThuoc.Where(x => x.TenThuoc.ToLower().Contains(key) || x.MaThuoc.ToLower().Contains(key) || x.HoatChat.ToLower().Contains(key)))
                lstThuocPos.Items.Add(t);
        }

        private void ThemThuocVaoGio()
        {
            if (lstThuocPos.SelectedItem is Medicine t)
            {
                if (t.SoLuongTon <= 0) { MessageBox.Show("Thuốc này đã hết hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (t.HanSuDung <= DateTime.Now) { MessageBox.Show("Thuốc này đã hết hạn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                var tonTai = gioHang.FirstOrDefault(x => x.ThongTinThuoc.MaThuoc == t.MaThuoc);
                if (tonTai != null)
                {
                    if (tonTai.SoLuong + 1 > t.SoLuongTon) { MessageBox.Show("Số lượng chọn vượt quá tồn kho!", "Thông báo"); return; }
                    tonTai.SoLuong++;
                }
                else gioHang.Add(new CartItem { ThongTinThuoc = t, SoLuong = 1 });

                CapNhatLuoiGioHang();
                TinhTienHoaDon();
            }
        }

        private void XoaKhoiGioHang()
        {
            if (dgvGioHang.CurrentRow != null && dgvGioHang.CurrentRow.Index < gioHang.Count)
            {
                gioHang.RemoveAt(dgvGioHang.CurrentRow.Index);
                CapNhatLuoiGioHang();
                TinhTienHoaDon();
            }
        }

        private void CapNhatLuoiGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = gioHang.Select(x => new
            {
                MãThuốc = x.ThongTinThuoc.MaThuoc,
                TênThuốc = x.ThongTinThuoc.TenThuoc,
                ĐơnGiá = x.ThongTinThuoc.DonGia.ToString("N0") + "đ",
                SốLượng = x.SoLuong,
                ThànhTiền = x.ThanhTien.ToString("N0") + " VNĐ"
            }).ToList();
        }

        private void TinhTienHoaDon()
        {
            decimal tong = gioHang.Sum(x => x.ThanhTien);
            decimal giam = 0;

            if (khachHangDangChon != null && chkDoiDiem.Checked)
            {
                decimal giamToiDa = khachHangDangChon.DiemTichLuy * 50;
                giam = Math.Min(tong, giamToiDa);
            }
            else if (cboVoucherPos.SelectedItem is Voucher v)
            {
                if (khachHangDangChon != null && khachHangDangChon.DiemTichLuy < v.DiemCoiDoi)
                {
                    giam = 0;
                }
                else
                {
                    decimal tinhGiam = tong * (v.PhanTramGiam / 100m);
                    giam = v.GiamToiDa > 0 ? Math.Min(tinhGiam, v.GiamToiDa) : tinhGiam;
                }
            }

            decimal phaiTra = Math.Max(0, tong - giam);

            lblTongTien.Text = $"Tổng tiền hàng: {tong:N0} VNĐ";
            lblGiamGia.Text = $"Giảm giá áp dụng: {giam:N0} VNĐ";
            lblThanhToan.Text = $"CẦN THANH TOÁN: {phaiTra:N0} VNĐ";
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (gioHang.Count == 0) { MessageBox.Show("Giỏ hàng đang trống!", "Thông báo"); return; }

            decimal tong = gioHang.Sum(x => x.ThanhTien);
            decimal giam = 0;
            int diemDaTru = 0;
            string ghichuVch = "Không dùng";

            if (khachHangDangChon != null && chkDoiDiem.Checked)
            {
                decimal giamToiDa = khachHangDangChon.DiemTichLuy * 50;
                giam = Math.Min(tong, giamToiDa);
                diemDaTru = (int)(giam / 50);
                ghichuVch = "Đổi điểm trực tiếp";
            }
            else if (cboVoucherPos.SelectedItem is Voucher v)
            {
                if (khachHangDangChon != null && khachHangDangChon.DiemTichLuy < v.DiemCoiDoi)
                {
                    MessageBox.Show($"Khách hàng không đủ điểm ({v.DiemCoiDoi} pt) để áp dụng Voucher này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                decimal tinhGiam = tong * (v.PhanTramGiam / 100m);
                giam = v.GiamToiDa > 0 ? Math.Min(tinhGiam, v.GiamToiDa) : tinhGiam;
                diemDaTru = v.DiemCoiDoi;
                ghichuVch = v.TenVoucher;
                v.SoLuongTon--;
            }

            decimal phaiTra = tong - giam;
            int diemThuong = (int)(phaiTra / 1000);

            foreach (var item in gioHang) item.ThongTinThuoc.SoLuongTon -= item.SoLuong;

            if (khachHangDangChon != null)
            {
                khachHangDangChon.DiemTichLuy = khachHangDangChon.DiemTichLuy - diemDaTru + diemThuong;
            }

            Transaction trans = new Transaction
            {
                TenKhachHang = khachHangDangChon != null ? khachHangDangChon.HoTen : "Khách Lẻ",
                SoDienThoai = khachHangDangChon != null ? khachHangDangChon.SoDienThoai : "Không có",
                DanhSachThuoc = new List<CartItem>(gioHang),
                TongTienHang = tong,
                TienGiamGia = giam,
                KhachPhaiTra = phaiTra,
                DiemThuongNhanDuoc = diemThuong,
                DiemDaTru = diemDaTru,
                GhiChuVoucher = ghichuVch
            };
            danhSachHoaDon.Add(trans);

            MessageBox.Show($"Thanh toán thành công hóa đơn {trans.MaHoaDon}!\nĐiểm cộng: +{diemThuong} | Điểm trừ: -{diemDaTru}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            gioHang.Clear();
            khachHangDangChon = null;
            chkDoiDiem.Checked = false;
            cboVoucherPos.SelectedIndex = 0;
            lblThongTinKhachPos.Text = "Chưa chọn khách hàng";
            txtTimKhachPos.Clear(); txtTimThuocPos.Clear();
            CapNhatLuoiGioHang();
            CapNhatToanBoDuLieu();
        }

        // ================= TAB 2: KHÁCH HÀNG =================
        private Control TaoTabKhachHang()
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            GroupBox gbForm = new GroupBox { Text = "📝 Thông tin khách hàng", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            Label l1 = new Label { Text = "Họ và Tên:", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtTenKhach.Location = new Point(15, 52); txtTenKhach.Size = new Size(320, 25); txtTenKhach.Font = new Font("Segoe UI", 9.5F);

            Label l2 = new Label { Text = "Số Điện Thoại:", Location = new Point(15, 90), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtSdtKhach.Location = new Point(15, 112); txtSdtKhach.Size = new Size(320, 25); txtSdtKhach.Font = new Font("Segoe UI", 9.5F);

            Label l3 = new Label { Text = "Tiền Sử Dị Ứng Thuốc:", Location = new Point(15, 150), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtDiUngKhach.Location = new Point(15, 172); txtDiUngKhach.Size = new Size(320, 25); txtDiUngKhach.Font = new Font("Segoe UI", 9.5F);

            btnLuuKhach.Text = "➕ Thêm Khách Hàng";
            btnLuuKhach.Location = new Point(15, 220); btnLuuKhach.Size = new Size(320, 38);
            btnLuuKhach.BackColor = Color.Teal; btnLuuKhach.ForeColor = Color.White; btnLuuKhach.FlatStyle = FlatStyle.Flat;
            btnLuuKhach.Click += BtnLuuKhach_Click;

            Button btnLamMoi = new Button { Text = "🔄 Làm Mới Form", Location = new Point(15, 270), Size = new Size(320, 32), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => LamMoiFormKhach();

            gbForm.Controls.AddRange(new Control[] { l1, txtTenKhach, l2, txtSdtKhach, l3, txtDiUngKhach, btnLuuKhach, btnLamMoi });

            Panel pnlPhai = new Panel { Dock = DockStyle.Fill };
            txtTimKhachTab2.Dock = DockStyle.Top; txtTimKhachTab2.Font = new Font("Segoe UI", 10F);
            txtTimKhachTab2.Text = "🔍 Tìm kiếm khách hàng theo tên hoặc số điện thoại...";
            txtTimKhachTab2.ForeColor = Color.Gray;

            txtTimKhachTab2.GotFocus += (s, e) => { if (txtTimKhachTab2.Text.StartsWith("🔍")) { txtTimKhachTab2.Text = ""; txtTimKhachTab2.ForeColor = Color.Black; } };
            txtTimKhachTab2.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtTimKhachTab2.Text)) { txtTimKhachTab2.Text = "🔍 Tìm kiếm khách hàng theo tên hoặc số điện thoại..."; txtTimKhachTab2.ForeColor = Color.Gray; } };
            txtTimKhachTab2.TextChanged += (s, e) => CapNhatLuoiKhach();

            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Font = new Font("Segoe UI", 9F);
            dgvKhachHang.DoubleClick += (s, e) => {
                if (dgvKhachHang.CurrentRow != null && dgvKhachHang.CurrentRow.Index < danhSachKhachHang.Count)
                {
                    khachHangDangSua = danhSachKhachHang[dgvKhachHang.CurrentRow.Index];
                    txtTenKhach.Text = khachHangDangSua.HoTen;
                    txtSdtKhach.Text = khachHangDangSua.SoDienThoai;
                    txtDiUngKhach.Text = khachHangDangSua.TienSuDiUng;
                    btnLuuKhach.Text = "💾 Lưu Cập Nhật Thông Tin";
                    btnLuuKhach.BackColor = Color.DarkGoldenrod;
                }
            };

            pnlPhai.Controls.Add(dgvKhachHang);
            pnlPhai.Controls.Add(txtTimKhachTab2);

            tlp.Controls.Add(gbForm, 0, 0);
            tlp.Controls.Add(pnlPhai, 1, 0);
            return tlp;
        }

        private void BtnLuuKhach_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhach.Text)) { MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo"); return; }

            if (khachHangDangSua != null)
            {
                khachHangDangSua.HoTen = txtTenKhach.Text.Trim();
                khachHangDangSua.SoDienThoai = txtSdtKhach.Text.Trim();
                khachHangDangSua.TienSuDiUng = txtDiUngKhach.Text.Trim();
            }
            else
            {
                danhSachKhachHang.Add(new Customer { HoTen = txtTenKhach.Text.Trim(), SoDienThoai = txtSdtKhach.Text.Trim(), TienSuDiUng = txtDiUngKhach.Text.Trim() });
            }

            LamMoiFormKhach();
            CapNhatToanBoDuLieu();
        }

        private void LamMoiFormKhach()
        {
            khachHangDangSua = null;
            txtTenKhach.Clear(); txtSdtKhach.Clear(); txtDiUngKhach.Clear();
            btnLuuKhach.Text = "➕ Thêm Khách Hàng";
            btnLuuKhach.BackColor = Color.Teal;
        }

        // ================= TAB 3: THUỐC =================
        private Control TaoTabThuoc()
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            GroupBox gbForm = new GroupBox { Text = "💊 Chi tiết thông tin thuốc", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            Label l1 = new Label { Text = "Mã Thuốc:", Location = new Point(15, 25), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtMaThuoc.Location = new Point(15, 45); txtMaThuoc.Size = new Size(320, 25); txtMaThuoc.Font = new Font("Segoe UI", 9.5F);

            Label l2 = new Label { Text = "Tên Thuốc / Hàm Lượng:", Location = new Point(15, 75), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtTenThuoc.Location = new Point(15, 95); txtTenThuoc.Size = new Size(320, 25); txtTenThuoc.Font = new Font("Segoe UI", 9.5F);

            Label l3 = new Label { Text = "Hoạt Chất Dược Lý:", Location = new Point(15, 125), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtHoatChat.Location = new Point(15, 145); txtHoatChat.Size = new Size(320, 25); txtHoatChat.Font = new Font("Segoe UI", 9.5F);

            Label l4 = new Label { Text = "Đơn Giá VNĐ:", Location = new Point(15, 175), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numDonGia.Location = new Point(15, 195); numDonGia.Size = new Size(320, 25); numDonGia.Font = new Font("Segoe UI", 9.5F); numDonGia.Maximum = 10000000;

            Label l5 = new Label { Text = "Số Lượng Tồn Kho:", Location = new Point(15, 225), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numTonKho.Location = new Point(15, 245); numTonKho.Size = new Size(320, 25); numTonKho.Font = new Font("Segoe UI", 9.5F); numTonKho.Maximum = 10000;

            Label l6 = new Label { Text = "Hạn Sử Dụng:", Location = new Point(15, 275), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            dtpHanSuDung.Location = new Point(15, 295); dtpHanSuDung.Size = new Size(320, 25); dtpHanSuDung.Font = new Font("Segoe UI", 9.5F); dtpHanSuDung.Format = DateTimePickerFormat.Short;

            btnLuuThuoc.Text = "➕ Thêm Thuốc Mới";
            btnLuuThuoc.Location = new Point(15, 335); btnLuuThuoc.Size = new Size(320, 38);
            btnLuuThuoc.BackColor = Color.Teal; btnLuuThuoc.ForeColor = Color.White; btnLuuThuoc.FlatStyle = FlatStyle.Flat;
            btnLuuThuoc.Click += BtnLuuThuoc_Click;

            gbForm.Controls.AddRange(new Control[] { l1, txtMaThuoc, l2, txtTenThuoc, l3, txtHoatChat, l4, numDonGia, l5, numTonKho, l6, dtpHanSuDung, btnLuuThuoc });

            Panel pnlPhai = new Panel { Dock = DockStyle.Fill };
            txtTimThuocTab3.Dock = DockStyle.Top; txtTimThuocTab3.Font = new Font("Segoe UI", 10F);
            txtTimThuocTab3.Text = "🔍 Tìm kiếm thuốc theo mã, tên hoặc hoạt chất...";
            txtTimThuocTab3.ForeColor = Color.Gray;

            txtTimThuocTab3.GotFocus += (s, e) => { if (txtTimThuocTab3.Text.StartsWith("🔍")) { txtTimThuocTab3.Text = ""; txtTimThuocTab3.ForeColor = Color.Black; } };
            txtTimThuocTab3.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtTimThuocTab3.Text)) { txtTimThuocTab3.Text = "🔍 Tìm kiếm thuốc theo mã, tên hoặc hoạt chất..."; txtTimThuocTab3.ForeColor = Color.Gray; } };
            txtTimThuocTab3.TextChanged += (s, e) => CapNhatLuoiThuoc();

            dgvThuoc.Dock = DockStyle.Fill;
            dgvThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThuoc.Font = new Font("Segoe UI", 9F);
            dgvThuoc.DoubleClick += (s, e) => {
                if (dgvThuoc.CurrentRow != null && dgvThuoc.CurrentRow.Index < danhSachThuoc.Count)
                {
                    thuocDangSua = danhSachThuoc[dgvThuoc.CurrentRow.Index];
                    txtMaThuoc.Text = thuocDangSua.MaThuoc;
                    txtTenThuoc.Text = thuocDangSua.TenThuoc;
                    txtHoatChat.Text = thuocDangSua.HoatChat;
                    numDonGia.Value = thuocDangSua.DonGia;
                    numTonKho.Value = thuocDangSua.SoLuongTon;
                    dtpHanSuDung.Value = thuocDangSua.HanSuDung;
                    btnLuuThuoc.Text = "💾 Lưu Cập Nhật Thuốc";
                    btnLuuThuoc.BackColor = Color.DarkGoldenrod;
                }
            };

            pnlPhai.Controls.Add(dgvThuoc);
            pnlPhai.Controls.Add(txtTimThuocTab3);

            tlp.Controls.Add(gbForm, 0, 0);
            tlp.Controls.Add(pnlPhai, 1, 0);
            return tlp;
        }

        private void BtnLuuThuoc_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenThuoc.Text) || string.IsNullOrWhiteSpace(txtMaThuoc.Text)) { MessageBox.Show("Vui lòng nhập mã và tên thuốc!", "Thông báo"); return; }

            if (thuocDangSua != null)
            {
                thuocDangSua.MaThuoc = txtMaThuoc.Text.Trim();
                thuocDangSua.TenThuoc = txtTenThuoc.Text.Trim();
                thuocDangSua.HoatChat = txtHoatChat.Text.Trim();
                thuocDangSua.DonGia = numDonGia.Value;
                thuocDangSua.SoLuongTon = (int)numTonKho.Value;
                thuocDangSua.HanSuDung = dtpHanSuDung.Value;
            }
            else
            {
                danhSachThuoc.Add(new Medicine
                {
                    MaThuoc = txtMaThuoc.Text.Trim(),
                    TenThuoc = txtTenThuoc.Text.Trim(),
                    HoatChat = txtHoatChat.Text.Trim(),
                    DonGia = numDonGia.Value,
                    SoLuongTon = (int)numTonKho.Value,
                    HanSuDung = dtpHanSuDung.Value
                });
            }

            thuocDangSua = null;
            txtMaThuoc.Clear(); txtTenThuoc.Clear(); txtHoatChat.Clear();
            numDonGia.Value = 0; numTonKho.Value = 0;
            btnLuuThuoc.Text = "➕ Thêm Thuốc Mới";
            btnLuuThuoc.BackColor = Color.Teal;
            CapNhatToanBoDuLieu();
        }

        // ================= TAB 4: LỊCH SỬ ĐƠN THUỐC =================
        private Control TaoTabLichSu()
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(10) };
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            Panel pnlTop = new Panel { Dock = DockStyle.Fill };

            FlowLayoutPanel pnlLocNgay = new FlowLayoutPanel 
            { 
                Dock = DockStyle.Top, 
                Height = 48, 
                WrapContents = false,
                AutoSize = true 
            };

            Label lFrom = new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(5, 8, 5, 0), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpTuNgay.Format = DateTimePickerFormat.Short; 
            dtpTuNgay.Value = DateTime.Now.AddDays(-30); 
            dtpTuNgay.Width = 170;
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);

            Label lTo = new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(15, 8, 5, 0), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpDenNgay.Format = DateTimePickerFormat.Short; 
            dtpDenNgay.Value = DateTime.Now; 
            dtpDenNgay.Width = 170;
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);

            Button btnLoc = new Button { Text = "🔍 Lọc Hóa Đơn", Size = new Size(150, 32), Margin = new Padding(15, 3, 5, 0), BackColor = Color.MidnightBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnLoc.Click += (s, e) => CapNhatLuoiLichSu();

            Button btnTatCa = new Button { Text = "🔄 Hiện Tất Cả", Size = new Size(130, 32), Margin = new Padding(5, 3, 5, 0), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F) };
            btnTatCa.Click += (s, e) => { dtpTuNgay.Value = DateTime.Now.AddDays(-30); dtpDenNgay.Value = DateTime.Now; CapNhatLuoiLichSu(); };

            pnlLocNgay.Controls.AddRange(new Control[] { lFrom, dtpTuNgay, lTo, dtpDenNgay, btnLoc, btnTatCa });

            GroupBox gbLichSu = new GroupBox { Text = "📜 Danh sách đơn hàng (Nhấp đúp chuột vào hàng để xem chi tiết)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.Font = new Font("Segoe UI", 9F);
            dgvLichSu.ReadOnly = true;

            dgvLichSu.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    HienThiChiTietLichSu();
                }
            };

            gbLichSu.Controls.Add(dgvLichSu);
            pnlTop.Controls.Add(gbLichSu);
            pnlTop.Controls.Add(pnlLocNgay);

            GroupBox gbChiTiet = new GroupBox { Text = "🔍 Chi tiết các thuốc trong đơn hàng được chọn", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dgvChiTietLichSu.Dock = DockStyle.Fill;
            dgvChiTietLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietLichSu.Font = new Font("Segoe UI", 9F);
            dgvChiTietLichSu.ReadOnly = true;
            gbChiTiet.Controls.Add(dgvChiTietLichSu);

            tlp.Controls.Add(pnlTop, 0, 0);
            tlp.Controls.Add(gbChiTiet, 0, 1);
            return tlp;
        }

        private void CapNhatLuoiLichSu()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

            var listLoc = danhSachHoaDon.Where(t => t.NgayLap >= tuNgay && t.NgayLap <= denNgay).ToList();

            dgvLichSu.DataSource = null;
            dgvLichSu.DataSource = listLoc.Select(t => new
            {
                MãĐơn = t.MaHoaDon,
                NgàyGiờLập = t.NgayLap.ToString("dd/MM/yyyy HH:mm:ss"),
                TênKháchHàng = t.TenKhachHang,
                SốĐiệnThoại = t.SoDienThoai,
                TổngTiền = t.TongTienHang.ToString("N0") + "đ",
                ĐãGiảmGiá = t.TienGiamGia.ToString("N0") + "đ",
                HìnhThứcƯuĐãi = t.GhiChuVoucher,
                ThựcThanhToán = t.KhachPhaiTra.ToString("N0") + " VNĐ"
            }).ToList();
        }

        private void HienThiChiTietLichSu()
        {
            if (dgvLichSu.CurrentRow != null && dgvLichSu.CurrentRow.Index < danhSachHoaDon.Count)
            {
                string maHD = dgvLichSu.CurrentRow.Cells["MãĐơn"].Value?.ToString() ?? "";
                var trans = danhSachHoaDon.FirstOrDefault(x => x.MaHoaDon == maHD);
                if (trans != null)
                {
                    dgvChiTietLichSu.DataSource = trans.DanhSachThuoc.Select(x => new
                    {
                        MãThuốc = x.ThongTinThuoc.MaThuoc,
                        TênThuốc = x.ThongTinThuoc.TenThuoc,
                        HoạtChất = x.ThongTinThuoc.HoatChat,
                        ĐơnGiá = x.ThongTinThuoc.DonGia.ToString("N0") + "đ",
                        SốLượng = x.SoLuong,
                        ThànhTiền = x.ThanhTien.ToString("N0") + " VNĐ"
                    }).ToList();
                }
            }
        }

        // ================= TAB 5: QUẢN LÝ ĐỔI ĐIỂM & VOUCHER =================
        private Control TaoTabDoiDiem()
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            GroupBox gbVoucher = new GroupBox { Text = "🎟️ Thêm Voucher Khuyến Mãi Mới", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            Label l1 = new Label { Text = "Mã Voucher:", Location = new Point(15, 25), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtMaVoucher.Location = new Point(15, 45); txtMaVoucher.Size = new Size(380, 25); txtMaVoucher.Font = new Font("Segoe UI", 9.5F);

            Label l2 = new Label { Text = "Tên Voucher / Chương Trình:", Location = new Point(15, 75), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtTenVoucher.Location = new Point(15, 95); txtTenVoucher.Size = new Size(380, 25); txtTenVoucher.Font = new Font("Segoe UI", 9.5F);

            Label l3 = new Label { Text = "Điểm Cần Đổi:", Location = new Point(15, 125), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numDiemDoi.Location = new Point(15, 145); numDiemDoi.Size = new Size(180, 25); numDiemDoi.Maximum = 100000; numDiemDoi.Font = new Font("Segoe UI", 9.5F);

            Label l4 = new Label { Text = "% Giảm Giá:", Location = new Point(215, 125), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numPhanTramGiam.Location = new Point(215, 145); numPhanTramGiam.Size = new Size(180, 25); numPhanTramGiam.Maximum = 100; numPhanTramGiam.Font = new Font("Segoe UI", 9.5F);

            Label l5 = new Label { Text = "Giảm Tối Đa (VNĐ):", Location = new Point(15, 180), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numGiamToiDa.Location = new Point(15, 200); numGiamToiDa.Size = new Size(180, 25); numGiamToiDa.Maximum = 10000000; numGiamToiDa.Font = new Font("Segoe UI", 9.5F);

            Label l6 = new Label { Text = "Số Lượng Phát Hành:", Location = new Point(215, 180), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numSoLuongVoucher.Location = new Point(215, 200); numSoLuongVoucher.Size = new Size(180, 25); numSoLuongVoucher.Maximum = 10000; numSoLuongVoucher.Value = 50; numSoLuongVoucher.Font = new Font("Segoe UI", 9.5F);

            Label l7 = new Label { Text = "Hạn Sử Dụng Voucher:", Location = new Point(15, 235), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            dtpHanDungVoucher.Location = new Point(15, 255); dtpHanDungVoucher.Size = new Size(380, 25); dtpHanDungVoucher.Format = DateTimePickerFormat.Short; dtpHanDungVoucher.Font = new Font("Segoe UI", 9.5F);

            Button btnThemVoucher = new Button
            {
                Text = "➕ TẠO VOUCHER MỚI",
                Location = new Point(15, 300),
                Size = new Size(380, 42),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnThemVoucher.Click += BtnThemVoucher_Click;

            gbVoucher.Controls.AddRange(new Control[] { l1, txtMaVoucher, l2, txtTenVoucher, l3, numDiemDoi, l4, numPhanTramGiam, l5, numGiamToiDa, l6, numSoLuongVoucher, l7, dtpHanDungVoucher, btnThemVoucher });

            TableLayoutPanel tlpPhai = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            tlpPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            GroupBox gbThongKeQua = new GroupBox { Text = "🎁 CẦN CHUẨN BỊ QUYỀN LỢI (Dựa theo xếp hạng & mức điểm khách hàng hiện tại)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dgvThongKeQua.Dock = DockStyle.Fill;
            dgvThongKeQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKeQua.Font = new Font("Segoe UI", 9F);
            gbThongKeQua.Controls.Add(dgvThongKeQua);

            GroupBox gbDanhSachVoucher = new GroupBox { Text = "🎟️ Danh Sách Voucher Hiện Có", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dgvQuanLyVoucher.Dock = DockStyle.Fill;
            dgvQuanLyVoucher.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuanLyVoucher.Font = new Font("Segoe UI", 9F);
            gbDanhSachVoucher.Controls.Add(dgvQuanLyVoucher);

            tlpPhai.Controls.Add(gbThongKeQua, 0, 0);
            tlpPhai.Controls.Add(gbDanhSachVoucher, 0, 1);

            tlp.Controls.Add(gbVoucher, 0, 0);
            tlp.Controls.Add(tlpPhai, 1, 0);
            return tlp;
        }

        private void BtnThemVoucher_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaVoucher.Text) || string.IsNullOrWhiteSpace(txtTenVoucher.Text))
            {
                MessageBox.Show("Vui lòng điền mã và tên Voucher!", "Thông báo");
                return;
            }

            danhSachVoucher.Add(new Voucher
            {
                MaVoucher = txtMaVoucher.Text.Trim().ToUpper(),
                TenVoucher = txtTenVoucher.Text.Trim(),
                DiemCoiDoi = (int)numDiemDoi.Value,
                PhanTramGiam = numPhanTramGiam.Value,
                GiamToiDa = numGiamToiDa.Value,
                SoLuongTon = (int)numSoLuongVoucher.Value,
                HanSuDung = dtpHanDungVoucher.Value
            });

            txtMaVoucher.Clear(); txtTenVoucher.Clear();
            numDiemDoi.Value = 0; numPhanTramGiam.Value = 0; numGiamToiDa.Value = 0;
            MessageBox.Show("Đã thêm Voucher khuyến mãi mới thành công!", "Thông báo");

            CapNhatToanBoDuLieu();
        }

        // ================= CẬP NHẬT DỮ LIỆU =================
        private void CapNhatToanBoDuLieu()
        {
            CapNhatLuoiKhach();
            CapNhatLuoiThuoc();
            CapNhatLuoiLichSu();
            CapNhatVoucherComboBox();
            CapNhatTabDoiDiem();
        }

        private void CapNhatVoucherComboBox()
        {
            cboVoucherPos.Items.Clear();
            cboVoucherPos.Items.Add("-- Không áp dụng Voucher --");
            foreach (var v in danhSachVoucher.Where(x => x.SoLuongTon > 0 && x.HanSuDung >= DateTime.Now.Date))
            {
                cboVoucherPos.Items.Add(v);
            }
            cboVoucherPos.SelectedIndex = 0;
        }

        private void CapNhatTabDoiDiem()
        {
            var listThongKe = danhSachKhachHang
                .GroupBy(k => new { k.HangThanhVien, k.QuyenLoiThanhVien })
                .Select(g => new
                {
                    HạngThànhViên = g.Key.HangThanhVien,
                    QuyềnLợiƯuĐãi = g.Key.QuyenLoiThanhVien,
                    SốLượngKháchĐạt = g.Count(),
                    TổngPhầnQuàCầnChuẩnBị = g.Count() + " Suất"
                }).ToList();

            dgvThongKeQua.DataSource = null;
            dgvThongKeQua.DataSource = listThongKe;

            dgvQuanLyVoucher.DataSource = null;
            dgvQuanLyVoucher.DataSource = danhSachVoucher.Select(v => new
            {
                MãVoucher = v.MaVoucher,
                TênChươngTrình = v.TenVoucher,
                ĐiểmĐổi = v.DiemCoiDoi,
                MứcGiảm = v.PhanTramGiam + "%",
                GiảmTốiĐa = v.GiamToiDa > 0 ? v.GiamToiDa.ToString("N0") + "đ" : "Không giới hạn",
                SốLượngCòn = v.SoLuongTon,
                HạnSửDụng = v.HanSuDung.ToString("dd/MM/yyyy")
            }).ToList();
        }

        private void CapNhatLuoiKhach()
        {
            string key = txtTimKhachTab2.Text.Replace("🔍 Tìm kiếm khách hàng theo tên hoặc số điện thoại...", "").Trim().ToLower();
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource = danhSachKhachHang
                .Where(c => string.IsNullOrEmpty(key) || c.HoTen.ToLower().Contains(key) || c.SoDienThoai.Contains(key))
                .Select(c => new { MãKH = c.MaKhachHang, HọVàTên = c.HoTen, SốĐiệnThoại = c.SoDienThoai, ĐiểmTíchLũy = c.DiemTichLuy, HạngThànhViên = c.HangThanhVien, QuyềnLợi = c.QuyenLoiThanhVien, DịỨngThuốc = c.TienSuDiUng })
                .ToList();
        }

        private void CapNhatLuoiThuoc()
        {
            string key = txtTimThuocTab3.Text.Replace("🔍 Tìm kiếm thuốc theo mã, tên hoặc hoạt chất...", "").Trim().ToLower();
            dgvThuoc.DataSource = null;
            dgvThuoc.DataSource = danhSachThuoc
                .Where(m => string.IsNullOrEmpty(key) || m.TenThuoc.ToLower().Contains(key) || m.MaThuoc.ToLower().Contains(key) || m.HoatChat.ToLower().Contains(key))
                .Select(m => new { MãThuốc = m.MaThuoc, TênThuốc = m.TenThuoc, HoạtChất = m.HoatChat, ĐơnGiá = m.DonGia.ToString("N0") + "đ", TồnKho = m.SoLuongTon, HạnSửDụng = m.HanSuDung.ToString("dd/MM/yyyy") })
                .ToList();
        }
    }
}