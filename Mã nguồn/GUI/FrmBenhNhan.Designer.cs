namespace GUI
{
    partial class FrmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMaBN;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.DateTimePicker dtNgaySinh;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.TextBox txtBHYT;
        private System.Windows.Forms.DataGridView dgvBenhNhan;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtMaBN = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.dtNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.txtBHYT = new System.Windows.Forms.TextBox();
            this.dgvBenhNhan = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenhNhan)).BeginInit();
            this.SuspendLayout();
            AddLabel("QUẢN LÝ BỆNH NHÂN", 24, 18, 500, true, 18F);
            AddLabel("Mã bệnh nhân", 24, 72, 110, false, 9F);
            AddLabel("Họ và tên", 300, 72, 100, false, 9F);
            AddLabel("Giới tính", 24, 116, 100, false, 9F);
            AddLabel("Ngày sinh", 300, 116, 100, false, 9F);
            AddLabel("CCCD", 24, 160, 100, false, 9F);
            AddLabel("Điện thoại", 300, 160, 100, false, 9F);
            AddLabel("Số BHYT", 24, 204, 100, false, 9F);
            this.txtMaBN.Location = new System.Drawing.Point(135, 68);
            this.txtMaBN.Size = new System.Drawing.Size(145, 23);
            this.txtHoTen.Location = new System.Drawing.Point(400, 68);
            this.txtHoTen.Size = new System.Drawing.Size(250, 23);
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            this.cboGioiTinh.Location = new System.Drawing.Point(135, 112);
            this.cboGioiTinh.Size = new System.Drawing.Size(145, 24);
            this.dtNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgaySinh.Location = new System.Drawing.Point(400, 112);
            this.dtNgaySinh.Size = new System.Drawing.Size(160, 23);
            this.txtCCCD.Location = new System.Drawing.Point(135, 156);
            this.txtCCCD.Size = new System.Drawing.Size(145, 23);
            this.txtDienThoai.Location = new System.Drawing.Point(400, 156);
            this.txtDienThoai.Size = new System.Drawing.Size(180, 23);
            this.txtBHYT.Location = new System.Drawing.Point(135, 200);
            this.txtBHYT.Size = new System.Drawing.Size(220, 23);
            ConfigureButton(this.btnThem, "Thêm", 700, 68);
            ConfigureButton(this.btnSua, "Sửa", 700, 112);
            ConfigureButton(this.btnXoa, "Xóa", 700, 156);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.dgvBenhNhan.AllowUserToAddRows = false;
            this.dgvBenhNhan.AllowUserToDeleteRows = false;
            this.dgvBenhNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBenhNhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBenhNhan.Location = new System.Drawing.Point(24, 250);
            this.dgvBenhNhan.ReadOnly = true;
            this.dgvBenhNhan.RowHeadersVisible = false;
            this.dgvBenhNhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBenhNhan.Size = new System.Drawing.Size(852, 300);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtMaBN, this.txtHoTen, this.cboGioiTinh, this.dtNgaySinh, this.txtCCCD, this.txtDienThoai, this.txtBHYT, this.dgvBenhNhan, this.btnThem, this.btnSua, this.btnXoa });
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý bệnh nhân - Bệnh viện Đông Thương";
            this.Load += new System.EventHandler(this.FrmBenhNhan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenhNhan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void AddLabel(string text, int x, int y, int width, bool bold, float size)
        {
            var label = new System.Windows.Forms.Label();
            label.AutoSize = false;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(width, 28);
            label.Text = text;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label.Font = new System.Drawing.Font("Segoe UI", size, bold ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
            this.Controls.Add(label);
        }

        private static void ConfigureButton(System.Windows.Forms.Button button, string text, int x, int y)
        {
            button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(100, 32);
            button.Text = text;
            button.UseVisualStyleBackColor = true;
        }

        #endregion
    }
}