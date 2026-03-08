using System;
using System.Windows.Forms;

namespace WinFormsApp1 // NHỚ ĐỔI TÊN NÀY CHO KHỚP VỚI PROJECT CỦA BẠN NHÉ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 1. Chặn nhập chữ, chỉ cho phép nhập số (Dùng chung cho Đơn giá và Số lượng)
        private void txtChiNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // 2. Sự kiện khi ô CheckBox "Giảm giá" bị tích chọn hoặc bỏ tích
        private void chkGiamGia_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu được tích -> hiển thị (Visible = true), ngược lại thì ẩn (Visible = false)
            rad5PhanTram.Visible = chkGiamGia.Checked;
            rad10PhanTram.Visible = chkGiamGia.Checked;

            // Nếu bỏ tích giảm giá, ta nên xóa luôn lựa chọn 5% hoặc 10% trước đó
            if (!chkGiamGia.Checked)
            {
                rad5PhanTram.Checked = false;
                rad10PhanTram.Checked = false;
            }
        }

        // 3. Nút Thực hiện
        private void btnThucHien_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã nhập đủ Đơn giá và Số lượng chưa
            if (string.IsNullOrWhiteSpace(txtDonGia.Text) || string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập Đơn giá và Số lượng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dữ liệu từ TextBox và chuyển sang kiểu số
            double donGia = Convert.ToDouble(txtDonGia.Text);
            int soLuong = Convert.ToInt32(txtSoLuong.Text);

            // Tính tổng tiền ban đầu
            double tongTien = donGia * soLuong;

            // Xử lý giảm giá nếu ô Giảm giá được tích
            if (chkGiamGia.Checked)
            {
                if (rad5PhanTram.Checked)
                {
                    tongTien = tongTien - (tongTien * 0.05); // Giảm 5%
                }
                else if (rad10PhanTram.Checked)
                {
                    tongTien = tongTien - (tongTien * 0.10); // Giảm 10%
                }
            }

            // Ghi kết quả ra ô Tổng tiền
            txtTongTien.Text = tongTien.ToString();
        }

        // 4. Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}