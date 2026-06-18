using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WIndowform_App
{
    public partial class UC_QLSV : UserControl
    {
        
        DataClasses2DataContext db = new DataClasses2DataContext();
        private int currentPage = 1;
        private int pageSize = 5; 
        private int totalRecords = 0;
        private int totalPages = 1;
        public UC_QLSV()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            // Đăng ký sự kiện tự động load dữ liệu khi mở tab Quản lý sinh viên
            this.Load += UC_QLSV_Load;

            // Đăng ký sự kiện click chọn hàng trên bảng dataGridView1
            dataGridView1.CellClick += DataGridView1_CellClick;
            button4.Click += Button4_Click; // Nút Làm mới
            button3.Click += Button3_Click; // Nút Xóa
            button1.Click += Button1_Click; // Nút Thêm
            button2.Click += Button2_Click; // Nút Sửa



            btn_timkiem.Click += Btn_timkiem_Click; // Nút Tìm
            button5.Click += (s, e) => { currentPage = 1; HienThiDuLieu(); };                   // Nút << (Về đầu)
            button6.Click += (s, e) => { if (currentPage > 1) { currentPage--; HienThiDuLieu(); } }; // Nút < (Trang trước)
            button8.Click += (s, e) => { if (currentPage < totalPages) { currentPage++; HienThiDuLieu(); } }; // Nút > (Trang sau)
            button7.Click += (s, e) => { currentPage = totalPages; HienThiDuLieu(); };
        }

        private void UC_QLSV_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuBanDau();
            HienThiDuLieu();
        }

        private void KhoiTaoDuLieuBanDau()
        {
            // Nạp danh sách mã lớp từ bảng LopHoc vào combo_lop
            try
            {
                combo_lop.Items.Clear();
                var dsMaLop = db.LopHocs.Select(l => l.MaLop).ToList();
                foreach (var maLop in dsMaLop)
                {
                    combo_lop.Items.Add(maLop);
                }
            }
            catch { }

            // Nạp dữ liệu cố định cho combh_gioitinh
            combh_gioitinh.Items.Clear();
            combh_gioitinh.Items.AddRange(new string[] { "Nam", "Nữ" });
        }
        // Commit 1: Sử dụng LINQ để quét dữ liệu từ SQL và đổ lên lưới
        private void HienThiDuLieu()
        {
            dataGridView1.Rows.Clear();

            // Lấy toàn bộ danh sách sinh viên từ Database thật thông qua biến db
            var dsSinhVien = db.SinhViens.ToList();

            foreach (var sv in dsSinhVien)
            {
                dataGridView1.Rows.Add(
                    sv.MaSV,
                    sv.HoTen,
                    sv.GioiTinh,
                    sv.NgaySinh?.ToString("dd/MM/yyyy"),
                    sv.Lop
                );
            }
        }
        private void HienThiDuLieuTheoMaBV()
        {
            // Xóa sạch các dòng cũ trên lưới trước khi nạp trang mới
            dataGridView1.Rows.Clear();
            string keyword = txt_timkiem.Text.Trim().ToLower();

            // Tạo truy vấn LINQ cơ bản
            var query = db.SinhViens.AsQueryable();

            // Nếu người dùng có nhập từ khóa, tiến hành lọc dữ liệu đa tiêu chí
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(sv => sv.MaSV.ToLower().Contains(keyword) ||
                                          sv.HoTen.ToLower().Contains(keyword) ||
                                          (sv.Lop != null && sv.Lop.ToLower().Contains(keyword)));
            }

            // Tính toán các thông số phân trang dựa trên số bản ghi tìm được
            totalRecords = query.Count();
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (totalPages == 0) totalPages = 1;
            if (currentPage > totalPages) currentPage = totalPages;

            // Sử dụng Skip và Take tối ưu để bốc đúng dữ liệu của trang hiện tại từ DB
            var dsSinhVienPhanTrang = query.OrderBy(sv => sv.MaSV)
                                           .Skip((currentPage - 1) * pageSize)
                                           .Take(pageSize)
                                           .ToList();

            // Đổ dữ liệu vào đúng các cột: maSV, hoten, gioitinh, ngaysinh, lop
            foreach (var sv in dsSinhVienPhanTrang)
            {
                dataGridView1.Rows.Add(
                    sv.MaSV,
                    sv.HoTen,
                    sv.GioiTinh,
                    sv.NgaySinh?.ToString("dd/MM/yyyy"),
                    sv.Lop
                );
            }

            // Cập nhật các nhãn trạng thái hiển thị phân trang dưới panel2
            label7.Text = $"Trang {currentPage}/{totalPages}";
            label8.Text = $"{totalRecords} bản ghi";
        }

            private void Btn_timkiem_Click(object sender, EventArgs e)
        {
            currentPage = 1; // Luôn reset về trang 1 khi thực hiện tìm kiếm mới
            HienThiDuLieu();
        }
        

        // Logic xử lý khi click vào 1 hàng trong bảng
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Đổ dữ liệu từ hàng được chọn lên các trường nhập liệu
                txt_mssv.Text = row.Cells["maSV"].Value?.ToString();
                txt_hoten.Text = row.Cells["hoten"].Value?.ToString();
                combh_gioitinh.SelectedItem = row.Cells["gioitinh"].Value?.ToString();

                if (row.Cells["ngaysinh"].Value != null && DateTime.TryParseExact(row.Cells["ngaysinh"].Value.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngaySinh))
                {
                    dateTimePicker1.Value = ngaySinh;
                }

                combo_lop.SelectedItem = row.Cells["lop"].Value?.ToString();

                // KHÓA ô Mã số sinh viên không cho sửa đổi (bảo vệ khóa chính)
                txt_mssv.ReadOnly = true;
            }
        }
        private void Button4_Click(object sender, EventArgs e)
        {
            txt_mssv.Text = "";
            txt_hoten.Text = "";
            combh_gioitinh.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            combo_lop.SelectedIndex = -1;

            txt_mssv.ReadOnly = false; // Mở khóa trường nhập Mã sinh viên
            txt_mssv.Focus();
            HienThiDuLieu();
        }
        private void Button3_Click(object sender, EventArgs e)
        {
            string maXoa = txt_mssv.Text.Trim();
            var svTarget = db.SinhViens.SingleOrDefault(sv => sv.MaSV == maXoa);

            if (svTarget == null)
            {
                MessageBox.Show("Vui lòng chọn dòng sinh viên muốn xóa dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo hộp thoại xác nhận chắc chắn muốn xóa nhằm tránh bấm nhầm
            DialogResult confirm = MessageBox.Show($"Bạn có thực sự chắc chắn muốn xóa sinh viên [{svTarget.HoTen}] ra khỏi hệ thống?", "Xác nhận hành động xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    db.SinhViens.DeleteOnSubmit(svTarget);
                    db.SubmitChanges(); // Thực thi lệnh xóa tại database

                    MessageBox.Show("Đã xóa bản ghi sinh viên thành công!", "Xóa thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDuLieu();
                    Button4_Click(sender, e); // Làm mới form
                }
                catch (Exception ex)
                { 
                    MessageBox.Show("Không thể xóa do sinh viên này đang liên kết với các dữ liệu khác: " + ex.Message, "Lỗi ràng buộc dữ liệu");
                }
            }
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            string maSua = txt_mssv.Text.Trim();
            var svTarget = db.SinhViens.SingleOrDefault(sv => sv.MaSV == maSua);

            if (svTarget == null)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng dữ liệu để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Cập nhật thông tin mới sửa đổi từ giao diện vào đối tượng
                svTarget.HoTen = txt_hoten.Text.Trim();
                svTarget.GioiTinh = combh_gioitinh.SelectedItem?.ToString();
                svTarget.NgaySinh = dateTimePicker1.Value;
                svTarget.Lop = combo_lop.SelectedItem?.ToString();

                db.SubmitChanges(); // Đẩy thay đổi xuống SQL Server

                MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xảy ra lỗi trong quá trình lưu dữ liệu: " + ex.Message, "Lỗi hệ thống");
            }
        }
        private void Button1_Click(object sender, EventArgs e)
        {
            string ma = txt_mssv.Text.Trim();
            string hoTen = txt_hoten.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã sinh viên và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (db.SinhViens.Any(sv => sv.MaSV == ma))
            {
                MessageBox.Show("Mã sinh viên này đã tồn tại trong hệ thống!", "Trùng khóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SinhVien svMoi = new SinhVien
            {
                MaSV = ma,
                HoTen = hoTen,
                GioiTinh = combh_gioitinh.SelectedItem?.ToString(),
                NgaySinh = dateTimePicker1.Value,
                Lop = combo_lop.SelectedItem?.ToString()
            };

            db.SinhViens.InsertOnSubmit(svMoi);
            db.SubmitChanges();

            MessageBox.Show("Thêm mới sinh viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            HienThiDuLieu();
            Button4_Click(sender, e); // Tự động dọn sạch ô nhập dữ liệu
        }


    }
}