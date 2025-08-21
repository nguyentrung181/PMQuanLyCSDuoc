using DevExpress.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp;
using FireSharp.Response;
using PMLTBB.Model;
using DevExpress.XtraCharts;
using Microsoft.Office.Interop.Excel;
namespace PMLTBB
{
    public partial class AddMedicineOption : DevExpress.XtraEditors.XtraForm
    {
        public DefaultOptionMedicine optionInfor;
        FirebaseClient client;
        public bool completeBool;

        public AddMedicineOption()
        {
            InitializeComponent();
            FirebaseHelper.InitializeFirebase();
        }
        private async void simpleButton1_Click(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();
            string thuocTinh = txtOptions.Text.Trim();
            string giaTri = txtValue.Text.Trim();

            if (string.IsNullOrEmpty(thuocTinh) || string.IsNullOrEmpty(giaTri))
            {
                MessageBox.Show("Vui lòng nhập cả thuộc tính và giá trị.");
                return;
            }

            // Đường dẫn đến key chính
            string path = $"MedicineOptions/{thuocTinh}";

            // Lấy danh sách hiện tại
            FirebaseResponse res = await client.GetAsync(path);
            List<string> danhSach = res.ResultAs<List<string>>() ?? new List<string>();

            // Kiểm tra và thêm giá trị nếu chưa tồn tại
            if (!danhSach.Contains(giaTri))
            {
                danhSach.Add(giaTri);
                await client.SetAsync(path, danhSach);
                MessageBox.Show("Đã thêm giá trị thành công.");
            }
            else
            {
                MessageBox.Show("Giá trị này đã tồn tại.");
            }
            completeBool = true;
            txtValue.Text = "";
        }

        private void AddMedicineOption_Load(object sender, EventArgs e)
        {
            var config = new FirebaseConfig
            {
                AuthSecret = "MPsSBPW5f8dMkiSn6I6LKNQhVhhplYfcGAzRo5c5",
                BasePath = "https://quanlyhieuthuoc-165b7-default-rtdb.asia-southeast1.firebasedatabase.app/"
            };
            client = new FirebaseClient(config);

            if (client == null)
            {
                MessageBox.Show("Không thể kết nối Firebase");
                return;
            }

            // Danh sách thuộc tính cố định
            var thuocTinhCoDinh = new List<string>
            {
                "Quy cách đóng gói",
                "Đơn vị đóng gói nhỏ nhất",
                "Đơn vị tính",
                "Dạng bào chế"
            };

            txtOptions.Properties.Items.Clear();
            txtOptions.Properties.Items.AddRange(thuocTinhCoDinh.ToArray());
            txtOptions.SelectedIndex = 0;

        }
    }
}
