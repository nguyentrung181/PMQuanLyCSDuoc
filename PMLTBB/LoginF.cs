using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMLTBB.Views;
using FireSharp.Response;
using PMLTBB.Support.AddMedicine;
using PMLTBB.Model;
using FireSharp.Interfaces;
using static System.Collections.Specialized.BitVector32;
namespace PMLTBB.Views
{
    public partial class LoginF : DevExpress.XtraEditors.XtraForm
    {
        public LoginF()
        {
            InitializeComponent();
            FirebaseHelper.InitializeFirebase();
        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Kiểm tra rỗng
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                XtraMessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                List<User> danhSachUser = await FirebaseHelper.LayDanhSachUserAsync();
                if (danhSachUser == null || danhSachUser.Count == 0)
                {
                    XtraMessageBox.Show("Không có dữ liệu người dùng từ Firebase!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var user = danhSachUser.FirstOrDefault(u => u.TaiKhoan == username && u.MatKhau == password);

                if (user != null)
                {
                    SessionInfor.TaiKhoan = user.TaiKhoan;
                    SessionInfor.TenNguoiDung = user.TenNguoiDung;        
                    SessionInfor.VaiTro = user.VaiTro;

                    var view = new HomeF(); 
                    this.Hide();
                    view.ShowDialog();
                    this.Show();
                }
                else
                {
                    XtraMessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi kết nối Firebase: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}