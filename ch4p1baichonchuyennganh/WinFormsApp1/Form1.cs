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

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbChuyenNganh.Items.Count > 0)
            {
                cmbChuyenNganh.SelectedIndex = 0;
            }
        }

        private void txtDiemTB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtTenSV.Text) || string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSV = txtMaSV.Text;
            string hoTen = txtTenSV.Text;
            DateTime ngaySinh = dtpNgaySinh.Value;
            string chuyenNganh = cmbChuyenNganh.Text;

            double diemTB = 0;
            if (!double.TryParse(txtDiemTB.Text, out diemTB) || diemTB < 0 || diemTB > 10)
            {
                MessageBox.Show("Điểm trung bình không hợp lệ (Phải từ 0 đến 10)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SinhVienChuyenNganh sv = new SinhVienChuyenNganh(maSV, hoTen, ngaySinh, chuyenNganh, diemTB);
            lblKetQua.Text = "Kết quả:\n" + sv.getInfor();
        }
    }

    // 2. LỚP SINH VIÊN 

    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }

        public SinhVien(string maSV, string hoTen, DateTime ngaySinh)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
        }

        public virtual string getInfor()
        {
            return $"Mã sinh viên: {MaSV}\nTên sinh viên: {HoTen}\nNgày sinh: {NgaySinh.ToString("dd/MM/yyyy")}";
        }
    }
    // 3. LỚP SINH VIÊN CHUYÊN NGÀNH 
    public class SinhVienChuyenNganh : SinhVien
    {
        public string ChuyenNganh { get; set; }
        public double DiemTB { get; set; }

        public SinhVienChuyenNganh(string maSV, string hoTen, DateTime ngaySinh, string chuyenNganh, double diemTB)
            : base(maSV, hoTen, ngaySinh)
        {
            ChuyenNganh = chuyenNganh;
            DiemTB = diemTB;
        }

        public string XepLoai()
        {
            if (DiemTB >= 8) return "Giỏi";
            if (DiemTB >= 7) return "Khá";
            if (DiemTB >= 5) return "Trung bình";
            return "Yếu / Kém";
        }

        public override string getInfor()
        {
            return base.getInfor() + $"\nChuyên ngành: {ChuyenNganh}\nĐiểm trung bình: {DiemTB}\nXếp loại: {XepLoai()}";
        }
    }
}