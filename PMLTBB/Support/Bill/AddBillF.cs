using DevExpress.XtraBars.Navigation;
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
using PMLTBB.Model;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using static DevExpress.XtraEditors.Mask.MaskSettings;
using static PMLTBB.Model.Bill;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using Force.DeepCloner;

namespace PMLTBB.Views
{
    public partial class AddBillF : DevExpress.XtraEditors.XtraForm
    {
        public HoaDon hoaDonInfor;
        public bool completeBool;
        List<ChiTietHoaDon> chiTietList = new List<ChiTietHoaDon>();
        public AddBillF()
        {
            InitializeComponent();
            gridControlChiTiet.DataSource = chiTietList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ChiTietHoaDon chiTiet = new ChiTietHoaDon
            {
                MaThuoc = txtMaThuoc.Text.Trim(),
                TenThuoc = txtTenThuoc.Text.Trim(),
                SoLo = txtSoLo.Text.Trim(),
                NgaySanXuat = txtNgaySanXuat.Text.Trim(),
                HanDung = txtHanDung.Text.Trim(),
                DonViTinh = txtDonViTinh.Text.Trim(),
                HamLuong = txtHamLuong.Text.Trim(),
                SoDangKy = txtSoDangKy.Text.Trim(),
                SoLuong = decimal.TryParse(txtSoLuong.Text.Trim(), out decimal sl) ? sl : 0,
                DonGia = decimal.TryParse(txtDonGia.Text.Trim(), out decimal dg) ? dg : 0,
                ThanhTien = sl * dg,
                TyLeQuyDoi = txtTyLeQuyDoi.Text.Trim()
            };

            chiTietList.Add(chiTiet);
            gridControlChiTiet.DataSource = null;
            gridControlChiTiet.DataSource = chiTietList;
            gridViewChiTiet.BestFitColumns();

            XoaNhapThongTinChiTiet();
        }
        private void XoaNhapThongTinChiTiet()
        {
            txtMaThuoc.Text = "";
            txtTenThuoc.Text = "";
            txtSoLo.Text = "";
            txtNgaySanXuat.Text = "";
            txtHanDung.Text = "";
            txtDonViTinh.Text = "";
            txtHamLuong.Text = "";
            txtSoDangKy.Text = "";
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
            txtTyLeQuyDoi.Text = "";
        }

        private async void btnAddBill_Click(object sender, EventArgs e)
        {
            if (chiTietList.Count == 0)
            {
                MessageBox.Show("Bạn chưa nhập thông tin thuốc nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HoaDon hoaDon = new HoaDon
            {
                MaHoaDon = txtMaHoaDon.Text.Trim(),
                MaCoSo = txtMaCoSo.Text.Trim(),
                MaDonThuocQuocGia = txtMaDonThuocQuocGia.Text.Trim(),
                NgayBan = txtNgayBan.Text.Trim(),
                HoTenNguoiBan = txtHoTenNguoiBan.Text.Trim(),
                HoTenKhachHang = txtHoTenKhachHang.Text.Trim(),
                MaCoSoMuaHang = txtMaCoSoMuaHang.Text.Trim()
            };

            Dictionary<string, ChiTietHoaDon> chiTietMap = chiTietList
                .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời

            await FirebaseHelper.ThemHoaDonAsync(hoaDon, chiTietMap);

            MessageBox.Show("Thêm hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            hoaDonInfor = hoaDon;
            completeBool = true;
            this.Close();
        }

        private void gridViewChiTiet_RowClick_1(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var row = gridViewChiTiet.GetRow(e.RowHandle) as ChiTietHoaDon;
            if (row != null)
            {
                txtMaThuoc.Text = row.MaThuoc;
                txtTenThuoc.Text = row.TenThuoc;
                txtSoLo.Text = row.SoLo;
                txtNgaySanXuat.Text = row.NgaySanXuat;
                txtHanDung.Text = row.HanDung;
                txtDonViTinh.Text = row.DonViTinh;
                txtHamLuong.Text = row.HamLuong;
                txtSoDangKy.Text = row.SoDangKy;
                txtSoLuong.Text = row.SoLuong.ToString();
                txtDonGia.Text = row.DonGia.ToString();
                txtThanhTien.Text = row.ThanhTien.ToString();
                txtTyLeQuyDoi.Text = row.TyLeQuyDoi;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var list = gridControlChiTiet.DataSource as List<ChiTietHoaDon>;
            if (list == null || gridViewChiTiet.FocusedRowHandle < 0)
                return;

            var chiTiet = list[gridViewChiTiet.FocusedRowHandle];

            // Cập nhật dữ liệu mới từ các textbox
            chiTiet.MaThuoc = txtMaThuoc.Text;
            chiTiet.TenThuoc = txtTenThuoc.Text;
            chiTiet.SoLo = txtSoLo.Text;
            chiTiet.NgaySanXuat = txtNgaySanXuat.Text;
            chiTiet.HanDung = txtHanDung.Text;
            chiTiet.DonViTinh = txtDonViTinh.Text;
            chiTiet.HamLuong = txtHamLuong.Text;
            chiTiet.SoDangKy = txtSoDangKy.Text;
            chiTiet.SoLuong = decimal.TryParse(txtSoLuong.Text, out var sl) ? sl : 0;
            chiTiet.DonGia = decimal.TryParse(txtDonGia.Text, out var dg) ? dg : 0;
            chiTiet.ThanhTien = decimal.TryParse(txtThanhTien.Text, out var tt) ? tt : chiTiet.SoLuong * chiTiet.DonGia;
            chiTiet.TyLeQuyDoi = txtTyLeQuyDoi.Text;

                    // Cập nhật lại grid
            gridControlChiTiet.RefreshDataSource();
            gridViewChiTiet.BestFitColumns();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            XoaNhapThongTinChiTiet();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var list = gridControlChiTiet.DataSource as List<ChiTietHoaDon>;
            int rowHandle = gridViewChiTiet.FocusedRowHandle;

            if (list == null || rowHandle < 0)
                return;

            // Xác nhận xóa (tùy chọn)
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa dòng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            // Xóa phần tử được chọn
            list.RemoveAt(rowHandle);

            // Cập nhật lại nguồn dữ liệu
            gridControlChiTiet.DataSource = null;
            gridControlChiTiet.DataSource = list;
            gridViewChiTiet.RefreshData();
        }
    }
}
