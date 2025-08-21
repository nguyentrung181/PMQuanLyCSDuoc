using DevExpress.XtraEditors;
using Force.DeepCloner;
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
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;

namespace PMLTBB.Views
{
    public partial class MedicineListF : DevExpress.XtraEditors.XtraForm
    {
        public MedicineListF()
        {
            InitializeComponent();
            this.Load += MedicineListF_Load;
            gridViewThuoc.Columns.Insert(0);
        }

        public async void MedicineListF_Load(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();

            List<Thuoc> danhSach = await FirebaseHelper.LayDanhSachThuocAsync();
            gridThuoc.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();

            if (gridViewThuoc.Columns["STT"] == null)
            {
                GridColumn sttColumn = new GridColumn();
                sttColumn.Caption = "STT";
                sttColumn.FieldName = "STT";
                sttColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sttColumn.Visible = true;
                sttColumn.VisibleIndex = 0;
                gridViewThuoc.Columns.Insert(0, sttColumn);
            }
        }

        private async void navAdd_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
        
            var thuocList = gridViewThuoc.DataSource as List<Thuoc>;
            if (thuocList == null)
            {
                thuocList = new List<Thuoc>();
            }
            var view = new AddMedicineF();
            view.StartPosition = FormStartPosition.CenterParent;
            view.ShowDialog();
            if (view.completeBool)
            {
                thuocList.Add(view.thuocInfor);
                gridThuoc.DataSource = thuocList;
                gridViewThuoc.BestFitColumns();
                StatusThuoc log = new StatusThuoc
                {
                    TaiKhoan = SessionInfor.TaiKhoan,
                    SoDangKy = view.thuocInfor.SoDangKy,
                    TenThuoc = view.thuocInfor.TenThuoc,
                    Status = "1",
                    ThoiGian = DateTime.Now
                };
             
                await FirebaseHelper.StatusThuocAsync(log);
            }

        }
        private void btnUpdate_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var thuoc = gridViewThuoc.GetFocusedRow() as Thuoc;
            if (thuoc == null)
            {
                return;
            }

