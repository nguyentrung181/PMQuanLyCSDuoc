using DevExpress.Utils.Filtering.Internal;
using DevExpress.XtraGrid.Views.Base;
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

namespace PMLTBB.Support.Import
{
    public partial class UpdateImportF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietPhieuNhap> chiTietList = new List<ChiTietPhieuNhap>();

        public UpdateImportF()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.UpdateImportF_Load);
            gridControlChiTiet.DataSource = chiTietList;
        }
        public PhieuNhap importInfor;
        public ChiTietPhieuNhap detailInfor;
        public bool completeBool;
        public List<ChiTietPhieuNhap> ListChiTietPhieu { get; set; }

        private void UpdateImportF_Load(object sender, EventArgs e)
        {
            txtMaPhieu.ReadOnly = true;

            if (importInfor != null && detailInfor != null)
            {
                updateData(importInfor, ListChiTietPhieu);
            }
        }
        public void updateData(PhieuNhap import, List<ChiTietPhieuNhap> listDetail)
        {
            this.importInfor = import;
            this.ListChiTietPhieu = listDetail;

            // Gán vào các ô thông tin phiếu
            txtMaPhieu.Text = import.MaPhieu;
            txtMaCoSo.Text = import.MaCoSo;
            txtNgayNhap.Text = import.NgayNhap;
            txtLoaiPhieuNhap.Text = import.LoaiPhieuNhap;
            txtGhiChu.Text = import.GhiChu;
            txtCSCungCap.Text = import.TenCoSoCungCap;

            // Gán dữ liệu vào GridControl
            gridControlChiTiet.DataSource = ListChiTietPhieu;
            gridViewChiTiet.BestFitColumns();

            // Hiển thị dòng đầu tiên lên TextBox
            if (ListChiTietPhieu.Count > 0)
            {
                var detail = ListChiTietPhieu[0];
                txtMaThuoc.Text = detail.MaThuoc;
                txtTenThuoc.Text = detail.TenThuoc;
                txtSoLo.Text = detail.SoLo;
                txtNgaySX.Text = detail.NgaySanXuat;
                txtHanDung.Text = detail.HanDung;
                txtSoDKLH.Text = detail.SoDKLH;
                txtSoLuong.Value = detail.SoLuong;
                txtDonGia.Value = detail.DonGia;
                txtDonViTinh.Text = detail.DonViTinh;
            }
            chiTietList = new List<ChiTietPhieuNhap>(listDetail);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMaPhieu.Text == "")
            {
                MessageBox.Show("Không được để trống!");
                return;
            }
            ChiTietPhieuNhap chiTiet = new ChiTietPhieuNhap
            {
                MaThuoc = txtMaThuoc.Text,
                TenThuoc = txtTenThuoc.Text,
                SoLo = txtSoLo.Text,
                NgaySanXuat = txtNgaySX.Text,
                HanDung = txtHanDung.Text,
                SoDKLH = txtSoDKLH.Text,
                SoLuong = txtSoLuong.Value,
                DonGia = txtDonGia.Value,
                DonViTinh = txtDonViTinh.Text
            };
            chiTietList.Add(chiTiet);
            ListChiTietPhieu.Add(chiTiet);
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
            txtNgaySX.Text = "";
            txtHanDung.Text = "";
            txtDonViTinh.Text = "";
            txtSoDKLH.Text = "";
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            XoaNhapThongTinChiTiet();
        }
        private void gridViewChiTiet_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var row = gridViewChiTiet.GetRow(e.RowHandle) as ChiTietPhieuNhap;
            if (row != null)
            {
                txtMaThuoc.Text = row.MaThuoc;
                txtTenThuoc.Text = row.TenThuoc;
                txtSoLo.Text = row.SoLo;
                txtNgaySX.Text = row.NgaySanXuat;
                txtHanDung.Text = row.HanDung;
                txtSoDKLH.Text = row.SoDKLH;
                txtSoLuong.Text = row.SoLuong.ToString();
                txtDonGia.Text = row.DonGia.ToString();
                txtDonViTinh.Text = row.DonViTinh;
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var list = gridControlChiTiet.DataSource as List<ChiTietPhieuNhap>;
            if (list == null || gridViewChiTiet.FocusedRowHandle < 0)
                return;

            var chiTiet = list[gridViewChiTiet.FocusedRowHandle];

            chiTiet.MaThuoc = txtMaThuoc.Text;
            chiTiet.TenThuoc = txtTenThuoc.Text;
            chiTiet.SoLo = txtSoLo.Text;
            chiTiet.NgaySanXuat = txtNgaySX.Text;
            chiTiet.HanDung = txtHanDung.Text;
            chiTiet.SoDKLH = txtSoDKLH.Text;
            chiTiet.SoLuong = decimal.TryParse(txtSoLuong.Text, out var sl) ? sl : 0;
            chiTiet.DonGia = decimal.TryParse(txtDonGia.Text, out var dg) ? dg : 0;
            chiTiet.DonViTinh = txtDonViTinh.Text;

            gridControlChiTiet.RefreshDataSource();
            gridViewChiTiet.BestFitColumns();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var list = gridControlChiTiet.DataSource as List<ChiTietPhieuNhap>;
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

        private async void btnUpdateImport_Click_1(object sender, EventArgs e)
        {
            var import = new PhieuNhap
            {
                MaPhieu = txtMaPhieu.Text,
                MaCoSo = txtMaCoSo.Text,
                NgayNhap = txtNgayNhap.Text,
                LoaiPhieuNhap = txtLoaiPhieuNhap.Text,
                GhiChu = txtGhiChu.Text,
                TenCoSoCungCap = txtCSCungCap.Text
            };

            var detail = new ChiTietPhieuNhap
            {
                MaThuoc = txtMaThuoc.Text,
                TenThuoc = txtTenThuoc.Text,
                SoLo = txtSoLo.Text,
                NgaySanXuat = txtNgaySX.Text,
                HanDung = txtHanDung.Text,
                SoDKLH = txtSoDKLH.Text,
                SoLuong = txtSoLuong.Value,
                DonGia = txtDonGia.Value,
                DonViTinh = txtDonViTinh.Text,
            };
            Dictionary<string, ChiTietPhieuNhap> chiTietMap = chiTietList
               .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
            await FirebaseHelper.UpdateImportAsync(import, chiTietMap);

            MessageBox.Show("Cập nhật phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            importInfor = import;
            detailInfor = detail;
            completeBool = true;
            this.Close();
        }
    }
}
