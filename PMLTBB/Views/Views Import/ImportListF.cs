using DevExpress.XtraEditors;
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
using PMLTBB.Support.Import;
using Force.DeepCloner;
using DevExpress.XtraGrid.Columns;
using PMLTBB.Support.AddMedicine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static PMLTBB.Model.Bill;
using PMLTBB.Model.Status;
using PMLTBB.Support.Export;

namespace PMLTBB.Views.Views_Import
{
    public partial class ImportListF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietPhieuNhap> chiTietList = new List<ChiTietPhieuNhap>();

        public ImportListF()
        {
            InitializeComponent();
            this.Load += ImportListF_Load;
            gridViewImport.Columns.Insert(0);
        }
        private async void ImportListF_Load(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();

            List<PhieuNhap> danhSach = await FirebaseHelper.LayDanhSachPhieuNhapAsync();
            gridImport.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();

            if (gridViewImport.Columns["STT"] == null)
            {
                GridColumn sttColumn = new GridColumn();
                sttColumn.Caption = "STT";
                sttColumn.FieldName = "STT";
                sttColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sttColumn.Visible = true;
                sttColumn.VisibleIndex = 0;
                gridViewImport.Columns.Insert(0, sttColumn);
            }
        }
        private void gridViewImport_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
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
            var importList = gridViewImport.DataSource as List<PhieuNhap>;
            if (importList == null)
            {
                importList = new List<PhieuNhap>();
            }
            var view = new AddImportF();
            view.StartPosition = FormStartPosition.CenterParent;
            view.ShowDialog();
            if (view.completeBool)
            {
                importList.Add(view.importInfor);
                gridImport.DataSource = importList;
                gridViewImport.BestFitColumns();
                StatusNhap log = new StatusNhap
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaPhieu = view.importInfor.MaPhieu,
                    Status = "1",
                    ThoiGian = DateTime.Now
                };

