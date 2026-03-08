namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMaHang = new TextBox();
            txtDonGia = new TextBox();
            txtSoLuong = new TextBox();
            txtTongTien = new TextBox();
            chkGiamGia = new CheckBox();
            rad5PhanTram = new RadioButton();
            rad10PhanTram = new RadioButton();
            btnThucHien = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 41);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 87);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 1;
            label2.Text = "Đơn giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 136);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "Số lượng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(458, 93);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 3;
            label4.Text = "Tổng tiền";
            // 
            // txtMaHang
            // 
            txtMaHang.Location = new Point(132, 41);
            txtMaHang.Name = "txtMaHang";
            txtMaHang.Size = new Size(120, 26);
            txtMaHang.TabIndex = 4;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(132, 84);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(120, 26);
            txtDonGia.TabIndex = 5;
            txtDonGia.KeyPress += txtChiNhapSo_KeyPress;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(132, 133);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(120, 26);
            txtSoLuong.TabIndex = 6;
            txtSoLuong.KeyPress += txtChiNhapSo_KeyPress;
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(536, 90);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(120, 26);
            txtTongTien.TabIndex = 7;
            // 
            // chkGiamGia
            // 
            chkGiamGia.AutoSize = true;
            chkGiamGia.Location = new Point(59, 213);
            chkGiamGia.Name = "chkGiamGia";
            chkGiamGia.Size = new Size(88, 24);
            chkGiamGia.TabIndex = 8;
            chkGiamGia.Text = "Giảm giá";
            chkGiamGia.UseVisualStyleBackColor = true;
            chkGiamGia.CheckedChanged += chkGiamGia_CheckedChanged;
            // 
            // rad5PhanTram
            // 
            rad5PhanTram.AutoSize = true;
            rad5PhanTram.Location = new Point(223, 212);
            rad5PhanTram.Name = "rad5PhanTram";
            rad5PhanTram.Size = new Size(47, 24);
            rad5PhanTram.TabIndex = 9;
            rad5PhanTram.TabStop = true;
            rad5PhanTram.Text = "5%";
            rad5PhanTram.UseVisualStyleBackColor = true;
            rad5PhanTram.Visible = false;
            // 
            // rad10PhanTram
            // 
            rad10PhanTram.AutoSize = true;
            rad10PhanTram.Location = new Point(342, 212);
            rad10PhanTram.Name = "rad10PhanTram";
            rad10PhanTram.Size = new Size(55, 24);
            rad10PhanTram.TabIndex = 10;
            rad10PhanTram.TabStop = true;
            rad10PhanTram.Text = "10%";
            rad10PhanTram.UseVisualStyleBackColor = true;
            rad10PhanTram.Visible = false;
            // 
            // btnThucHien
            // 
            btnThucHien.Location = new Point(258, 311);
            btnThucHien.Name = "btnThucHien";
            btnThucHien.Size = new Size(90, 28);
            btnThucHien.TabIndex = 11;
            btnThucHien.Text = "Thực hiện";
            btnThucHien.UseVisualStyleBackColor = true;
            btnThucHien.Click += btnThucHien_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(372, 311);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 28);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnThucHien);
            Controls.Add(rad10PhanTram);
            Controls.Add(rad5PhanTram);
            Controls.Add(chkGiamGia);
            Controls.Add(txtTongTien);
            Controls.Add(txtSoLuong);
            Controls.Add(txtDonGia);
            Controls.Add(txtMaHang);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaHang;
        private TextBox txtDonGia;
        private TextBox txtSoLuong;
        private TextBox txtTongTien;
        private CheckBox chkGiamGia;
        private RadioButton rad5PhanTram;
        private RadioButton rad10PhanTram;
        private Button btnThucHien;
        private Button btnThoat;
    }
}
