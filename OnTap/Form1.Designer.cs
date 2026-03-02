namespace OnTap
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
            btnDN = new Button();
            label1 = new Label();
            label2 = new Label();
            ttk = new TextBox();
            tmk = new TextBox();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // btnDN
            // 
            btnDN.Location = new Point(152, 191);
            btnDN.Name = "btnDN";
            btnDN.Size = new Size(89, 46);
            btnDN.TabIndex = 0;
            btnDN.Text = "Đăng nhập";
            btnDN.UseVisualStyleBackColor = true;
            btnDN.Click += btnDN_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 95);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 1;
            label1.Text = "Tài khoản";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 126);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 2;
            label2.Text = "Mật khẩu";
            // 
            // ttk
            // 
            ttk.Location = new Point(158, 87);
            ttk.Name = "ttk";
            ttk.Size = new Size(161, 23);
            ttk.TabIndex = 3;
            // 
            // tmk
            // 
            tmk.Location = new Point(159, 118);
            tmk.Name = "tmk";
            tmk.Size = new Size(160, 23);
            tmk.TabIndex = 4;
            tmk.KeyDown += tmk_KeyDown;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(159, 253);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 321);
            Controls.Add(btnThoat);
            Controls.Add(tmk);
            Controls.Add(ttk);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDN);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDN;
        private Label label1;
        private Label label2;
        private TextBox ttk;
        private TextBox tmk;
        private Button btnThoat;
    }
}
