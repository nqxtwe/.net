using System;
using System.Windows.Forms;

namespace WinFormsApp1
{ 
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupToolTips();
        }

        private void SetupToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtA, "Nhập số nguyên");
            toolTip.SetToolTip(txtB, "Nhập số nguyên");
        }

        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
            if (tb != null && e.KeyChar == '-' && tb.Text.IndexOf('-') > -1)
            {
                e.Handled = true;
            }
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtA.Text) || string.IsNullOrWhiteSpace(txtB.Text))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu cho cả a và b!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(txtA.Text, out int a) && int.TryParse(txtB.Text, out int b))
            {
                int min = Math.Min(a, b);
                int max = Math.Max(a, b);
                long sum = 0;
                for (int i = min; i <= max; i++) sum += i;
                lblKetQua.Text = $"Tổng các số từ {min} đến {max} = {sum}";
            }
            else
            {
                MessageBox.Show("Dữ liệu không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            lblKetQua.Text = "";
            txtA.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) Application.Exit();
        }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txt_Press(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}