using PMLTBB.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMLTBB.Support.Export
{
    public partial class AddExportF : DevExpress.XtraEditors.XtraForm
    {
        public AddExportF()
        {
            InitializeComponent();
        }

        public PhieuXuat exportInfor;
        public bool completeBool;
        List<ChiTietPhieuXuat> chiTietList = new List<ChiTietPhieuXuat>();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMaPhieu.Text == "")
            {
                MessageBox.Show("Không được để trống!");
                return;
            }
            ChiTietPhieuXuat chiTiet = new ChiTietPhieuXuat
            {
                
                MaThuoc = txtMaThuoc.Text,
                TenThuoc = txtTenThuoc.Text,
                SoLo = txtSoLo.Text,
                NgaySanXuat = txtNgaySanXuat.Text,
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
            txtNgaySanXuat.Text = "";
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

        private async void btnAddExport_Click(object sender, EventArgs e)
        {
            if (chiTietList.Count == 0)
            {
                MessageBox.Show("Bạn chưa nhập thông tin nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PhieuXuat phieuXuat = new PhieuXuat
            {
                MaPhieu = txtMaPhieu.Text.Trim(),
                MaCoSo = txtMaCoSo.Text.Trim(),
                NgayXuat = txtNgayXuat.Text.Trim(),
                LoaiPhieuXuat = txtLoaiPhieuXuat.Text.Trim(),
                GhiChu = txtGhiChu.Text.Trim(),
                MaCoSoNhan = txtMaCoSoNhan.Text.Trim(),
                TenCoSoNhan = txtTenCoSoNhan.Text.Trim(),
            };

            Dictionary<string, ChiTietPhieuXuat> chiTietMap = chiTietList
                .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời

            await FirebaseHelper.AddExportAsync(phieuXuat, chiTietMap);

            MessageBox.Show("Thêm phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            exportInfor = phieuXuat;
            completeBool = true;
            this.Close();
        }
        private void gridViewChiTiet_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var row = gridViewChiTiet.GetRow(e.RowHandle) as ChiTietPhieuXuat;
            if (row != null)
            {
                txtMaThuoc.Text = row.MaThuoc;
                txtTenThuoc.Text = row.TenThuoc;
                txtSoLo.Text = row.SoLo;
                txtNgaySanXuat.Text = row.NgaySanXuat;
                txtHanDung.Text = row.HanDung;
                txtSoDKLH.Text = row.SoDKLH;
                txtSoLuong.Text = row.SoLuong.ToString();
                txtDonGia.Text = row.DonGia.ToString();
                txtDonViTinh.Text = row.DonViTinh;
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
                var list = gridControlChiTiet.DataSource as List<ChiTietPhieuXuat>;
                if (list == null || gridViewChiTiet.FocusedRowHandle < 0)
                    return;

                var chiTiet = list[gridViewChiTiet.FocusedRowHandle];

                chiTiet.MaThuoc = txtMaThuoc.Text;
                chiTiet.TenThuoc = txtTenThuoc.Text;
                chiTiet.SoLo = txtSoLo.Text;
                chiTiet.NgaySanXuat = txtNgaySanXuat.Text;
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
            var list = gridControlChiTiet.DataSource as List<ChiTietPhieuXuat>;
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
