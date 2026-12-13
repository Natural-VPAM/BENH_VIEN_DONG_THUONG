namespace GUI
{
    partial class FrmDangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnDangNhap;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.SuspendLayout();
            var title = new System.Windows.Forms.Label();
            title.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(42, 38);
            title.Size = new System.Drawing.Size(410, 42);
            title.Text = "BỆNH VIỆN ĐÔNG THƯƠNG";
            title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            var subtitle = new System.Windows.Forms.Label();
            subtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            subtitle.Location = new System.Drawing.Point(42, 87);
            subtitle.Size = new System.Drawing.Size(410, 30);
            subtitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            var lblTaiKhoan = new System.Windows.Forms.Label();
            lblTaiKhoan.Location = new System.Drawing.Point(62, 155);
            lblTaiKhoan.Size = new System.Drawing.Size(110, 26);
            lblTaiKhoan.Text = "Tên đăng nhập";
            lblTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            var lblMatKhau = new System.Windows.Forms.Label();
            lblMatKhau.Location = new System.Drawing.Point(62, 205);
            lblMatKhau.Size = new System.Drawing.Size(110, 26);
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtTaiKhoan.Location = new System.Drawing.Point(178, 155);
            this.txtTaiKhoan.Size = new System.Drawing.Size(260, 23);
            this.txtTaiKhoan.TabIndex = 0;
            this.txtMatKhau.Location = new System.Drawing.Point(178, 205);
            this.txtMatKhau.Size = new System.Drawing.Size(260, 23);
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.TabIndex = 1;
            this.btnDangNhap.Location = new System.Drawing.Point(178, 260);
            this.btnDangNhap.Size = new System.Drawing.Size(160, 38);
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = true;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { title, subtitle, lblTaiKhoan, lblMatKhau, this.txtTaiKhoan, this.txtMatKhau, this.btnDangNhap });
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 360);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Bệnh viện Đông Thương";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}