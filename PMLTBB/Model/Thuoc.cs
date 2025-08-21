using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMLTBB.Support.AddMedicine
{
    public class Thuoc
    {
        public string MaCoSo { get; set; }
        public string TenThuoc { get; set; }
        public string SoDangKy { get; set; }
        public string TenHoatChat { get; set; }
        public string NongDoHamLuong { get; set; }
        public static List<string> GetDanhSachHoatChat(string input)
        {
            return input.Split(';').Select(s => s.Trim()).ToList();
        }

        public static List<string> GetDanhSachHamLuong(string input)
        {
            return input.Split(';').Select(s => s.Trim()).ToList();
        }
        public string QuyCachDongGoi { get; set; }
        public string HangSanXuat { get; set; }
        public string NuocSanXuat { get; set; }
        public string DonViTinh { get; set; }
        public string DangBaoChe { get; set; }
        public string DonViDongGoiNhoNhat { get; set; }
        public decimal GiaKeKhai { get; set; }
        public decimal GiaBanBuon { get; set; }
        public string NhaNhapKhau { get; set; }
        public int TrangThai { get; set; } = 1;

    }
}
