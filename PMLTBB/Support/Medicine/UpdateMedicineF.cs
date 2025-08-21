using PMLTBB.Support.AddMedicine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMLTBB.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting.Native;
using PMLTBB.Model;

namespace PMLTBB.Views
{
    public partial class UpdateMedicineF : DevExpress.XtraEditors.XtraForm
    {

        public UpdateMedicineF()
        {
            InitializeComponent();
        }
        private async void UpdateMedicineF_Load(object sender, EventArgs e)
        {
            List<DefaultOptionMedicine> danhSach = await FirebaseHelper.LayDanhSachOptionsThuoc();

            var groupOptions = danhSach
                .GroupBy(x => x.ThuocTinh)
                .ToDictionary(g => g.Key, g => g.Select(x => x.GiaTri).Distinct().ToList());

            if (groupOptions.TryGetValue("Quy cách đóng gói", out var qc) && qc != null)
            {
                var filtered = qc.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                txtQuyCachDongGoi.Properties.Items.Clear();
                txtQuyCachDongGoi.Properties.Items.AddRange(filtered);
            }
            if (groupOptions.TryGetValue("Đơn vị đóng gói nhỏ nhất", out var dvn) && dvn != null)
            {
                var filtered = dvn.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                txtDongGoiNN.Properties.Items.Clear();
                txtDongGoiNN.Properties.Items.AddRange(filtered);
            }

            if (groupOptions.TryGetValue("Đơn vị tính", out var dvt) && dvt != null)
            {
                var filtered = dvt.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                txtDonViTinh.Properties.Items.Clear();
                txtDonViTinh.Properties.Items.AddRange(filtered);
            }

            if (groupOptions.TryGetValue("Dạng bào chế", out var dbc) && dbc != null)
            {
                var filtered = dbc.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                txtDangBaoChe.Properties.Items.Clear();
                txtDangBaoChe.Properties.Items.AddRange(filtered);
            }
        }

        public Thuoc thuocInfor;
        public bool completeBool;
        public void updateData(Thuoc thuoc)
        {
            txtTenThuoc.Text = thuoc.TenThuoc;
            txtMaCoSo.Text = thuoc.MaCoSo;
            txtSoDangKy.Text = thuoc.SoDangKy;
            txtTenHoatChat.Text = thuoc.TenHoatChat;
            txtHamLuong.Text = thuoc.NongDoHamLuong;
            txtQuyCachDongGoi.Text = thuoc.QuyCachDongGoi;
            txtHangSX.Text = thuoc.HangSanXuat;
            cboNuocSX.Text = thuoc.NuocSanXuat;
            txtDonViTinh.Text = thuoc.DonViTinh;
            txtDangBaoChe.Text = thuoc.DangBaoChe;
            txtDongGoiNN.Text = thuoc.DonViDongGoiNhoNhat;
            calcGiaKeKhai.Value = thuoc.GiaKeKhai;
            calcGiaBanBuon.Value = thuoc.GiaBanBuon;
            txtNhaNhapKhau.Text = thuoc.NhaNhapKhau;
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            var thuoc = new Thuoc
            {
                MaCoSo = txtMaCoSo.Text,
                TenThuoc = txtTenThuoc.Text,
                SoDangKy = txtSoDangKy.Text,
                TenHoatChat = txtTenHoatChat.Text,
                NongDoHamLuong = txtHamLuong.Text,
                QuyCachDongGoi = txtQuyCachDongGoi.Text,
                HangSanXuat = txtHangSX.Text,
                NuocSanXuat = cboNuocSX.Text,
                DonViTinh = txtDonViTinh.Text,
                DangBaoChe = txtDangBaoChe.Text,
                DonViDongGoiNhoNhat = txtDongGoiNN.Text,
                GiaKeKhai = calcGiaKeKhai.Value,
                GiaBanBuon = calcGiaBanBuon.Value,
                NhaNhapKhau = txtNhaNhapKhau.Text
            };

            await FirebaseHelper.UpdateMedicineAsync(thuoc);
            MessageBox.Show("Cập nhật thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            thuocInfor = thuoc;
            completeBool = true;

            this.Close();
        }
    }
}
