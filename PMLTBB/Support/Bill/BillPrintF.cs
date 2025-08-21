using DevExpress.XtraGrid.Columns;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PMLTBB.Model.Bill;
using PMLTBB.Properties;

namespace PMLTBB.Support.Bill
{
    public partial class BillPrintF : DevExpress.XtraEditors.XtraForm
    {
        private HoaDon hoaDon;
        private List<ChiTietHoaDon> danhSachChiTiet;
        public BillPrintF(HoaDon hoaDon, List<ChiTietHoaDon> danhSachChiTiet)
        {
            InitializeComponent();
            this.hoaDon = hoaDon;
            this.danhSachChiTiet = danhSachChiTiet;
            txtMaHoaDon.Text = hoaDon.MaHoaDon;
            txtNgayBan.Text = hoaDon.NgayBan;
            txtHoTenKhachHang.Text = hoaDon.HoTenKhachHang;
            txtMaCoSoMuaHang.Text = hoaDon.MaCoSoMuaHang;

            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);

            gridControlChiTiet.DataSource = danhSachChiTiet;
            lblTongTien.Text = "Tổng tiền: " + danhSachChiTiet.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";


        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            // Cấu hình font và brush
            Font fontTieuDe = new Font("Arial", 18, FontStyle.Bold);
            Font fontPhuDe = new Font("Arial", 12, FontStyle.Bold);
            Font fontChu = new Font("Arial", 11);
            Brush brushBlack = Brushes.Black;
            float x = 50;
            float y = 50;

            // 1. In logo
            Image logoImage = Image.FromFile("C:\\Users\\LAPTOP88\\Downloads\\favicon.png");
            g.DrawImage(logoImage, x, y, 80, 80);
            x += 90;

            // 2. In thông tin nhà thuốc
            g.DrawString("NHÀ THUỐC UPHARMA", fontTieuDe, brushBlack, x, y);
            y += 30;
            g.DrawString("Đ/C: Tòa nhà Vĩnh Quang, KĐT Tây Nam Linh Đàm", fontChu, brushBlack, x, y);
            y += 20;
            g.DrawString("SĐT: 0562.109.109", fontChu, brushBlack, x, y);
            y += 20;
            g.DrawString("STK: ", fontChu, brushBlack, x, y);
            y += 20;
            g.DrawString("Chủ TK: ", fontChu, brushBlack, x, y);
            y += 40;

            // 3. Dòng kẻ ngang
            g.DrawLine(Pens.Maroon, 50, y, 750, y);
            y += 10;

            // 4. Tiêu đề "HÓA ĐƠN BÁN HÀNG"
            g.DrawString("HÓA ĐƠN BÁN HÀNG", fontTieuDe, new SolidBrush(Color.Maroon), 300, y);
            y += 40;

            // 5. Thông tin hóa đơn
            g.DrawString($"Mã hóa đơn: {hoaDon.MaHoaDon}", fontChu, brushBlack, 50, y);
            g.DrawString($"Ngày bán: {hoaDon.NgayBan:dd/MM/yyyy}", fontChu, brushBlack, 400, y);
            y += 25;
            g.DrawString($"Khách hàng: {hoaDon.HoTenKhachHang}", fontChu, brushBlack, 50, y);
            g.DrawString($"CS mua: {hoaDon.MaCoSoMuaHang}", fontChu, brushBlack, 400, y);
            y += 40;

            // 6. Tiêu đề bảng
            g.FillRectangle(Brushes.LightGray, 50, y, 700, 30);
            g.DrawRectangle(Pens.Black, 50, y, 700, 30);
            g.DrawString("STT", fontPhuDe, brushBlack, 55, y + 5);
            g.DrawString("Tên thuốc", fontPhuDe, brushBlack, 100, y + 5);
            g.DrawString("Số lượng", fontPhuDe, brushBlack, 350, y + 5);
            g.DrawString("Đơn giá", fontPhuDe, brushBlack, 450, y + 5);
            g.DrawString("Thành tiền", fontPhuDe, brushBlack, 600, y + 5);
            y += 30;

            // 7. Chi tiết từng dòng thuốc
            int stt = 1;
            decimal tongTien = 0;
            foreach (var item in danhSachChiTiet)
            {
                decimal thanhTien = item.SoLuong * item.DonGia;
                tongTien += thanhTien;

                g.DrawString(stt.ToString(), fontChu, brushBlack, 55, y);
                g.DrawString(item.TenThuoc, fontChu, brushBlack, 100, y);
                g.DrawString(item.SoLuong.ToString(), fontChu, brushBlack, 350, y);
                g.DrawString(item.DonGia.ToString("N0"), fontChu, brushBlack, 450, y);
                g.DrawString(thanhTien.ToString("N0"), fontChu, brushBlack, 600, y);
                y += 25;
                stt++;
            }

            // 8. Tổng tiền
            y += 10;
            g.DrawLine(Pens.Black, 50, y, 750, y);
            y += 10;
            g.DrawString($"Tổng tiền: {tongTien:N0} VNĐ", fontPhuDe, Brushes.Red, 550, y);

        }
        public Bitmap CaptureFormAsBitmap()
        {
            Bitmap bmp = new Bitmap(this.Width, this.Height);
            this.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
            return bmp;
        }

       
    }
}