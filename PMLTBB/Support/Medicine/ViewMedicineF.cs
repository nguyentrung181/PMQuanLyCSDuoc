using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMLTBB.Support.MedicineMana;
using PMLTBB.Support.AddMedicine;
namespace PMLTBB.Support.MedicineMana
{
    public partial class ViewMedicineF : DevExpress.XtraEditors.XtraForm
    {
        private Thuoc _thuoc;
        public ViewMedicineF()
        {
            InitializeComponent();
        }
        public void LoadThuoc(Thuoc thuoc)
        {
            _thuoc = thuoc;
            txtMaCoSo.Text = _thuoc.MaCoSo;
            txtSoDangKy.Text = _thuoc.SoDangKy;
            txtTenThuoc.Text = _thuoc.TenThuoc;
            txtTenHoatChat.Text = _thuoc.TenHoatChat;
            txtHamLuong.Text = _thuoc.NongDoHamLuong;
            txtQuyCachDongGoi.Text = _thuoc.QuyCachDongGoi;
            txtHangSX.Text = _thuoc.HangSanXuat;
            txtNuocSX.Text = _thuoc.NuocSanXuat;
            txtDonViTinh.Text = _thuoc.DonViTinh;
            txtDangBaoChe.Text = _thuoc.DangBaoChe;
            txtDongGoiNN.Text = _thuoc.DonViDongGoiNhoNhat;
            calcGiaBanBuon.Text = _thuoc.GiaBanBuon.ToString();
            calcGiaKeKhai.Text = _thuoc.GiaKeKhai.ToString();
            txtNhaNhapKhau.Text = _thuoc.NhaNhapKhau;
        }
    }
}