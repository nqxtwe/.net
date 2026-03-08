using System;
using System.Windows.Forms;

namespace WinFormsApp1 
{
    public partial class Form1 : Form
    {
        // Khai báo mảng để lưu dãy số và đối tượng sinh số ngẫu nhiên
        private int[] mangSo;
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // --- SỰ KIỆN CHO TEXTBOX ---
        // Chặn nhập chữ, chỉ cho phép nhập số
        private void txtN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // --- SỰ KIỆN CHO CÁC NÚT BẤM ---
        // 1. Nút Nhập
        private void btnNhap_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtN.Text, out int n) && n > 0)
            {
                mangSo = new int[n]; // Khởi tạo mảng có n phần tử
                string ketQua = "Dãy số: ";

                for (int i = 0; i < n; i++)
                {
                    // Next(1, 101) sẽ sinh số ngẫu nhiên từ 1 đến 100 theo đúng yêu cầu
                    mangSo[i] = rand.Next(1, 101);
                    ketQua += mangSo[i] + "  ";
                }

                lblDaySo.Text = ketQua;

                // Xóa kết quả tính tổng và sắp xếp cũ (nếu có)
                lblTong.Text = "Tổng dãy số: ";
                lblSapXep.Text = "Sắp xếp: ";
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên dương (n > 0)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtN.Clear();
                txtN.Focus();
            }
        }

        // 2. Nút Tính tổng
        private void btnTinhTong_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã bấm nút Nhập để tạo mảng chưa
            if (mangSo == null || mangSo.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập n và bấm nút 'Nhập' trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tong = 0;
            for (int i = 0; i < mangSo.Length; i++)
            {
                tong += mangSo[i];
            }

            lblTong.Text = "Tổng dãy số: " + tong;
        }

        // 3. Nút Sắp xếp
        private void btnSapXep_Click(object sender, EventArgs e)
        {
            if (mangSo == null || mangSo.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập n và bấm nút 'Nhập' trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dùng Clone() để tạo mảng copy, tránh làm thay đổi mảng gốc đang hiện ở lblDaySo
            int[] mangDaSapXep = (int[])mangSo.Clone();
            Array.Sort(mangDaSapXep);

            string ketQua = "Sắp xếp: ";
            for (int i = 0; i < mangDaSapXep.Length; i++)
            {
                ketQua += mangDaSapXep[i] + "  ";
            }

            lblSapXep.Text = ketQua;
        }

        // 4. Nút Làm lại
        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txtN.Clear();
            lblDaySo.Text = "Dãy số: ";
            lblTong.Text = "Tổng dãy số: ";
            lblSapXep.Text = "Sắp xếp: ";
            mangSo = null; // Reset lại mảng
            txtN.Focus();
        }

        // 5. Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}