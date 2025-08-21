using DevExpress.XtraBars.Navigation;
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
using PMLTBB.Model;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using static DevExpress.XtraEditors.Mask.MaskSettings;

namespace PMLTBB.Views
{
    public partial class AddMedicineF : DevExpress.XtraEditors.XtraForm
    {
        public AddMedicineF()
        {
            InitializeComponent();
            FirebaseHelper.InitializeFirebase();
            this.Load += AddMedicineF_Load;
        }

        public Thuoc thuocInfor;
        public bool completeBool;
        private async Task LoadOptions()
        {
            List<DefaultOptionMedicine> danhSach = await FirebaseHelper.LayDanhSachOptionsThuoc();

            var groupOptions = danhSach
                .GroupBy(x => x.ThuocTinh)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.GiaTri)
                          .Where(v => !string.IsNullOrWhiteSpace(v))  // 👈 Lọc null hoặc rỗng
                          .Distinct()
                          .ToList()
        );

            if (groupOptions.TryGetValue("Quy cách đóng gói", out var qc))
            {
                txtQuyCachDongGoi.Properties.Items.Clear();
                txtQuyCachDongGoi.Properties.Items.AddRange(qc.ToArray());
            }
            if (groupOptions.TryGetValue("Đơn vị đóng gói nhỏ nhất", out var dvn))
            {
                txtDongGoiNN.Properties.Items.Clear();
                txtDongGoiNN.Properties.Items.AddRange(dvn.ToArray());
            }
            if (groupOptions.TryGetValue("Đơn vị tính", out var dvt))
            {
                txtDonViTinh.Properties.Items.Clear();
                txtDonViTinh.Properties.Items.AddRange(dvt.ToArray());
            }
            if (groupOptions.TryGetValue("Dạng bào chế", out var dbc))
            {
                txtDangBaoChe.Properties.Items.Clear();
                txtDangBaoChe.Properties.Items.AddRange(dbc.ToArray());
            }
        }

        private async void AddMedicineF_Load(object sender, EventArgs e)
        {
            await LoadOptions();
        }
        private async void simpleButton1_Click(object sender, EventArgs e)
        {

            if (txtSoDangKy.Text == "")
            {
                MessageBox.Show("Không được để trống!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoDangKy.Text))
            {
                MessageBox.Show("Không được để trống!");
                return;
            }

            // Lấy danh sách hoạt chất và hàm lượng
            List<string> dsHoatChat = Thuoc.GetDanhSachHoatChat(txtTenHoatChat.Text);
            List<string> dsHamLuong = Thuoc.GetDanhSachHamLuong(txtHamLuong.Text);
            // Kiểm tra số lượng hoạt chất và hàm lượng phải bằng nhau
            if (dsHoatChat.Count != dsHamLuong.Count)
            {
                MessageBox.Show("Số lượng hoạt chất và hàm lượng không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hamLuongKetHop = dsHamLuong.Zip(dsHoatChat, (ham, chat) => $"{ham} {chat}");
            string finalHamLuongStr = string.Join("; ", hamLuongKetHop);
            txtHamLuong.Text = finalHamLuongStr;

           
            var thuoc = new Thuoc
            {
                MaCoSo = txtMaCoSo.Text,
                TenThuoc = txtTenThuoc.Text,
                SoDangKy = txtSoDangKy.Text,
                TenHoatChat = txtTenHoatChat.Text,
                NongDoHamLuong = txtHamLuong.Text,
                QuyCachDongGoi = txtQuyCachDongGoi.Text,
                HangSanXuat = txtHangSX.Text,
                NuocSanXuat = txtNuocSX.Text,
                DonViTinh = txtDonViTinh.Text,
                DangBaoChe = txtDangBaoChe.Text,
                DonViDongGoiNhoNhat = txtDongGoiNN.Text,
                GiaKeKhai = txtGiaKeKhai.Value,
                GiaBanBuon = txtGiaBanBuon.Value,
                NhaNhapKhau = txtNhaNhapKhau.Text
            };
            await FirebaseHelper.AddMedicineAsync(thuoc);

            MessageBox.Show("Thêm thuốc thành công!", "Thông báo", MessageBoxButtons.OK,MessageBoxIcon.Information);
            thuocInfor = thuoc;
            completeBool = true;

            this.Close();

        }

        
    }
}
