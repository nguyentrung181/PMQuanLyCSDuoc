using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMLTBB.Support;
using PMLTBB.Support.MedicineMana;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using DevExpress.XtraGrid;
using Newtonsoft.Json;
using DevExpress.XtraGrid.Columns;
using PMLTBB.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using PMLTBB.Views;
using PMLTBB.Support.AddMedicine;
using static PMLTBB.Model.Bill;
using PMLTBB.Model.Status;
using Force.DeepCloner;
using PMLTBB.Support.Import;
using PMLTBB.Support.Bill;
using Excel = Microsoft.Office.Interop.Excel;

namespace PMLTBB.Views.Views_Bill
{
    public partial class BillListF : DevExpress.XtraEditors.XtraForm
    {
        List<ChiTietHoaDon> chiTietList = new List<ChiTietHoaDon>();

        public BillListF()
        {
            InitializeComponent();
            this.Load += BillListF_Load;
            gridViewHoaDon.Columns.Insert(0);
        }
        public async void BillListF_Load(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();

            List<HoaDon> danhSach = await FirebaseHelper.LayDanhSachHoaDonAsync();
            gridControlHoaDon.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
            gridViewChiTiet.CustomColumnDisplayText += gridViewChiTiet_CustomColumnDisplayText;
            gridViewHoaDon.CustomColumnDisplayText += gridViewHoaDon_CustomColumnDisplayText;
            if (gridViewHoaDon.Columns["STT"] == null)
            {
                GridColumn sttColumn = new GridColumn();
                sttColumn.Caption = "STT";
                sttColumn.FieldName = "STT";
                sttColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sttColumn.Visible = true;
                sttColumn.VisibleIndex = 0;
                gridViewHoaDon.Columns.Insert(0, sttColumn);
            }
        }
        private void gridViewHoaDon_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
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
            var hoaDonList = gridViewHoaDon.DataSource as List<HoaDon>;
            if (hoaDonList == null)
            {
                hoaDonList = new List<HoaDon>();
            }

            var view = new AddBillF();
            view.StartPosition = FormStartPosition.CenterParent;
            view.ShowDialog();

            if (view.completeBool)  // Biến này bạn cần tạo trong AddBillF nếu chưa có
            {
                hoaDonList.Add(view.hoaDonInfor);  // billInfor là thông tin hóa đơn đã nhập
                gridControlHoaDon.DataSource = hoaDonList;
                gridViewHoaDon.BestFitColumns();

                // Nếu cần lưu nhật ký:
                StatusBill log = new StatusBill
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaHoaDon = view.hoaDonInfor.MaHoaDon,
                    Status = "1",
                    ThoiGian = DateTime.Now
                };

