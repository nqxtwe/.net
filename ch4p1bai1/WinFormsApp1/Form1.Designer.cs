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
            components = new System.ComponentModel.Container();
            txtA = new TextBox();
            txtB = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblKetQua = new Label();
            btnTong = new Button();
            btnLamLai = new Button();
            btnThoat = new Button();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // txtA
            // 
            txtA.Location = new Point(110, 46);
            txtA.Name = "txtA";
            txtA.Size = new Size(120, 26);
            txtA.TabIndex = 0;
            txtA.TextChanged += textBox1_TextChanged;
            txtA.KeyPress += txt_Press;
            // 
            // txtB
            // 
            txtB.Location = new Point(110, 78);
            txtB.Name = "txtB";
            txtB.Size = new Size(120, 26);
            txtB.TabIndex = 1;
            txtB.KeyPress += txt_Press;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 52);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 84);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 3;
            label2.Text = "nhập b =";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 49);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 4;
            label3.Text = "nhập a =";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(35, 131);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(88, 20);
            lblKetQua.TabIndex = 5;
            lblKetQua.Text = "Tổng các số";
            lblKetQua.Click += label4_Click;
            // 
            // btnTong
            // 
            btnTong.Location = new Point(35, 204);
            btnTong.Name = "btnTong";
            btnTong.Size = new Size(90, 28);
            btnTong.TabIndex = 6;
            btnTong.Text = "Tổng";
            btnTong.UseVisualStyleBackColor = true;
            btnTong.Click += btnTong_Click;
            // 
            // btnLamLai
            // 
            btnLamLai.Location = new Point(187, 204);
            btnLamLai.Name = "btnLamLai";
            btnLamLai.Size = new Size(90, 28);
            btnLamLai.TabIndex = 7;
            btnLamLai.Text = "Làm lại";
            btnLamLai.UseVisualStyleBackColor = true;
            btnLamLai.Click += btnLamLai_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(341, 204);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 28);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 477);
            Controls.Add(btnThoat);
            Controls.Add(btnLamLai);
            Controls.Add(btnTong);
            Controls.Add(lblKetQua);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Name = "Form1";
            Text = "chương trình tình tống";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtA;
        private TextBox txtB;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblKetQua;
        private Button btnTong;
        private Button btnLamLai;
        private Button btnThoat;
        private ToolTip toolTip1;
    }
}
