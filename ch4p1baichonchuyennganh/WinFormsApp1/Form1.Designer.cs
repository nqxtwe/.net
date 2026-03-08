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
            label5 = new Label();
            lblKetQua = new Label();
            btnNhap = new Button();
            cmbChuyenNganh = new ComboBox();
            txtMaSV = new TextBox();
            label7 = new Label();
            txtTenSV = new TextBox();
            txtDiemTB = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 52);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 0;
            label1.Text = "MSV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 103);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên sinh ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 153);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 2;
            label3.Text = "Ngày sinh";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 208);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 3;
            label4.Text = "Chuyên ngành";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 256);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 4;
            label5.Text = "Điểm tb";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(39, 337);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(60, 20);
            lblKetQua.TabIndex = 5;
            lblKetQua.Text = "Kết quả";
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(209, 302);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(90, 28);
            btnNhap.TabIndex = 6;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // cmbChuyenNganh
            // 
            cmbChuyenNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChuyenNganh.FormattingEnabled = true;
            cmbChuyenNganh.Items.AddRange(new object[] { "CNTT", "HTTTQL", "Ngân hàng", "Tài chính" });
            cmbChuyenNganh.Location = new Point(209, 205);
            cmbChuyenNganh.Name = "cmbChuyenNganh";
            cmbChuyenNganh.Size = new Size(145, 27);
            cmbChuyenNganh.TabIndex = 7;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(209, 46);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(120, 26);
            txtMaSV.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(375, 215);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 9;
            // 
            // txtTenSV
            // 
            txtTenSV.Location = new Point(209, 97);
            txtTenSV.Name = "txtTenSV";
            txtTenSV.Size = new Size(120, 26);
            txtTenSV.TabIndex = 10;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(209, 256);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(120, 26);
            txtDiemTB.TabIndex = 11;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(209, 147);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(240, 26);
            dtpNgaySinh.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtDiemTB);
            Controls.Add(txtTenSV);
            Controls.Add(label7);
            Controls.Add(txtMaSV);
            Controls.Add(cmbChuyenNganh);
            Controls.Add(btnNhap);
            Controls.Add(lblKetQua);
            Controls.Add(label5);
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
        private Label label5;
        private Label lblKetQua;
        private Button btnNhap;
        private ComboBox cmbChuyenNganh;
        private TextBox txtMaSV;
        private Label label7;
        private TextBox txtTenSV;
        private TextBox txtDiemTB;
        private DateTimePicker dtpNgaySinh;
    }
}
