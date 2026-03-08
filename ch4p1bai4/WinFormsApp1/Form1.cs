using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Khai báo 2 biến toàn cục để nhớ số đầu tiên và phép toán người dùng vừa bấm
        private double soThuNhat = 0;
        private string phepToan = "";

        public Form1()
        {
            InitializeComponent();
        }

        // 1. SỰ KIỆN DÙNG CHO 10 NÚT SỐ 
        private void btnSo_Click(object sender, EventArgs e)
        {
            // Ép kiểu sender về Button để biết chính xác nút nào vừa bị bấm
            Button btn = (Button)sender;

            // Nối thêm chữ (Text) của nút đó vào màn hình hiển thị
            txtHienThi.Text += btn.Text;
        }

        // 2. SỰ KIỆN DÙNG CHO 4 NÚT PHÉP TOÁN
        private void btnPhepToan_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Lưu lại con số đang có trên màn hình vào biến soThuNhat
            if (double.TryParse(txtHienThi.Text, out double so))
            {
                soThuNhat = so;
            }

            // Lưu lại phép toán
            phepToan = btn.Text;

            // Xóa trắng hộp text
            txtHienThi.Clear();
        }

        // 3. NÚT KẾT QUẢ 
        private void btnBang_Click(object sender, EventArgs e)
        {
            // Lấy con số thứ hai đang nằm trên màn hình
            if (double.TryParse(txtHienThi.Text, out double soThuHai))
            {
                double ketQua = 0;

                // Tính toán dựa vào phép toán đã lưu
                switch (phepToan)
                {
                    case "+": ketQua = soThuNhat + soThuHai; break;
                    case "-": ketQua = soThuNhat - soThuHai; break;
                    case "*": ketQua = soThuNhat * soThuHai; break;
                    case "/":
                        if (soThuHai == 0)
                        {
                            MessageBox.Show("Không thể chia cho 0!", "Lỗi Toán Học", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        ketQua = soThuNhat / soThuHai;
                        break;
                }

                // In kết quả ra màn hình
                txtHienThi.Text = ketQua.ToString();

                // Reset phép toán
                phepToan = "";
            }
        }

        // 4. NÚT XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtHienThi.Clear();
            soThuNhat = 0;
            phepToan = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}