using System;
using System.Collections.Generic;

namespace PharmaDesk
{
    public class Customer
    {
        public string MaKhachHang { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
        public string HoTen { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public int DiemTichLuy { get; set; } = 0;
        public string TienSuDiUng { get; set; } = "Không";
        
        public string HangThanhVien => DiemTichLuy >= 2000 ? "Thành viên Kim Cương" :
                                       DiemTichLuy >= 1000 ? "Thành viên Vàng" :
                                       DiemTichLuy >= 500  ? "Thành viên Bạc" : "Thành viên Thường";

        public string PhanThuong => DiemTichLuy >= 2000 ? "Bộ máy đo huyết áp Omron + Voucher 500k" :
                                   DiemTichLuy >= 1000 ? "Voucher mua hàng 200k + Gói khám sức khỏe" :
                                   DiemTichLuy >= 500  ? "Voucher mua hàng 50k + Bình giữ nhiệt Premium" : 
                                                         "Bình nước thể thao + Móc khóa nhà thuốc";

        public override string ToString() => $"{HoTen} - {SoDienThoai} - Điểm: {DiemTichLuy}";
    }

    public class Medicine
    {
        public string MaThuoc { get; set; } = "";
        public string TenThuoc { get; set; } = "";
        public string HoatChat { get; set; } = "";
        public decimal DonGia { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime HanSuDung { get; set; }
        public override string ToString() => $"{MaThuoc} - {TenThuoc} - {HoatChat} - Giá: {DonGia:N0}đ - Tồn: {SoLuongTon}";
    }

    public class CartItem
    {
        public Medicine ThongTinThuoc { get; set; } = new Medicine();
        public int SoLuong { get; set; } = 1;
        public decimal ThanhTien => ThongTinThuoc.DonGia * SoLuong;
    }

    public class Transaction
    {
        public string MaHoaDon { get; set; } = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string TenKhachHang { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public List<CartItem> DanhSachThuoc { get; set; } = new List<CartItem>();
        public decimal TongTienHang { get; set; }
        public decimal TienGiamGia { get; set; }
        public decimal KhachPhaiTra { get; set; }
        public int DiemThuongNhanDuoc { get; set; }
        public int DiemDaTru { get; set; }
    }
}