                await FirebaseHelper.StatusNhapAsync(log);
            }
        }

        private async void btnUpdate_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var import = gridViewImport.GetFocusedRow() as PhieuNhap;
            if (import == null) return;

            var chiTietList = await FirebaseHelper.LayChiTietPhieuNhapAsync(import.MaPhieu);
            if (chiTietList == null || chiTietList.Count == 0)
            {
                MessageBox.Show("Không tìm thấy chi tiết phiếu nhập.");
                return;
            }

            var detailList = chiTietList;

            var importList = gridViewImport.DataSource as List<PhieuNhap>;

            var view = new UpdateImportF();
            view.StartPosition = FormStartPosition.CenterParent;
            var importUp = import.DeepClone();
            var detailUp = detailList[0].DeepClone();

            view.updateData(importUp, detailList);
            view.ShowDialog();

            if (view.completeBool)
            {
                import = view.importInfor;
                var indexcheck = importList.FindLastIndex(tb => tb.MaPhieu == view.importInfor.MaPhieu);
                if (indexcheck < 0) return;

                importList[indexcheck] = view.importInfor;
                gridImport.DataSource = importList;
                gridViewImport.BestFitColumns();
            }
        }

        private async void btnDelete_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var phieuNhap = gridViewImport.GetFocusedRow() as PhieuNhap;
            if (phieuNhap == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa phiếu \"{phieuNhap.MaPhieu}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                phieuNhap.TrangThai = 0;
                Dictionary<string, ChiTietPhieuNhap> chiTietMap = chiTietList
               .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
                await FirebaseHelper.UpdateImportAsync(phieuNhap,chiTietMap);
                List<PhieuNhap> danhSach = await FirebaseHelper.LayDanhSachPhieuNhapAsync();
                gridImport.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
                gridViewImport.BestFitColumns();
                StatusNhap log = new StatusNhap
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaPhieu = phieuNhap.MaPhieu,
                    Status = "0",
                    ThoiGian = DateTime.Now
                };
                gridImport.Refresh();
                await FirebaseHelper.StatusNhapAsync(log);
            }
        }

        private async void btnView_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var phieuNhap = gridViewImport.GetFocusedRow() as PhieuNhap;
            if (phieuNhap == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Tải chi tiết thuốc trong phiếu nhập
            List<ChiTietPhieuNhap> chiTiet = await FirebaseHelper.LayChiTietPhieuNhapAsync(phieuNhap.MaPhieu);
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
            gridViewImport.RefreshData();
        }
        public List<PhieuNhap> DocExcelPhieuNhap(string filePath)
        {
            var danhSachPhieuNhap = new List<PhieuNhap>();
            var phieuNhapDict = new Dictionary<string, PhieuNhap>();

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

                if (!phieuNhapDict.TryGetValue(maPhieu, out PhieuNhap phieuNhap))
                {
                    // Tạo phiếu nhập mới
                    phieuNhap = new PhieuNhap
                    {
                        MaPhieu = maPhieu,
                        MaCoSo = (range.Cells[row, 2] as Excel.Range)?.Text,
                        NgayNhap = (range.Cells[row, 3] as Excel.Range)?.Text,
                        LoaiPhieuNhap = (range.Cells[row, 4] as Excel.Range)?.Text,
                        GhiChu = (range.Cells[row, 5] as Excel.Range)?.Text,
                        TenCoSoCungCap = (range.Cells[row, 6] as Excel.Range)?.Text,
                        TrangThai = 1,
                        ChiTiet = new Dictionary<string, ChiTietPhieuNhap>()
                    };

                    phieuNhapDict[maPhieu] = phieuNhap;
                }

                var chiTiet = new ChiTietPhieuNhap
                {
                    MaThuoc = (range.Cells[row, 7] as Excel.Range)?.Text,
                    TenThuoc = (range.Cells[row, 8] as Excel.Range)?.Text,
                    SoLo = (range.Cells[row, 9] as Excel.Range)?.Text,
                    NgaySanXuat = (range.Cells[row, 10] as Excel.Range)?.Text,
                    HanDung = (range.Cells[row, 11] as Excel.Range)?.Text,
                    SoDKLH = (range.Cells[row, 12] as Excel.Range)?.Text,
                    SoLuong = decimal.TryParse((range.Cells[row, 13] as Excel.Range)?.Text, out decimal sl) ? sl : 0,
                    DonGia = decimal.TryParse((range.Cells[row, 14] as Excel.Range)?.Text, out decimal dg) ? dg : 0,
                    DonViTinh = (range.Cells[row, 15] as Excel.Range)?.Text
                };

                string key = $"ct_{row - 1}";
                phieuNhap.ChiTiet.Add(key, chiTiet);
            }

            // Giải phóng tài nguyên Excel
            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return phieuNhapDict.Values.ToList();
        }


        private async void btnImportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 1. Đọc danh sách phiếu nhập từ file Excel
                        var danhSachPhieuNhap = DocExcelPhieuNhap(ofd.FileName);
                        MessageBox.Show($"Đã đọc {danhSachPhieuNhap.Count} phiếu nhập từ file Excel."); // 2. Gửi danh sách lên Firebase
                        await FirebaseHelper.DSPhieuNhap(danhSachPhieuNhap);

                        // 3. Lấy danh sách mới nhất từ Firebase
                        var danhSachTuFirebase = await FirebaseHelper.LayDanhSachPhieuNhapAsync();

                        // 4. Gán dữ liệu vào Grid
                        gridImport.DataSource = danhSachTuFirebase;

                        MessageBox.Show($"Đã cập nhật {danhSachTuFirebase.Count} phiếu nhập từ hệ thống.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi nhập Excel: {ex.Message}");
                    }
                }
            }
        }

        private void btnExample_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Tải file mẫu nhập phiếu nhập";
            saveDialog.FileName = "MauPhieuNhap.xlsx";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("PhieuNhapMau");

                    // Tiêu đề cột
                    ws.Cell(1, 1).Value = "Mã phiếu";
                    ws.Cell(1, 2).Value = "Mã cơ sở";
                    ws.Cell(1, 3).Value = "Ngày nhập";
                    ws.Cell(1, 4).Value = "Loại phiếu nhập";
                    ws.Cell(1, 5).Value = "Ghi chú";
                    ws.Cell(1, 6).Value = "Tên cơ sở cung cấp";
                    ws.Cell(1, 7).Value = "Mã thuốc";
                    ws.Cell(1, 8).Value = "Tên thuốc";
                    ws.Cell(1, 9).Value = "Số lô";
                    ws.Cell(1, 10).Value = "Ngày sản xuất";
                    ws.Cell(1, 11).Value = "Hạn dùng";
                    ws.Cell(1, 12).Value = "Số đăng ký lưu hành";
                    ws.Cell(1, 13).Value = "Số lượng";
                    ws.Cell(1, 14).Value = "Đơn giá";
                    ws.Cell(1, 15).Value = "Đơn vị tính";

                    // Dòng ví dụ
                    ws.Cell(2, 1).Value = "PN001";
                    ws.Cell(2, 2).Value = "DTPHN";
                    ws.Cell(2, 3).Value = "25/08/2025";
                    ws.Cell(2, 4).Value = "Nhập nội bộ";
                    ws.Cell(2, 5).Value = "Lô nhập đầu năm";
                    ws.Cell(2, 6).Value = "Công ty Dược ABC";
                    ws.Cell(2, 7).Value = "VN-12345-21";
                    ws.Cell(2, 8).Value = "Paracetamol 500mg";
                    ws.Cell(2, 9).Value = "LO1234";
                    ws.Cell(2, 10).Value = "01/07/2025";
                    ws.Cell(2, 11).Value = "01/07/2030";
                    ws.Cell(2, 12).Value = "SDK123456";
                    ws.Cell(2, 13).Value = "100";
                    ws.Cell(2, 14).Value = "3000";
                    ws.Cell(2, 15).Value = "Vỉ";

                    // Căn chỉnh độ rộng
                    ws.Columns().AdjustToContents();

                    workbook.SaveAs(saveDialog.FileName);
                }

                MessageBox.Show("Đã tạo file mẫu nhập phiếu nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Lưu dữ liệu ra Excel";
            saveDialog.FileName = "DanhSachPhieuXuat.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                gridViewImport.ExportToXlsx(saveDialog.FileName);
                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}