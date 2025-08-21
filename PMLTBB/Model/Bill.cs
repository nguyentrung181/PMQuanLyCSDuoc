using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMLTBB.Model
{
    public class Bill
    {
        public class HoaDon
        {
            public string MaHoaDon { get; set; }
            public string MaCoSo { get; set; }
            public string MaDonThuocQuocGia { get; set; }
            public string NgayBan { get; set; }
            public string HoTenNguoiBan { get; set; }
            public string HoTenKhachHang { get; set; }
            public string MaCoSoMuaHang { get; set; }
            public int TrangThai { get; set; } = 1;
            public Dictionary<string, ChiTietHoaDon> ChiTiet { get; set; } = new Dictionary<string, ChiTietHoaDon>();



        }
        public class ChiTietHoaDon
        {
            public string MaThuoc { get; set; }
            public string TenThuoc { get; set; }
            public string SoLo { get; set; }
            public string NgaySanXuat { get; set; }
            public string HanDung { get; set; }
            public string DonViTinh { get; set; }
            public string HamLuong { get; set; }
            public string SoDangKy { get; set; }
            public decimal SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien { get; set; }
            public string TyLeQuyDoi { get; set; }

        }
    }
}

