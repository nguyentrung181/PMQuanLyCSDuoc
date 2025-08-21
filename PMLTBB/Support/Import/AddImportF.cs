using DevExpress.XtraGrid;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace PMLTBB.Support.Import
{
    public partial class AddImportF : DevExpress.XtraEditors.XtraForm
    {
        public AddImportF()
        {
            InitializeComponent();
        }
        public PhieuNhap importInfor;
        public bool completeBool;
        List<ChiTietPhieuNhap> chiTietList = new List<ChiTietPhieuNhap>();
        private void btnAdd1_Click(object sender, EventArgs e)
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

        private async void btnAddImport_Click(object sender, EventArgs e)
        {
            if (chiTietList.Count == 0)
            {
                MessageBox.Show("Bạn chưa nhập thông tin nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PhieuNhap phieuNhap = new PhieuNhap
            {
                MaPhieu = txtMaPhieu.Text.Trim(),
                MaCoSo = txtMaCoSo.Text.Trim(),
                NgayNhap = txtNgayNhap.Text.Trim(),
                LoaiPhieuNhap = txtLoaiPhieuNhap.Text.Trim(),
                GhiChu = txtGhiChu.Text.Trim(),
                TenCoSoCungCap = txtCSCungCap.Text.Trim(),
            };

            Dictionary<string, ChiTietPhieuNhap> chiTietMap = chiTietList
                .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời

            await FirebaseHelper.AddImportAsync(phieuNhap, chiTietMap);

            MessageBox.Show("Thêm phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            importInfor = phieuNhap;
            completeBool = true;
            this.Close();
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
    }
}
