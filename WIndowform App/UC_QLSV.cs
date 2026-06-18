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
        }

        private void UC_QLSV_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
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

      
    }
}