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
            groupBox1 = new GroupBox();
            txtX2 = new TextBox();
            txtX1 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            numA = new NumericUpDown();
            numB = new NumericUpDown();
            numC = new NumericUpDown();
            txtThongBao = new TextBox();
            btnGiai = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numC).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 48);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 0;
            label1.Text = "a=";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(240, 48);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 1;
            label2.Text = "b=";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(448, 48);
            label3.Name = "label3";
            label3.Size = new Size(26, 20);
            label3.TabIndex = 2;
            label3.Text = "c=";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtX2);
            groupBox1.Controls.Add(txtX1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(424, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(339, 202);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "nghiệm";
            // 
            // txtX2
            // 
            txtX2.Location = new Point(104, 122);
            txtX2.Name = "txtX2";
            txtX2.Size = new Size(120, 26);
            txtX2.TabIndex = 9;
            // 
            // txtX1
            // 
            txtX1.Location = new Point(104, 55);
            txtX1.Name = "txtX1";
            txtX1.Size = new Size(120, 26);
            txtX1.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(64, 58);
            label5.Name = "label5";
            label5.Size = new Size(34, 20);
            label5.TabIndex = 1;
            label5.Text = "x1=";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 125);
            label4.Name = "label4";
            label4.Size = new Size(34, 20);
            label4.TabIndex = 0;
            label4.Text = "x2=";
            // 
            // numA
            // 
            numA.Location = new Point(68, 46);
            numA.Name = "numA";
            numA.Size = new Size(144, 26);
            numA.TabIndex = 4;
            // 
            // numB
            // 
            numB.Location = new Point(274, 46);
            numB.Name = "numB";
            numB.Size = new Size(144, 26);
            numB.TabIndex = 5;
            // 
            // numC
            // 
            numC.Location = new Point(480, 46);
            numC.Name = "numC";
            numC.Size = new Size(144, 26);
            numC.TabIndex = 6;
            // 
            // txtThongBao
            // 
            txtThongBao.Location = new Point(12, 95);
            txtThongBao.Multiline = true;
            txtThongBao.Name = "txtThongBao";
            txtThongBao.Size = new Size(334, 202);
            txtThongBao.TabIndex = 7;
            // 
            // btnGiai
            // 
            btnGiai.Location = new Point(256, 348);
            btnGiai.Name = "btnGiai";
            btnGiai.Size = new Size(90, 28);
            btnGiai.TabIndex = 8;
            btnGiai.Text = "giải ptbh";
            btnGiai.UseVisualStyleBackColor = true;
            btnGiai.Click += btnGiai_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(424, 348);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 28);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnGiai);
            Controls.Add(txtThongBao);
            Controls.Add(numC);
            Controls.Add(numB);
            Controls.Add(numA);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private NumericUpDown numA;
        private NumericUpDown numB;
        private NumericUpDown numC;
        private TextBox txtX2;
        private TextBox txtX1;
        private TextBox txtThongBao;
        private Button btnGiai;
        private Button btnThoat;
    }
}