            var thuocList = gridViewThuoc.DataSource as List<Thuoc>;
            var view = new UpdateMedicineF();
            view.StartPosition = FormStartPosition.CenterParent;
            var thuocUp = thuoc.DeepClone();
            view.updateData(thuocUp);
            view.ShowDialog();
            if (view.completeBool)
            {
                thuoc = view.thuocInfor;
                var indexcheck = thuocList.FindLastIndex(tb => tb.SoDangKy == view.thuocInfor.SoDangKy);
                if (indexcheck < 0)
                    return;

                thuocList[indexcheck] = view.thuocInfor;
                gridThuoc.DataSource = thuocList;
                gridViewThuoc.BestFitColumns();
            }
        }

        private async void btnDeletee_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var thuoc = gridViewThuoc.GetFocusedRow() as Thuoc;
            if (thuoc == null)
            {
                MessageBox.Show("Vui lòng chọn một loại thuốc để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa thuốc \"{thuoc.TenThuoc}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                thuoc.TrangThai = 0;
                await FirebaseHelper.UpdateMedicineAsync(thuoc);
                List<Thuoc> danhSach = await FirebaseHelper.LayDanhSachThuocAsync();
                gridThuoc.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
                gridViewThuoc.BestFitColumns();
                StatusThuoc log = new StatusThuoc
                {
                    TaiKhoan = SessionInfor.TaiKhoan, 
                    SoDangKy = thuoc.SoDangKy,
                    TenThuoc = thuoc.TenThuoc,
                    Status = "0",
                    ThoiGian = DateTime.Now
                };

                await FirebaseHelper.StatusThuocAsync(log);
            }
        }

        private void btnView_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var thuoc = gridViewThuoc.GetFocusedRow() as Thuoc;
            if (thuoc == null)
            {
                MessageBox.Show("Vui lòng chọn một loại thuốc để xem thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var view = new ViewMedicineF();
            view.StartPosition = FormStartPosition.CenterParent;
            view.LoadThuoc(thuoc);  // Gửi dữ liệu thuốc cần xem
            view.ShowDialog();
        }
        private void btnReload_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            gridViewThuoc.RefreshData();
        }

        private void gridViewThuoc_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.ListSourceRowIndex >= 0)
            {
                e.DisplayText = (e.ListSourceRowIndex + 1).ToString();
            }
        }
        public List<Thuoc> DocExcel(string filePath)
        {
            var danhSach = new List<Thuoc>();

            // Kiểm tra nếu file không tồn tại
            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException($"Không tìm thấy file Excel tại: {filePath}");

            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
            Excel._Worksheet worksheet = workbook.Sheets[1];
            Excel.Range range = worksheet.UsedRange;


            int rowCount = range.Rows.Count;

            for (int row = 2; row <= rowCount; row++)
            {
                string maCoSo = (range.Cells[row, 1] as Excel.Range)?.Text;
                string tenThuoc = (range.Cells[row, 2] as Excel.Range)?.Text;
                string soDangKy = (range.Cells[row, 3] as Excel.Range)?.Text;
                string tenHoatChat = (range.Cells[row, 4] as Excel.Range)?.Text;
                string nongDoHamLuong = (range.Cells[row, 5] as Excel.Range)?.Text;
                string quyCachDongGoi = (range.Cells[row, 6] as Excel.Range)?.Text;
                string hangSanXuat = (range.Cells[row, 7] as Excel.Range)?.Text;
                string nuocSanXuat = (range.Cells[row, 8] as Excel.Range)?.Text; 
                string donViTinh = (range.Cells[row, 9] as Excel.Range)?.Text;
                string dangBaoChe = (range.Cells[row, 10] as Excel.Range)?.Text; 
                string donViDongGoiNhoNhat = (range.Cells[row, 11] as Excel.Range)?.Text;
                string giaKeKhaiText = (range.Cells[row, 12] as Excel.Range)?.Text;
                string giaBanBuonText = (range.Cells[row, 13] as Excel.Range)?.Text;
                string nhaNhapKhau = (range.Cells[row, 14] as Excel.Range)?.Text;

                decimal giaKeKhai = 0, giaBanBuon = 0;
                decimal.TryParse(giaKeKhaiText, out giaKeKhai);
                decimal.TryParse(giaBanBuonText, out giaBanBuon);


                    danhSach.Add(new Thuoc
                    {
                        MaCoSo = maCoSo,
                        TenThuoc = tenThuoc,
                        SoDangKy = soDangKy,
                        TenHoatChat = tenHoatChat,
                        NongDoHamLuong = nongDoHamLuong,
                        QuyCachDongGoi = quyCachDongGoi,
                        HangSanXuat = hangSanXuat,
                        NuocSanXuat = nuocSanXuat,
                        DonViTinh = donViTinh,
                        DangBaoChe = dangBaoChe,
                        DonViDongGoiNhoNhat = donViDongGoiNhoNhat,
                        GiaKeKhai = giaKeKhai,
                        GiaBanBuon = giaBanBuon,
                        NhaNhapKhau = nhaNhapKhau,

                    });
                
            }

            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return danhSach;
        }
        private async void btnImportExcel_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // 1. Đọc danh sách thuốc từ file Excel
                    var danhSach = DocExcel(ofd.FileName);
                    MessageBox.Show($"Đã đọc {danhSach.Count} thuốc từ file Excel.");
                    // 2. Gửi danh sách thuốc lên Firebase
                    await FirebaseHelper.DSMedicine(danhSach);

                    // 3. Lấy danh sách thuốc từ Firebase (cập nhật mới nhất)
                    var danhSachTuFirebase = await FirebaseHelper.LayDanhSachThuoc();

                    // 4. Gán dữ liệu lên lưới hiển thị
                    gridThuoc.DataSource = danhSachTuFirebase;
                    MessageBox.Show($"Đã cập nhật {danhSachTuFirebase.Count} thuốc từ hệ thống.");

                }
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
                gridViewThuoc.ExportToXlsx(saveDialog.FileName);
                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    var ws = workbook.Worksheets.Add("ThuocMau");

                    // Tiêu đề cột
                    ws.Cell(1, 1).Value = "Tên thuốc";
                    ws.Cell(1, 2).Value = "Số đăng ký";
                    ws.Cell(1, 3).Value = "Tên hoạt chất";
                    ws.Cell(1, 4).Value = "Nồng độ hàm lượng";
                    ws.Cell(1, 5).Value = "Quy cách đóng gói";
                    ws.Cell(1, 6).Value = "Hãng sản xuất";
                    ws.Cell(1, 7).Value = "Nước sản xuất";
                    ws.Cell(1, 8).Value = "Đơn vị tính";
                    ws.Cell(1, 9).Value = "Dạng bào chế";
                    ws.Cell(1, 10).Value = "Đơn vị đóng gói nhỏ nhất";
                    ws.Cell(1, 11).Value = "Giá kê khai";
                    ws.Cell(1, 12).Value = "Giá bán buôn";
                    ws.Cell(1, 13).Value = "Nhà nhập khẩu";

                    // Dòng ví dụ
                    ws.Cell(2, 1).Value = "Paracetamol 500mg";
                    ws.Cell(2, 2).Value = "VN-12345-21";
                    ws.Cell(2, 3).Value = "Paracetamol";
                    ws.Cell(2, 4).Value = "500mg";
                    ws.Cell(2, 5).Value = "Hộp 10 vỉ x 10 viên";
                    ws.Cell(2, 6).Value = "CTY DƯỢC A";
                    ws.Cell(2, 7).Value = "Việt Nam";
                    ws.Cell(2, 8).Value = "Viên";
                    ws.Cell(2, 9).Value = "Viên nén";
                    ws.Cell(2, 10).Value = "Vỉ";
                    ws.Cell(2, 11).Value = 2000;
                    ws.Cell(2, 12).Value = 2200;
                    ws.Cell(2, 13).Value = "CTY NHẬP KHẨU B";

                    // Canh chỉnh
                    ws.Columns().AdjustToContents();
                    workbook.SaveAs(saveDialog.FileName);
                }

                MessageBox.Show("Đã tạo file mẫu nhập thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
