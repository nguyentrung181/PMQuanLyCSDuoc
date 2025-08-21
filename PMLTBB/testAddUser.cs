using FireSharp.Interfaces;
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
namespace PMLTBB
{
    public partial class testAddUser : DevExpress.XtraEditors.XtraForm
    {
        public testAddUser()
        {
            InitializeComponent();
            FirebaseHelper.InitializeFirebase();
        }
        private async void simpleButton1_Click_1(object sender, EventArgs e)
        {
            var user = new User
            {
                TaiKhoan = textEdit1.Text,
                MatKhau = textEdit2.Text
            };

            await FirebaseHelper.ThemUserAsync(user);
        }
    }
}
