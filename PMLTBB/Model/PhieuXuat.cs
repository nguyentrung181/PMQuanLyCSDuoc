using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMLTBB.Model
{
    public class PhieuXuat
    {
        public string MaPhieu { get; set; }
        public string MaCoSo { get; set; }
        public string NgayXuat { get; set; }
        public string LoaiPhieuXuat { get; set; }
        public string GhiChu { get; set; }
        public string MaCoSoNhan { get; set; }
        public string TenCoSoNhan { get; set; }
        public int TrangThai { get; set; } = 1;
        public Dictionary<string, ChiTietPhieuXuat> ChiTiet { get; set; } = new Dictionary<string, ChiTietPhieuXuat>();


    }
    public class ChiTietPhieuXuat
    {
        public string MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string SoLo { get; set; }
        public string NgaySanXuat { get; set; }
        public string HanDung { get; set; }
        public string SoDKLH { get; set; }
        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string DonViTinh { get; set; }
       
    }
}