                await FirebaseHelper.StatusBillAsync(log);
            }
        }
        private async void btnUpdate_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var hoaDon = gridViewHoaDon.GetFocusedRow() as HoaDon;
            if (hoaDon == null) return;

            var chiTietList = await FirebaseHelper.LayChiTietHoaDonAsync(hoaDon.MaHoaDon);
            if (chiTietList == null || chiTietList.Count == 0)
            {
                MessageBox.Show("Không tìm thấy chi tiết hóa đơn.");
                return;
            }

            var detailList = chiTietList;

            var hoaDonList = gridViewHoaDon.DataSource as List<HoaDon>;

            var view = new Support.Bill.UpdateBillF();
            view.StartPosition = FormStartPosition.CenterParent;
            var hoaDonUp = hoaDon.DeepClone();
            var detailUp = detailList[0].DeepClone();

            view.updateData(hoaDonUp, detailList);
            view.ShowDialog();

            if (view.completeBool)
            {
                hoaDon = view.billInfor;
                var indexcheck = hoaDonList.FindLastIndex(tb => tb.MaHoaDon == view.billInfor.MaHoaDon);
                if (indexcheck < 0) return;

                hoaDonList[indexcheck] = view.billInfor;
                gridControlHoaDon.DataSource = hoaDonList;
                gridViewHoaDon.BestFitColumns();
            }
        }
        private async void btnView_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var hoaDon = gridViewHoaDon.GetFocusedRow() as HoaDon;
            if (hoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Lấy thông tin chi tiết
            var chiTiet = await FirebaseHelper.LayChiTietHoaDonAsync(hoaDon.MaHoaDon);

            gridControlChiTiet.DataSource = hoaDon.ChiTiet?.Values.ToList();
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

        private async void btnDelete_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var hoaDon = gridViewHoaDon.GetFocusedRow() as HoaDon;
            if (hoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa hóa đơn \"{hoaDon.MaHoaDon}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                Dictionary<string, ChiTietHoaDon> chiTietMap = chiTietList
                .ToDictionary(ct => ct.MaThuoc + "_" + Guid.NewGuid().ToString().Substring(0, 6)); // Khóa tạm thời
                hoaDon.TrangThai = 0;
                await FirebaseHelper.UpdateBillAsync(hoaDon,chiTietMap);
                List<HoaDon> danhSach = await FirebaseHelper.LayDanhSachHoaDonAsync();
                gridControlHoaDon.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
                gridViewHoaDon.BestFitColumns();
                StatusBill log = new StatusBill
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    MaHoaDon = hoaDon.MaHoaDon,
                    Status = "0",
                    ThoiGian = DateTime.Now
                };
                gridControlHoaDon.Refresh();
                await FirebaseHelper.StatusBillAsync(log);
            }
        }

        private async void btnPrint_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var hoaDon = gridViewHoaDon.GetFocusedRow() as HoaDon;
            if (hoaDon == null) return;

            var danhSachChiTiet = await FirebaseHelper.LayChiTietHoaDonAsync(hoaDon.MaHoaDon);

            var frmPrint = new BillPrintF(hoaDon, danhSachChiTiet);
            frmPrint.ShowDialog();
        }

        public List<HoaDon> DocExcelHoaDon(string filePath)
        {
            var danhSachHoaDon = new List<HoaDon>();
            var hoaDonDict = new Dictionary<string, HoaDon>();

            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            Excel._Worksheet worksheet = workbook.Sheets[1];
            Excel.Range range = worksheet.UsedRange;
            int rowCount = range.Rows.Count;

            for (int row = 2; row <= rowCount; row++)
            {
                string maHoaDon = (range.Cells[row, 1] as Excel.Range)?.Text;

                if (string.IsNullOrWhiteSpace(maHoaDon))
                    continue;

                if (!hoaDonDict.TryGetValue(maHoaDon, out HoaDon hoaDon))
                {
                    // Tạo hóa đơn mới từ dòng đầu tiên có mã hóa đơn này
                    hoaDon = new HoaDon
                    {
                        MaHoaDon = maHoaDon,
                        MaCoSo = (range.Cells[row, 2] as Excel.Range)?.Text,
                        MaDonThuocQuocGia = (range.Cells[row, 3] as Excel.Range)?.Text,
                        NgayBan = (range.Cells[row, 4] as Excel.Range)?.Text,
                        HoTenNguoiBan = (range.Cells[row, 5] as Excel.Range)?.Text,
                        HoTenKhachHang = (range.Cells[row, 6] as Excel.Range)?.Text,
                        MaCoSoMuaHang = (range.Cells[row, 7] as Excel.Range)?.Text,
                         ChiTiet = new Dictionary<string, ChiTietHoaDon>()
                    };

                    hoaDonDict[maHoaDon] = hoaDon;
                }

                var chiTiet = new ChiTietHoaDon
                {
                    MaThuoc = (range.Cells[row, 8] as Excel.Range)?.Text,
                    TenThuoc = (range.Cells[row, 9] as Excel.Range)?.Text,
                    SoLo = (range.Cells[row, 10] as Excel.Range)?.Text,
                    NgaySanXuat = (range.Cells[row, 11] as Excel.Range)?.Text,
                    HanDung = (range.Cells[row, 12] as Excel.Range)?.Text,
                    DonViTinh = (range.Cells[row, 13] as Excel.Range)?.Text,
                    HamLuong = (range.Cells[row, 14] as Excel.Range)?.Text,
                    SoDangKy = (range.Cells[row, 15] as Excel.Range)?.Text,
                    SoLuong = int.TryParse((range.Cells[row, 16] as Excel.Range)?.Text, out int sl) ? sl : 0,
                    DonGia = decimal.TryParse((range.Cells[row, 17] as Excel.Range)?.Text, out decimal dg) ? dg : 0,
                    ThanhTien = decimal.TryParse((range.Cells[row, 18] as Excel.Range)?.Text, out decimal tt) ? tt : 0,
                    TyLeQuyDoi = (range.Cells[row, 19] as Excel.Range)?.Text
                };

                string key = $"ct_{row - 1}";
                hoaDon.ChiTiet.Add(key, chiTiet);
            }

            // Giải phóng tài nguyên
            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return hoaDonDict.Values.ToList();
        }
        private async void btnImportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // 1. Đọc danh sách thuốc từ file Excel
                    var danhSach = DocExcelHoaDon(ofd.FileName);
                    MessageBox.Show($"Đã đọc {danhSach.Count} thuốc từ file Excel.");
                    // 2. Gửi danh sách thuốc lên Firebase
                    await FirebaseHelper.DSHoaDon(danhSach);

                    // 3. Lấy danh sách thuốc từ Firebase (cập nhật mới nhất)
                    var danhSachTuFirebase = await FirebaseHelper.LayDanhSachHoaDonAsync();

                    // 4. Gán dữ liệu lên lưới hiển thị
                    gridControlHoaDon.DataSource = danhSachTuFirebase;
                    MessageBox.Show($"Đã cập nhật {danhSachTuFirebase.Count} hóa đơn từ hệ thống.");

                }
            }
        }

        private void btnExample_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Tải file mẫu nhập thuốc";
            saveDialog.FileName = "MauNhapThuoc.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("HoaDonMau");

                    // Tiêu đề cột
                    ws.Cell(1, 1).Value = "Mã hóa đơn";
                    ws.Cell(1, 2).Value = "Mã cơ sở";
                    ws.Cell(1, 3).Value = "Mã đơn thuốc quốc gia";
                    ws.Cell(1, 4).Value = "Ngày bán";
                    ws.Cell(1, 5).Value = "Họ tên người bán";
                    ws.Cell(1, 6).Value = "Họ tên khách hàng";
                    ws.Cell(1, 7).Value = "Mã cơ sở mua hàng";
                    ws.Cell(1, 8).Value = "Mã thuốc";
                    ws.Cell(1, 9).Value = "Tên thuốc";
                    ws.Cell(1, 10).Value = "Số lô";
                    ws.Cell(1, 11).Value = "Ngày sản xuất";
                    ws.Cell(1, 12).Value = "Hạn dùng";
                    ws.Cell(1, 13).Value = "Đơn vị tính";
                    ws.Cell(1, 14).Value = "Hàm lượng";
                    ws.Cell(1, 15).Value = "Số đăng ký";
                    ws.Cell(1, 16).Value = "Số lượng";
                    ws.Cell(1, 17).Value = "Đơn giá";
                    ws.Cell(1, 18).Value = "Thành tiền";
                    ws.Cell(1, 19).Value = "Tỷ lệ quy đổi";
                    // Dòng ví dụ
                    ws.Cell(2, 1).Value = "HD001";
                    ws.Cell(2, 2).Value = "DTPHN";
                    ws.Cell(2, 3).Value = "VN-12345-21";
                    ws.Cell(2, 4).Value = "25/8/2025";
                    ws.Cell(2, 5).Value = "Nguyễn Văn A";
                    ws.Cell(2, 6).Value = "Nguyễn Thị B";
                    ws.Cell(2, 7).Value = "DTPHN";
                    ws.Cell(2, 8).Value = "VN-12345-21";
                    ws.Cell(2, 9).Value = "Paracetamol 500mg";
                    ws.Cell(2, 10).Value = "20AB";
                    ws.Cell(2, 11).Value = "25/8/2025";
                    ws.Cell(2, 12).Value = "25/8/2035";
                    ws.Cell(2, 13).Value = "Vỉ";
                    ws.Cell(2, 14).Value = "500mg";
                    ws.Cell(2, 15).Value = "DTP0123";
                    ws.Cell(2, 16).Value = "2";
                    ws.Cell(2, 17).Value = "40000";
                    ws.Cell(2, 18).Value = "80000";
                    ws.Cell(2, 19).Value = "2.5";

                    // Canh chỉnh
                    ws.Columns().AdjustToContents();
                    workbook.SaveAs(saveDialog.FileName);
                }

                MessageBox.Show("Đã tạo file mẫu nhập hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
