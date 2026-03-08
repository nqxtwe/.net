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
            txtN = new TextBox();
            lblDaySo = new Label();
            lblTong = new Label();
            lblSapXep = new Label();
            btnNhap = new Button();
            btnTinhTong = new Button();
            btnSapXep = new Button();
            btnLamLai = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 41);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Nhập n =";
            // 
            // txtN
            // 
            txtN.Location = new Point(143, 38);
            txtN.Name = "txtN";
            txtN.Size = new Size(120, 26);
            txtN.TabIndex = 1;
            txtN.KeyPress += txtN_KeyPress;
            // 
            // lblDaySo
            // 
            lblDaySo.AutoSize = true;
            lblDaySo.Location = new Point(66, 82);
            lblDaySo.Name = "lblDaySo";
            lblDaySo.Size = new Size(57, 20);
            lblDaySo.TabIndex = 2;
            lblDaySo.Text = "Dãy số:";
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Location = new Point(66, 117);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(93, 20);
            lblTong.TabIndex = 3;
            lblTong.Text = "Tổng dãy số:";
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.Location = new Point(66, 155);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(65, 20);
            lblSapXep.TabIndex = 4;
            lblSapXep.Text = "Sắp xếp:";
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(66, 217);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(90, 28);
            btnNhap.TabIndex = 5;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTinhTong
            // 
            btnTinhTong.Location = new Point(190, 217);
            btnTinhTong.Name = "btnTinhTong";
            btnTinhTong.Size = new Size(90, 28);
            btnTinhTong.TabIndex = 6;
            btnTinhTong.Text = "Tính tổng";
            btnTinhTong.UseVisualStyleBackColor = true;
            btnTinhTong.Click += btnTinhTong_Click;
            // 
            // btnSapXep
            // 
            btnSapXep.Location = new Point(322, 217);
            btnSapXep.Name = "btnSapXep";
            btnSapXep.Size = new Size(90, 28);
            btnSapXep.TabIndex = 7;
            btnSapXep.Text = "Sắp xếp";
            btnSapXep.UseVisualStyleBackColor = true;
            btnSapXep.Click += btnSapXep_Click;
            // 
            // btnLamLai
            // 
            btnLamLai.Location = new Point(453, 217);
            btnLamLai.Name = "btnLamLai";
            btnLamLai.Size = new Size(90, 28);
            btnLamLai.TabIndex = 8;
            btnLamLai.Text = "Làm lại";
            btnLamLai.UseVisualStyleBackColor = true;
            btnLamLai.Click += btnLamLai_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(584, 217);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 28);
            btnThoat.TabIndex = 9;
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
            Controls.Add(btnLamLai);
            Controls.Add(btnSapXep);
            Controls.Add(btnTinhTong);
            Controls.Add(btnNhap);
            Controls.Add(lblSapXep);
            Controls.Add(lblTong);
            Controls.Add(lblDaySo);
            Controls.Add(txtN);
            Controls.Add(label1);
            Name = "Form1";
            Text = "dãy số";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtN;
        private Label lblDaySo;
        private Label lblTong;
        private Label lblSapXep;
        private Button btnNhap;
        private Button btnTinhTong;
        private Button btnSapXep;
        private Button btnLamLai;
        private Button btnThoat;
    }
}
