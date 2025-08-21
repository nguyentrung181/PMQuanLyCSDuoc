using PMLTBB.Model;
using PMLTBB.Support.Import;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMLTBB.Support.Export;
using Force.DeepCloner;
using DevExpress.XtraGrid.Columns;
using PMLTBB.Support.AddMedicine;
using Excel = Microsoft.Office.Interop.Excel;

namespace PMLTBB.Views.Views_Export
{
    public partial class ExportListF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietPhieuXuat> chiTietList = new List<ChiTietPhieuXuat>();

        public ExportListF()
        {
            InitializeComponent();
            this.Load += ExportListF_Load;
            gridViewExport.Columns.Insert(0);
        }
        private async void ExportListF_Load(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();

            List<PhieuXuat> danhSach = await FirebaseHelper.LayDanhSachPhieuXuatAsync();

            gridExport.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();

            if (gridViewExport.Columns["STT"] == null)
            {
                GridColumn sttColumn = new GridColumn();
                sttColumn.Caption = "STT";
                sttColumn.FieldName = "STT";
                sttColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sttColumn.Visible = true;
                sttColumn.VisibleIndex = 0;
                gridViewExport.Columns.Insert(0, sttColumn);
            }
        }
        private void gridViewExport_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.ListSourceRowIndex >= 0)
            {
                e.DisplayText = (e.ListSourceRowIndex + 1).ToString();
            }
        }
        private void gridViewChiTiet_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.ListSourceRowIndex >= 0)
            {
                e.DisplayText = (e.ListSourceRowIndex + 1).ToString();
            }
        }
        private async void btnAdd_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var exportList = gridViewExport.DataSource as List<PhieuXuat>;
            if (exportList == null)
            {
                exportList = new List<PhieuXuat>();
            }
            var view = new AddExportF();
            view.StartPosition = FormStartPosition.CenterParent;
            view.ShowDialog();
            if (view.completeBool)
            {
                exportList.Add(view.exportInfor);
                gridExport.DataSource = exportList;
                gridViewExport.BestFitColumns();
                StatusXuat log = new StatusXuat
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaPhieu = view.exportInfor.MaPhieu,
                    Status = "1",
                    ThoiGian = DateTime.Now
                };

                await FirebaseHelper.StatusXuatAsync(log);

            }
        }

        private async void btnUpdate_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var export = gridViewExport.GetFocusedRow() as PhieuXuat;
            if (export == null) return;

            var chiTietList = await FirebaseHelper.LayChiTietPhieuXuatAsync(export.MaPhieu);
            if (chiTietList == null || chiTietList.Count == 0)
            {
                MessageBox.Show("Không tìm thấy chi tiết phiếu xuất.");
                return;
            }

            var detailList = chiTietList;

            var exportList = gridViewExport.DataSource as List<PhieuXuat>;

            var view = new UpdateExportF();
            view.StartPosition = FormStartPosition.CenterParent;
            var exportUp = export.DeepClone();
            var detailUp = detailList[0].DeepClone();

            view.updateData(exportUp, detailList);
            view.ShowDialog();

            if (view.completeBool)
            {
                export = view.exportInfor;
                var indexcheck = exportList.FindLastIndex(tb => tb.MaPhieu == view.exportInfor.MaPhieu);
                if (indexcheck < 0) return;

                exportList[indexcheck] = view.exportInfor;
                gridExport.DataSource = exportList;
                gridViewExport.BestFitColumns();
            }
        }

        private async void btnDelete_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var phieuXuat = gridViewExport.GetFocusedRow() as PhieuXuat;
            if (phieuXuat == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa phiếu \"{phieuXuat.MaPhieu}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                phieuXuat.TrangThai = 0;
                Dictionary<string, ChiTietPhieuXuat> chiTietMap = chiTietList
               .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
                await FirebaseHelper.UpdateExportAsync(phieuXuat,chiTietMap);
                List<PhieuXuat> danhSach = await FirebaseHelper.LayDanhSachPhieuXuatAsync();
                gridExport.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
                gridViewExport.BestFitColumns();
                StatusXuat log = new StatusXuat
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaPhieu = phieuXuat.MaPhieu,
                    Status = "0",
                    ThoiGian = DateTime.Now
                };
                gridExport.Refresh();
                await FirebaseHelper.StatusXuatAsync(log);
            }
        }

        private async void btnView_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var phieuXuat = gridViewExport.GetFocusedRow() as PhieuXuat;
            if (phieuXuat == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Tải chi tiết thuốc trong phiếu nhập
            List<ChiTietPhieuXuat> chiTiet = await FirebaseHelper.LayChiTietPhieuXuatAsync(phieuXuat.MaPhieu);
            gridControlChiTiet.DataSource = chiTiet;
            gridViewChiTiet.BestFitColumns();
            if (gridViewChiTiet.Columns["STT"] == null)
            {
                GridColumn sttColumn = new GridColumn();
                sttColumn.Caption = "STT";
                sttColumn.FieldName = "STT";
                sttColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sttColumn.Visible = true;
                sttColumn.VisibleIndex = 0;
                gridViewChiTiet.Columns.Insert(0, sttColumn);
            }
        }

        private void btnReload_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            gridViewExport.RefreshData();
        }

        public List<PhieuXuat> DocExcelPhieuXuat(string filePath)
        {
            var danhSachPhieuXuat = new List<PhieuXuat>();
            var phieuXuatDict = new Dictionary<string, PhieuXuat>();
            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            Excel._Worksheet worksheet = workbook.Sheets[1];
            Excel.Range range = worksheet.UsedRange;
            int rowCount = range.Rows.Count;

            for (int row = 2; row <= rowCount; row++)
            {
                string maPhieu = (range.Cells[row, 1] as Excel.Range)?.Text;

                if (string.IsNullOrWhiteSpace(maPhieu))
                    continue;

                if (!phieuXuatDict.TryGetValue(maPhieu, out PhieuXuat phieuXuat))
                {
                    // Tạo phiếu xuất mới từ dòng đầu tiên có mã phiếu này
                    phieuXuat = new PhieuXuat
                    {
                        MaPhieu = maPhieu,
                        MaCoSo = (range.Cells[row, 2] as Excel.Range)?.Text,
                        NgayXuat = (range.Cells[row, 3] as Excel.Range)?.Text,
                        LoaiPhieuXuat = (range.Cells[row, 4] as Excel.Range)?.Text,
                        GhiChu = (range.Cells[row, 5] as Excel.Range)?.Text,
                        MaCoSoNhan = (range.Cells[row, 6] as Excel.Range)?.Text,
                        TenCoSoNhan = (range.Cells[row, 7] as Excel.Range)?.Text,
                        ChiTiet = new Dictionary<string, ChiTietPhieuXuat>()
                    };

                    phieuXuatDict[maPhieu] = phieuXuat;
                }

                var chiTiet = new ChiTietPhieuXuat
                {
                    MaThuoc = (range.Cells[row, 8] as Excel.Range)?.Text,
                    TenThuoc = (range.Cells[row, 9] as Excel.Range)?.Text,
                    SoLo = (range.Cells[row, 10] as Excel.Range)?.Text,
                    NgaySanXuat = (range.Cells[row, 11] as Excel.Range)?.Text,
                    HanDung = (range.Cells[row, 12] as Excel.Range)?.Text,
                    SoDKLH = (range.Cells[row, 13] as Excel.Range)?.Text,
                    SoLuong = decimal.TryParse((range.Cells[row, 14] as Excel.Range)?.Text, out decimal sl) ? sl : 0,
                    DonGia = decimal.TryParse((range.Cells[row, 15] as Excel.Range)?.Text, out decimal dg) ? dg : 0,
                    DonViTinh = (range.Cells[row, 16] as Excel.Range)?.Text
                };

                string key = $"ct_{row - 1}";
                phieuXuat.ChiTiet.Add(key, chiTiet);
            }

            // Giải phóng tài nguyên
            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return phieuXuatDict.Values.ToList();
        }

        private async void btnImportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 1. Đọc danh sách phiếu xuất từ file Excel
                        var danhSach = DocExcelPhieuXuat(ofd.FileName);
                        MessageBox.Show($"Đã đọc {danhSach.Count} phiếu xuất từ file Excel.");
                        // 2. Gửi danh sách phiếu xuất lên Firebase
                        await FirebaseHelper.DSPhieuXuat(danhSach);

                        // 3. Lấy danh sách phiếu xuất từ Firebase (cập nhật mới nhất)
                        var danhSachTuFirebase = await FirebaseHelper.LayDanhSachPhieuXuatAsync();

                        // 4. Gán dữ liệu lên lưới hiển thị (nếu có DataGrid/Control tương ứng)
                        gridExport.DataSource = danhSachTuFirebase;
                        MessageBox.Show($"Đã cập nhật {danhSachTuFirebase.Count} phiếu xuất từ hệ thống.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnExample_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Tải file mẫu nhập phiếu xuất";
            saveDialog.FileName = "MauPhieuXuat.xlsx";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("PhieuXuatMau");

                    // Tiêu đề cột
                    ws.Cell(1, 1).Value = "Mã phiếu";
                    ws.Cell(1, 2).Value = "Mã cơ sở xuất";
                    ws.Cell(1, 3).Value = "Ngày xuất";
                    ws.Cell(1, 4).Value = "Loại phiếu xuất";
                    ws.Cell(1, 5).Value = "Ghi chú";
                    ws.Cell(1, 6).Value = "Mã cơ sở nhận";
                    ws.Cell(1, 7).Value = "Tên cơ sở nhận";
                    ws.Cell(1, 8).Value = "Mã thuốc";
                    ws.Cell(1, 9).Value = "Tên thuốc";
                    ws.Cell(1, 10).Value = "Số lô";
                    ws.Cell(1, 11).Value = "Ngày sản xuất";
                    ws.Cell(1, 12).Value = "Hạn dùng";
                    ws.Cell(1, 13).Value = "Số đăng ký lưu hành";
                    ws.Cell(1, 14).Value = "Số lượng";
                    ws.Cell(1, 15).Value = "Đơn giá";
                    ws.Cell(1, 16).Value = "Đơn vị tính";

                    // Dòng ví dụ
                    ws.Cell(2, 1).Value = "PX001";
                    ws.Cell(2, 2).Value = "DTPHN";
                    ws.Cell(2, 3).Value = "26/08/2025";
                    ws.Cell(2, 4).Value = "Xuất nội bộ";
                    ws.Cell(2, 5).Value = "Xuất chuyển kho";
                    ws.Cell(2, 6).Value = "CS001";
                    ws.Cell(2, 7).Value = "Trạm Y tế Quận 1";
                    ws.Cell(2, 8).Value = "VN-54321-21";
                    ws.Cell(2, 9).Value = "Aspirin 100mg";
                    ws.Cell(2, 10).Value = "LO5678";
                    ws.Cell(2, 11).Value = "10/07/2025";
                    ws.Cell(2, 12).Value = "10/07/2030";
                    ws.Cell(2, 13).Value = "SDK987654";
                    ws.Cell(2, 14).Value = "50";
                    ws.Cell(2, 15).Value = "2000";
                    ws.Cell(2, 16).Value = "Hộp";

                    ws.Columns().AdjustToContents();
                    workbook.SaveAs(saveDialog.FileName);
                }

                MessageBox.Show("Đã tạo file mẫu nhập phiếu xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Lưu dữ liệu ra Excel";
            saveDialog.FileName = "DanhSachMedicineOptions.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                gridViewExport.ExportToXlsx(saveDialog.FileName);
                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
