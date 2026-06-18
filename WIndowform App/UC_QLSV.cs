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
            
            this.Load += UC_QLSV_Load;

            
            dataGridView1.CellClick += DataGridView1_CellClick;
            button4.Click += Button4_Click; 
            button3.Click += Button3_Click; 
            button1.Click += Button1_Click; 
            button2.Click += Button2_Click; 



            btn_timkiem.Click += Btn_timkiem_Click;
            button5.Click += (s, e) => { currentPage = 1; HienThiDuLieu(); };                  
            button6.Click += (s, e) => { if (currentPage > 1) { currentPage--; HienThiDuLieu(); } }; 
            button8.Click += (s, e) => { if (currentPage < totalPages) { currentPage++; HienThiDuLieu(); } }; 
            button7.Click += (s, e) => { currentPage = totalPages; HienThiDuLieu(); };
        }

        private void UC_QLSV_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuBanDau();
            HienThiDuLieu();
        }

        private void KhoiTaoDuLieuBanDau()
        {
            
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

           
            combh_gioitinh.Items.Clear();
            combh_gioitinh.Items.AddRange(new string[] { "Nam", "Nữ" });
        }
        
        private void HienThiDuLieu()
        {
            dataGridView1.Rows.Clear();

            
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
           
            dataGridView1.Rows.Clear();
            string keyword = txt_timkiem.Text.Trim().ToLower();

           
            var query = db.SinhViens.AsQueryable();

            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(sv => sv.MaSV.ToLower().Contains(keyword) ||
                                          sv.HoTen.ToLower().Contains(keyword) ||
                                          (sv.Lop != null && sv.Lop.ToLower().Contains(keyword)));
            }

           
            totalRecords = query.Count();
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (totalPages == 0) totalPages = 1;
            if (currentPage > totalPages) currentPage = totalPages;

           
            var dsSinhVienPhanTrang = query.OrderBy(sv => sv.MaSV)
                                           .Skip((currentPage - 1) * pageSize)
                                           .Take(pageSize)
                                           .ToList();

            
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

           
            label7.Text = $"Trang {currentPage}/{totalPages}";
            label8.Text = $"{totalRecords} bản ghi";
        }

            private void Btn_timkiem_Click(object sender, EventArgs e)
        {
            currentPage = 1; 
            HienThiDuLieu();
        }
        

        
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                
                txt_mssv.Text = row.Cells["maSV"].Value?.ToString();
                txt_hoten.Text = row.Cells["hoten"].Value?.ToString();
                combh_gioitinh.SelectedItem = row.Cells["gioitinh"].Value?.ToString();

                if (row.Cells["ngaysinh"].Value != null && DateTime.TryParseExact(row.Cells["ngaysinh"].Value.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngaySinh))
                {
                    dateTimePicker1.Value = ngaySinh;
                }

                combo_lop.SelectedItem = row.Cells["lop"].Value?.ToString();

               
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

            txt_mssv.ReadOnly = false; 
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

            DialogResult confirm = MessageBox.Show($"Bạn có thực sự chắc chắn muốn xóa sinh viên [{svTarget.HoTen}] ra khỏi hệ thống?", "Xác nhận hành động xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    db.SinhViens.DeleteOnSubmit(svTarget);
                    db.SubmitChanges(); 

                    MessageBox.Show("Đã xóa bản ghi sinh viên thành công!", "Xóa thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDuLieu();
                    Button4_Click(sender, e);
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
               
                svTarget.HoTen = txt_hoten.Text.Trim();
                svTarget.GioiTinh = combh_gioitinh.SelectedItem?.ToString();
                svTarget.NgaySinh = dateTimePicker1.Value;
                svTarget.Lop = combo_lop.SelectedItem?.ToString();

                db.SubmitChanges(); 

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
            Button4_Click(sender, e); 
        }


    }
}