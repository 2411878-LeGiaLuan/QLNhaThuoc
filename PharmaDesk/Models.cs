using System;
using System.Collections.Generic;

namespace PharmaDesk
{
    public class Voucher
    {
        public string MaVoucher { get; set; } = "";
        public string TenVoucher { get; set; } = "";
        public int DiemCoiDoi { get; set; } = 0;
        public decimal PhanTramGiam { get; set; } = 0;
        public decimal GiamToiDa { get; set; } = 0;
        public DateTime HanSuDung { get; set; } = DateTime.Now.AddMonths(1);
        public int SoLuongTon { get; set; } = 100;

        public override string ToString()
        {
            string strGiamToiDa = GiamToiDa > 0 ? $", Giảm max {GiamToiDa:N0}đ" : "";
            return $"{MaVoucher} - {TenVoucher} (Đổi: {DiemCoiDoi} pt, Giảm {PhanTramGiam}%{strGiamToiDa})";
        }
    }

    public class Customer
    {
        public string MaKhachHang { get; set; } = "KH" + Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();
        public string HoTen { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public int DiemTichLuy { get; set; } = 0;
        public string TienSuDiUng { get; set; } = "Không";

        public string HangThanhVien => DiemTichLuy >= 3000 ? "VIP Kim Cương 💎" :
                                       DiemTichLuy >= 1000 ? "Thành Viên Vàng 🌟" :
                                       DiemTichLuy >= 300  ? "Thành Viên Bạc 🥈" : 
                                                             "Thành Viên Mới 🥉";

        public string QuyenLoiThanhVien => DiemTichLuy >= 3000 ? "Giảm 10% trực tiếp + Tặng quà Tết" :
                                           DiemTichLuy >= 1000 ? "Giảm 5% trực tiếp" :
                                           DiemTichLuy >= 300  ? "Đổi voucher sinh nhật" : 
                                                                 "Tích điểm 1% hóa đơn";

        public override string ToString() => $"{HoTen} - {SoDienThoai} - Điểm: {DiemTichLuy} ({HangThanhVien})";
    }

    public class Medicine
    {
        public string MaThuoc { get; set; } = "";
        public string TenThuoc { get; set; } = "";
        public string HoatChat { get; set; } = "";
        public decimal DonGia { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime HanSuDung { get; set; }

        public override string ToString() => $"{MaThuoc} - {TenThuoc} ({DonGia:N0}đ) - Tồn: {SoLuongTon}";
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
        public string TenKhachHang { get; set; } = "Khách Lẻ";
        public string SoDienThoai { get; set; } = "Không có";
        public List<CartItem> DanhSachThuoc { get; set; } = new List<CartItem>();
        public decimal TongTienHang { get; set; }
        public decimal TienGiamGia { get; set; }
        public decimal KhachPhaiTra { get; set; }
        public int DiemThuongNhanDuoc { get; set; }
        public int DiemDaTru { get; set; }
        public string GhiChuVoucher { get; set; } = "";
    }
}