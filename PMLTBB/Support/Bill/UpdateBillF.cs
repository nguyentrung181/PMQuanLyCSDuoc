using DevExpress.Printing.ExportHelpers;
using PMLTBB.Model;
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
using static PMLTBB.Model.Bill;

namespace PMLTBB.Support.Bill
{
    public partial class UpdateBillF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietHoaDon> chiTietList = new List<ChiTietHoaDon>();
        public UpdateBillF()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.UpdateBillF_Load);
            gridControlChiTiet.DataSource = chiTietList;
        }
        public HoaDon billInfor;
        public ChiTietHoaDon detailInfor;
        public bool completeBool;
        public List<ChiTietHoaDon> ListChiTietHoaDon { get; set; }
        private void UpdateBillF_Load(object sender, EventArgs e)
        {
            txtMaHoaDon.ReadOnly = true;

            if (billInfor != null && detailInfor != null)
            {
                updateData(billInfor, ListChiTietHoaDon);
            }
        }
        public void updateData(HoaDon hoaDon, List<ChiTietHoaDon> listDetail)
        {
            this.billInfor = hoaDon;
            this.ListChiTietHoaDon = listDetail;

            txtMaHoaDon.Text = hoaDon.MaHoaDon;
            txtMaCoSo.Text = hoaDon.MaCoSo;
            txtMaDonThuocQuocGia.Text = hoaDon.MaDonThuocQuocGia;
            txtNgayBan.Text = hoaDon.NgayBan;
            txtHoTenNguoiBan.Text = hoaDon.HoTenNguoiBan;
            txtHoTenKhachHang.Text = hoaDon.HoTenKhachHang;
            txtMaCoSoMuaHang.Text = hoaDon.MaCoSoMuaHang;

            gridControlChiTiet.DataSource = ListChiTietHoaDon;
            gridViewChiTiet.BestFitColumns();

            if (ListChiTietHoaDon.Count > 0)
            {
                var detail = ListChiTietHoaDon[0];
                txtMaThuoc.Text = detail.MaThuoc;
                txtTenThuoc.Text = detail.TenThuoc;
                txtSoLo.Text = detail.SoLo;
                txtNgaySanXuat.Text = detail.NgaySanXuat;
                txtHanDung.Text = detail.HanDung;
                txtSoLuong.Text = detail.SoLuong.ToString();
                txtDonGia.Text = detail.DonGia.ToString();
                txtDonViTinh.Text = detail.DonViTinh;
                txtThanhTien.Text = detail.ThanhTien.ToString();
                txtTyLeQuyDoi.Text = detail.TyLeQuyDoi;
                txtSoDangKy.Text = detail.SoDangKy;
                txtHamLuong.Text = detail.HamLuong;
            }
            chiTietList = new List<ChiTietHoaDon>(listDetail);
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
            ListChiTietHoaDon.Add(chiTiet);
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
            txtThanhTien.Text = "";
            txtDonViTinh.Text = "";
            txtSoDangKy.Text = "";
            txtTyLeQuyDoi.Text = "";
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
            txtHamLuong.Text = "";
        }
        private void btnUndo_Click(object sender, EventArgs e)
        {
            XoaNhapThongTinChiTiet();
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

        private void gridViewChiTiet_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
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

        private async void btnUpdateBill_Click(object sender, EventArgs e)
        {
            var hoaDon = new HoaDon
            {
                MaHoaDon = txtMaHoaDon.Text,
                MaCoSo = txtMaCoSo.Text,
                NgayBan = txtNgayBan.Text,
                MaDonThuocQuocGia = txtMaDonThuocQuocGia.Text,
                HoTenNguoiBan = txtHoTenNguoiBan.Text,
                HoTenKhachHang = txtHoTenKhachHang.Text,
                MaCoSoMuaHang = txtMaCoSoMuaHang.Text,
            };
            var detail = new ChiTietHoaDon
            {
                MaThuoc = txtMaThuoc.Text,
                TenThuoc = txtTenThuoc.Text,
                SoLo = txtSoLo.Text,
                NgaySanXuat = txtNgaySanXuat.Text,
                HanDung = txtHanDung.Text,
                ThanhTien = txtThanhTien.Value,
                SoLuong = txtSoLuong.Value,
                DonGia = txtDonGia.Value,
                DonViTinh = txtDonViTinh.Text,
                TyLeQuyDoi = txtTyLeQuyDoi.Text,
                SoDangKy = txtSoDangKy.Text,
                HamLuong = txtHamLuong.Text,
            };
            Dictionary<string, ChiTietHoaDon> chiTietMap = chiTietList
                .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
            await FirebaseHelper.UpdateBillAsync(hoaDon, chiTietMap);
            MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            billInfor = hoaDon;
            completeBool = true;

            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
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
