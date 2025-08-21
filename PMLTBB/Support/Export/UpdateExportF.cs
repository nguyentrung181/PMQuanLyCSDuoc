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
    public partial class UpdateExportF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietPhieuXuat> chiTietList = new List<ChiTietPhieuXuat>();

        public UpdateExportF()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.UpdateExportF_Load);
            gridControlChiTiet.DataSource = chiTietList;
        }
      
        public PhieuXuat exportInfor;
        public ChiTietPhieuXuat detailInfor;
        public bool completeBool;
        public List<ChiTietPhieuXuat> ListChiTietPhieu { get; set; }

        private void UpdateExportF_Load(object sender, EventArgs e)
        {

            txtMaPhieu.ReadOnly = true;

            if (exportInfor != null && detailInfor != null)
            {
                updateData(exportInfor, ListChiTietPhieu);
            }
        }
        public void updateData(PhieuXuat export, List<ChiTietPhieuXuat> listDetail)
        {
            this.exportInfor = export;
            this.ListChiTietPhieu = listDetail;

            txtMaPhieu.Text = export.MaPhieu;
            txtMaCoSo.Text = export.MaCoSo;
            txtNgayXuat.Text = export.NgayXuat;
            txtLoaiPhieuXuat.Text = export.LoaiPhieuXuat;
            txtGhiChu.Text = export.GhiChu;
            txtMaCoSoNhan.Text = export.MaCoSoNhan;
            txtTenCoSoNhan.Text = export.TenCoSoNhan;

            gridControlChiTiet.DataSource = ListChiTietPhieu;
            gridViewChiTiet.BestFitColumns();

            if (ListChiTietPhieu.Count > 0)
            {
                var detail = ListChiTietPhieu[0];
                txtMaThuoc.Text = detail.MaThuoc;
                txtTenThuoc.Text = detail.TenThuoc;
                txtSoLo.Text = detail.SoLo;
                txtNgaySanXuat.Text = detail.NgaySanXuat;
                txtHanDung.Text = detail.HanDung;
                txtSoDKLH.Text = detail.SoDKLH;
                txtSoLuong.Value = detail.SoLuong;
                txtDonGia.Value = detail.DonGia;
                txtDonViTinh.Text = detail.DonViTinh;
            }
            chiTietList = new List<ChiTietPhieuXuat>(listDetail);
        }

        private async void btnUpdateExport_Click(object sender, EventArgs e)
        {
            var export = new PhieuXuat
            {
                MaPhieu = txtMaPhieu.Text,
                MaCoSo = txtMaCoSo.Text,
                NgayXuat = txtNgayXuat.Text,
                LoaiPhieuXuat = txtLoaiPhieuXuat.Text,
                GhiChu = txtGhiChu.Text,
                TenCoSoNhan = txtTenCoSoNhan.Text,
                MaCoSoNhan = txtMaCoSoNhan.Text,
            };
            var detail = new ChiTietPhieuXuat {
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
            Dictionary<string, ChiTietPhieuXuat> chiTietMap = chiTietList
               .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
            await FirebaseHelper.UpdateExportAsync(export,chiTietMap);
            MessageBox.Show("Cập nhật phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            exportInfor = export;
            detailInfor = detail;
            completeBool = true;
            this.Close();
        }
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
                txtSoLuong.Value = row.SoLuong;
                txtDonGia.Value = row.DonGia;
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

        private async void btnUpdateExport_Click_1(object sender, EventArgs e)
        {
            var export = new PhieuXuat
            {
                MaPhieu = txtMaPhieu.Text,
                MaCoSo = txtMaCoSo.Text,
                NgayXuat = txtNgayXuat.Text,
                LoaiPhieuXuat = txtLoaiPhieuXuat.Text,
                GhiChu = txtGhiChu.Text,
                TenCoSoNhan = txtTenCoSoNhan.Text,
                MaCoSoNhan = txtMaCoSoNhan.Text
            };

            var detail = new ChiTietPhieuXuat
            {
                MaThuoc = txtMaThuoc.Text,
                TenThuoc = txtTenThuoc.Text,
                SoLo = txtSoLo.Text,
                NgaySanXuat = txtNgaySanXuat.Text,
                HanDung = txtHanDung.Text,
                SoDKLH = txtSoDKLH.Text,
                SoLuong = txtSoLuong.Value,
                DonGia = txtDonGia.Value,
                DonViTinh = txtDonViTinh.Text,
            };
            Dictionary<string, ChiTietPhieuXuat> chiTietMap = chiTietList
               .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
            await FirebaseHelper.UpdateExportAsync(export, chiTietMap);

            MessageBox.Show("Cập nhật phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            exportInfor = export;
            detailInfor = detail;
            completeBool = true;
            this.Close();
        
        }
    }
}
