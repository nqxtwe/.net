using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 1. NÚT GIẢI PHƯƠNG TRÌNH
        private void btnGiai_Click(object sender, EventArgs e)
        {
            // Lấy giá trị từ NumericUpDown (kiểu mặc định của nó là decimal, ta ép sang double)
            double a = (double)numA.Value;
            double b = (double)numB.Value;
            double c = (double)numC.Value;

            // Xóa rỗng các ô kết quả cũ trước khi giải mới
            txtX1.Clear();
            txtX2.Clear();

            // In lại các thông số A, B, C ra ô thông báo lớn (\r\n dùng để xuống dòng)
            txtThongBao.Text = $"A={a}\r\nB={b}\r\nC={c}\r\n";

            // Bắt đầu biện luận phương trình
            if (a == 0)
            {
                // Nếu a = 0, pt trở thành pt bậc 1: bx + c = 0
                if (b == 0)
                {
                    if (c == 0)
                        txtThongBao.Text += "Phương trình vô số nghiệm";
                    else
                        txtThongBao.Text += "Phương trình vô nghiệm";
                }
                else
                {
                    double x = -c / b;
                    txtThongBao.Text += "Phương trình bậc 1 có 1 nghiệm";
                    txtX1.Text = x.ToString("F2"); // Định dạng "F2" để làm tròn 2 chữ số thập phân
                }
            }
            else
            {
                // Nếu a != 0, giải pt bậc 2 bình thường bằng Delta
                double delta = (b * b) - (4 * a * c);

                if (delta < 0)
                {
                    txtThongBao.Text += "Phương trình vô nghiệm";
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    txtThongBao.Text += "Phương trình có nghiệm kép";
                    txtX1.Text = x.ToString("F2");
                    txtX2.Text = x.ToString("F2");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                    txtThongBao.Text += "Phương trình có 2 nghiệm phân biệt";
                    txtX1.Text = x1.ToString("F2");
                    txtX2.Text = x2.ToString("F2");
                }
            }
        }

        // 2. NÚT THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}