using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMLTBB.Model;
using PMLTBB.Model.Status;
using PMLTBB.Support.AddMedicine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PMLTBB.Model.Bill;

namespace PMLTBB
{
    public class FirebaseHelper
    {
        private static readonly IFirebaseConfig config = new FirebaseConfig
        {
            AuthSecret = "MPsSBPW5f8dMkiSn6I6LKNQhVhhplYfcGAzRo5c5",
            BasePath = "https://quanlyhieuthuoc-165b7-default-rtdb.asia-southeast1.firebasedatabase.app/"
        };

        public static IFirebaseClient Client { get; private set; }

        public static void InitializeFirebase()
        {
            if (Client == null)
            {
                Client = new FireSharp.FirebaseClient(config);
            }
        }
        public static async Task<List<User>> LayDanhSachUserAsync()
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return null;
            }

            FirebaseResponse response = await Client.GetAsync("Users");

            if (response.Body == "null") return new List<User>();

            Dictionary<string, User> data = JsonConvert.DeserializeObject<Dictionary<string, User>>(response.Body);
            return data.Values.ToList();
        }
        public static async Task ThemUserAsync(User user)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.SetAsync($"Users/{user.TaiKhoan}", user);
        }

        public static async Task<List<Thuoc>> LayDanhSachThuocAsync()
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return null;
            }

            FirebaseResponse response = await Client.GetAsync("Medicine");

            if (response.Body == "null") return new List<Thuoc>();

            Dictionary<string, Thuoc> data = JsonConvert.DeserializeObject<Dictionary<string, Thuoc>>(response.Body);
            return data.Values.ToList();
        }
        public static async Task AddMedicineAsync(Thuoc thuoc)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.SetAsync($"Medicine/{thuoc.SoDangKy}", thuoc);
        }
        public static async Task UpdateMedicineAsync(Thuoc thuoc)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.UpdateAsync($"Medicine/{thuoc.SoDangKy}", thuoc);
        }
        public static async Task StatusThuocAsync(StatusThuoc log)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.PushAsync("ThuocStatus", log);
        }
        public static async Task<List<Thuoc>> LayDanhSachThuoc()
        {

            var response = await Client.GetAsync("Medicine");

            if (response.Body == "null")
                return new List<Thuoc>();

            var rawData = JsonConvert.DeserializeObject<Dictionary<string, Thuoc>>(response.Body);
            return rawData.Values.ToList();
        }

        public static async Task DSMedicine(List<Thuoc> danhSach)
        {
            foreach (var thuoc in danhSach)
            {
                string key = $"{thuoc.TenThuoc}_{thuoc.SoDangKy}";
                string rawKey = $"{thuoc.TenThuoc}_{thuoc.SoDangKy}";
                string safeKey = Regex.Replace(rawKey, @"[.#$\[\]/]", "_");

                if (!string.IsNullOrWhiteSpace(thuoc.TenThuoc) && !string.IsNullOrWhiteSpace(thuoc.SoDangKy))
                {
                    try
                    {
                        await Client.SetAsync($"Medicine/{safeKey}", thuoc);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi đẩy thuốc {key}: {ex.Message}");
                    }
                }
            }
        }

        public static async Task<List<PhieuNhap>> LayDanhSachPhieuNhapAsync()
        {
            FirebaseResponse response = await Client.GetAsync("PhieuNhap");
            if (response.Body == "null") return new List<PhieuNhap>();
            var data = JsonConvert.DeserializeObject<Dictionary<string, PhieuNhap>>(response.Body);
            return data.Values.ToList();
        }
        public static async Task<List<ChiTietPhieuNhap>> LayChiTietPhieuNhapAsync(string maPhieu)
        {
            // Đảm bảo khóa Firebase không chứa ký tự không hợp lệ
            string safeKey = Regex.Replace(maPhieu, @"[.#$/]", "_");
            try
            {
                var response = await Client.GetAsync($"PhieuNhap/{safeKey}/ChiTiet");

                if (response.Body == "null")
                    return new List<ChiTietPhieuNhap>();

                var dict = JsonConvert.DeserializeObject<Dictionary<string, ChiTietPhieuNhap>>(response.Body);
                return dict?.Values.ToList() ?? new List<ChiTietPhieuNhap>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc chi tiết phiếu nhập: {ex.Message}");
                return new List<ChiTietPhieuNhap>();
            }
        }
        public static async Task DSPhieuNhap(List<PhieuNhap> danhSach)
        {
            foreach (var phieu in danhSach)
            {
                string rawKey = phieu.MaPhieu;
                string safeKey = Regex.Replace(rawKey, @"[.#$/]", "_");
                try
                {
                    // Lưu thông tin chung phiếu nhập
                    await Client.SetAsync($"PhieuNhap/{safeKey}", phieu);

                    // Lưu thông tin chi tiết nếu có
                    if (phieu.ChiTiet != null)
                    {
                        await Client.SetAsync($"PhieuNhap/{safeKey}/ChiTiet", phieu.ChiTiet);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu phiếu nhập {rawKey}: {ex.Message}");
                }
            }
        }
        public static async Task AddImportAsync(PhieuNhap phieuNhap, Dictionary<string, ChiTietPhieuNhap> chiTietMap)
        {
            await Client.SetAsync($"PhieuNhap/{phieuNhap.MaPhieu}", phieuNhap);
            await Client.SetAsync($"PhieuNhap/{phieuNhap.MaPhieu}/ChiTiet", chiTietMap);
        }
        public static async Task UpdateImportAsync(PhieuNhap phieuNhap, Dictionary<string, ChiTietPhieuNhap> chiTietMap)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.UpdateAsync($"PhieuNhap/{phieuNhap.MaPhieu}", phieuNhap);
            await Client.SetAsync($"PhieuNhap/{phieuNhap.MaPhieu}/ChiTiet", chiTietMap);
        }

        public static async Task StatusNhapAsync(StatusNhap log)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.PushAsync("NhapStatus", log);
        }
        public static async Task<List<PhieuXuat>> LayDanhSachPhieuXuatAsync()
        {
            FirebaseResponse response = await Client.GetAsync("PhieuXuat");
            if (response.Body == "null") return new List<PhieuXuat>();
            var data = JsonConvert.DeserializeObject<Dictionary<string, PhieuXuat>>(response.Body);
            return data.Values.ToList();
        }
        public static async Task<List<ChiTietPhieuXuat>> LayChiTietPhieuXuatAsync(string maPhieu)
        {
            string safeKey = Regex.Replace(maPhieu, @"[.#$/]", "_");
            var response = await Client.GetAsync($"PhieuXuat/{safeKey}/ChiTiet");

            if (response.Body == "null")
                return new List<ChiTietPhieuXuat>();

            try
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, ChiTietPhieuXuat>>(response.Body);
                return dict?.Values.ToList() ?? new List<ChiTietPhieuXuat>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc chi tiết phiếu xuất: {ex.Message}");
                return new List<ChiTietPhieuXuat>();
            }
        }
        public static async Task DSPhieuXuat(List<PhieuXuat> danhSach)
        {
            foreach (var phieu in danhSach)
            {
                string rawKey = $"{phieu.MaPhieu}";
                string safeKey = Regex.Replace(rawKey, @"[.#$/]", "_");
                try
                {
                    // Lưu thông tin chung của phiếu xuất
                    await Client.SetAsync($"PhieuXuat/{safeKey}", phieu);

                    // Lưu chi tiết nếu có
                    if (phieu.ChiTiet != null)
                    {
                        await Client.SetAsync($"PhieuXuat/{safeKey}/ChiTiet", phieu.ChiTiet);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu phiếu xuất {rawKey}: {ex.Message}");
                }
            }
        }
        public static async Task AddExportAsync(PhieuXuat phieuXuat, Dictionary<string, ChiTietPhieuXuat> chiTietMap)
        {
            await Client.SetAsync($"PhieuXuat/{phieuXuat.MaPhieu}", phieuXuat);
            await Client.SetAsync($"PhieuXuat/{phieuXuat.MaPhieu}/ChiTiet", chiTietMap);
        }
        public static async Task UpdateExportAsync(PhieuXuat phieuXuat, Dictionary<string, ChiTietPhieuXuat> chiTietMap)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.UpdateAsync($"PhieuXuat/{phieuXuat.MaPhieu}", phieuXuat);
            await Client.SetAsync($"PhieuXuat/{phieuXuat.MaPhieu}/ChiTiet", chiTietMap);
        }

        public static async Task StatusXuatAsync(StatusXuat log)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.PushAsync("XuatStatus", log);
        }

        public static async Task<List<DefaultOptionMedicine>> LayDanhSachOptionsThuoc()
        {
            var response = await Client.GetAsync("MedicineOptions");

            if (response.Body == "null")
                return new List<DefaultOptionMedicine>();

            var rawData = JsonConvert.DeserializeObject<Dictionary<string, JToken>>(response.Body);
            var danhSach = new List<DefaultOptionMedicine>();

            foreach (var item in rawData)
            {
                var thuocTinh = item.Key;
                var token = item.Value;

                if (token.Type == JTokenType.Object)
                {
                    // Dạng { "0": "Viên", "1": "Vỉ" }
                    var dict = token.ToObject<Dictionary<string, string>>();
                    foreach (var kvp in dict)
                    {
                        danhSach.Add(new DefaultOptionMedicine
                        {
                            ThuocTinh = thuocTinh,
                            GiaTri = kvp.Value,
                            Key = kvp.Key // Lưu key thật
                        });
                    }
                }
                else if (token.Type == JTokenType.Array)
                {
                    var list = token.ToObject<List<string>>();
                    for (int i = 0; i < list.Count; i++)
                    {
                        danhSach.Add(new DefaultOptionMedicine
                        {
                            ThuocTinh = thuocTinh,
                            GiaTri = list[i],
                            Key = i.ToString()
                        });
                    }
                }
                else if (token.Type == JTokenType.String)
                {
                    danhSach.Add(new DefaultOptionMedicine
                    {
                        ThuocTinh = thuocTinh,
                        GiaTri = token.ToString(),
                        Key = "0"
                    });
                }
            }
            return danhSach;
        }
        public static async Task UpdateMedicineOptionAsync(DefaultOptionMedicine option)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.UpdateAsync($"MedicineOptions/{option.GiaTri}", option);
        }

        public static async Task DSMedicineOptions(List<DefaultOptionMedicine> danhSach)
        {
            var groupByProperty = danhSach.GroupBy(x => x.ThuocTinh);

            foreach (var group in groupByProperty)
            {
                string path = $"MedicineOptions/{group.Key}";

                // Lấy dữ liệu cũ từ Firebase
                FirebaseResponse existingResponse = await Client.GetAsync(path);
                List<string> existingValues;

                if (existingResponse.Body == "null")
                {
                    existingValues = new List<string>();
                }
                else
                {
                    try
                    {
                        var token = JToken.Parse(existingResponse.Body);

                        if (token.Type == JTokenType.Array)
                            existingValues = token.ToObject<List<string>>();
                        else if (token.Type == JTokenType.Object)
                            existingValues = token.ToObject<Dictionary<string, string>>().Values.ToList();
                        else if (token.Type == JTokenType.String)
                            existingValues = new List<string> { token.ToString() };
                        else
                            existingValues = new List<string>();
                    }
                    catch
                    {
                        existingValues = new List<string>();
                    }
                }

                // Lấy dữ liệu mới
                var newValues = group.Select(x => x.GiaTri?.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();

                // Gộp và loại bỏ trùng lặp
                var merged = existingValues.Union(newValues).Distinct().ToList();

                // Ghi lại Firebase
                await Client.SetAsync(path, merged);
            }
        }
        public static async Task XoaThuocTinhAsync(string thuocTinh, string key)
        {
            if (string.IsNullOrWhiteSpace(thuocTinh) || string.IsNullOrWhiteSpace(key))
            {
                Console.WriteLine("Thuộc tính hoặc key rỗng → Không xóa.");
                return;
            }

            try
            {
                string safeThuocTinh = Uri.EscapeDataString(thuocTinh);
                string safeKey = Uri.EscapeDataString(key);

                await Client.DeleteAsync($"MedicineOptions/{safeThuocTinh}/{safeKey}");
                Console.WriteLine($"Xóa thuộc tính '{thuocTinh}' với key '{key}' thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa: {ex.Message}");
            }
        }

        public static async Task<List<HoaDon>> LayDanhSachHoaDonAsync()
        {
            FirebaseResponse response = await Client.GetAsync("HoaDon");
            if (response.Body == "null") return new List<HoaDon>();
            var data = JsonConvert.DeserializeObject<Dictionary<string, HoaDon>>(response.Body);
            return data.Values.ToList();
        }
        public static async Task<List<ChiTietHoaDon>> LayChiTietHoaDonAsync(string maHoaDon)
        {
            string safeKey = Regex.Replace(maHoaDon, @"[.#$\\[\\]/]", "_");


            var response = await Client.GetAsync($"HoaDon/{safeKey}/ChiTiet");

            if (response.Body == "null")
                return new List<ChiTietHoaDon>();

            try
            {

                var dict = JsonConvert.DeserializeObject<Dictionary<string, ChiTietHoaDon>>(response.Body);
                return dict?.Values.ToList() ?? new List<ChiTietHoaDon>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc chi tiết hóa đơn: {ex.Message}");
                return new List<ChiTietHoaDon>();
            }
        }


        public static async Task ThemHoaDonAsync(HoaDon hoaDon, Dictionary<string, ChiTietHoaDon> chiTietMap)
        {
            await Client.SetAsync($"HoaDon/{hoaDon.MaHoaDon}", hoaDon);
            await Client.SetAsync($"HoaDon/{hoaDon.MaHoaDon}/ChiTiet", chiTietMap);
        }
        public static async Task UpdateBillAsync(HoaDon hoaDon, Dictionary<string, ChiTietHoaDon> chiTietMap)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.UpdateAsync($"HoaDon/{hoaDon.MaHoaDon}", hoaDon);
            await Client.UpdateAsync($"HoaDon/{hoaDon.MaHoaDon}/ChiTiet", chiTietMap);
        }
        public static async Task StatusBillAsync(StatusBill log)
        {
            if (Client == null)
            {
                MessageBox.Show("Chưa kết nối Firebase");
                return;
            }

            await Client.PushAsync("BillStatus", log);
        }
        public static async Task DSHoaDon(List<HoaDon> danhSach)
        {

            foreach (var hoaDon in danhSach)
            {
                string rawKey = $"{hoaDon.MaHoaDon}";
                string safeKey = Regex.Replace(rawKey, @"[.#$\[\]/]", "_");

                try
                {
                    // Lưu thông tin chung của hóa đơn
                    await Client.SetAsync($"HoaDon/{safeKey}", hoaDon);

                    // Lưu thông tin chi tiết thuốc
                    if (hoaDon.ChiTiet != null)
                    {
                        await Client.SetAsync($"HoaDon/{safeKey}/ChiTiet", hoaDon.ChiTiet);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu hóa đơn {rawKey}: {ex.Message}");
                }
            }

        }
    }
}


