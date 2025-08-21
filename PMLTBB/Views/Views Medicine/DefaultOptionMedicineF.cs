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
using PMLTBB.Support.AddMedicine;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using static DevExpress.XtraEditors.Mask.MaskSettings;
using PMLTBB.Views;
using System.Configuration;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;


namespace PMLTBB.Views.Views_Medicine
{
    public partial class DefaultOptionMedicineF : DevExpress.XtraEditors.XtraForm
    {
        public DefaultOptionMedicineF()
        {
            InitializeComponent();
            this.gridControlOptions.Load += new System.EventHandler(this.gridControlOptions_Load);
            FirebaseHelper.InitializeFirebase();
        }

        private FirebaseHelper firebaseHelper = new FirebaseHelper();

        private async void gridControlOptions_Load(object sender, EventArgs e)
        {
            List<DefaultOptionMedicine> danhSach = await FirebaseHelper.LayDanhSachOptionsThuoc();

            if (danhSach != null && danhSach.Count > 0)
            {
                gridControlOptions.DataSource = danhSach;
                gridViewOptions.PopulateColumns();
                gridViewOptions.BestFitColumns();
                gridViewOptions.RefreshData();
            }
        }
        public List<DefaultOptionMedicine> DocExcel(string filePath)
        {
            var danhSach = new List<DefaultOptionMedicine>();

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
                string thuocTinh = (range.Cells[row, 1] as Excel.Range)?.Text;
                string giaTri = (range.Cells[row, 2] as Excel.Range)?.Text;

                if (!string.IsNullOrEmpty(thuocTinh) && !string.IsNullOrEmpty(giaTri))
                {
                    danhSach.Add(new DefaultOptionMedicine
                    {
                        ThuocTinh = thuocTinh,
                        GiaTri = giaTri
                    });
                }
            }

            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return danhSach;
        }

        private void btnAdd_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var optionList = gridViewOptions.DataSource as List<DefaultOptionMedicine>;
            if (optionList == null)
            {
                optionList = new List<DefaultOptionMedicine>();
            }
            var view = new AddMedicineOption();
            view.StartPosition = FormStartPosition.CenterParent;
            view.ShowDialog();
            if (view.completeBool)
            {
                optionList.Add(view.optionInfor);
                gridControlOptions.DataSource = optionList;
                gridViewOptions.BestFitColumns();
            }
        }

        private async void btnExcelImport_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var danhSach = DocExcel(ofd.FileName);

                    // Đẩy dữ liệu lên Firebase
                    await FirebaseHelper.DSMedicineOptions(danhSach);
                    var danhSachTuFirebase = await FirebaseHelper.LayDanhSachOptionsThuoc();

                    // Gán dữ liệu lên grid từ Firebase
                    gridControlOptions.DataSource = danhSachTuFirebase;
                }
            }
        }

        private void btnExxport_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel Files|*.xlsx";
            saveDialog.Title = "Lưu dữ liệu ra Excel";
            saveDialog.FileName = "DanhSachMedicineOptions.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                gridViewOptions.ExportToXlsx(saveDialog.FileName);
                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_ElementClick(object sender, DevExpress.XtraBars.Navigation.NavElementEventArgs e)
        {
            var option = gridViewOptions.GetFocusedRow() as DefaultOptionMedicine;
            if (option == null)
            {
                MessageBox.Show("Vui lòng chọn một giá trị để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa giá trị \"{option.GiaTri}\"?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                await FirebaseHelper.UpdateMedicineOptionAsync(option);
                List<Thuoc> danhSach = await FirebaseHelper.LayDanhSachThuocAsync();
                gridControlOptions.DataSource = danhSach.Where(t => t.TrangThai == 1).ToList();
                gridViewOptions.BestFitColumns();
            }
        }
    }
}

