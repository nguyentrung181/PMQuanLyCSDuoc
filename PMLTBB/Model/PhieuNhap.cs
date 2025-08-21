using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PMLTBB.Model.Bill;

namespace PMLTBB.Model
{
    public class PhieuNhap
    {
        public string MaPhieu { get; set; }
        public string MaCoSo { get; set; }
        public string NgayNhap { get; set; }
        public string LoaiPhieuNhap { get; set; }
        public string GhiChu { get; set; }
        public string TenCoSoCungCap { get; set; }
        public int TrangThai { get; set; } = 1;
        public Dictionary<string, ChiTietPhieuNhap> ChiTiet { get; set; } = new Dictionary<string, ChiTietPhieuNhap>();

    }
    public class ChiTietPhieuNhap
    {
        public string MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string SoLo {  get; set; }
        public string NgaySanXuat { get; set; }
        public string HanDung {  get; set; }
        public string SoDKLH { get; set; }
        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string DonViTinh { get; set; }
        
    }
}
