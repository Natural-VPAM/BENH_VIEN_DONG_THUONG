namespace GUI
{
    partial class FrmThanhToan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMaTT;
        private System.Windows.Forms.ComboBox cboPhieuKham;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.TextBox txtBHYT;
        private System.Windows.Forms.TextBox txtBenhNhanTra;
        private System.Windows.Forms.Button btnTinhTien;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnXemHoaDon;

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
            this.txtMaTT = new System.Windows.Forms.TextBox();
            this.cboPhieuKham = new System.Windows.Forms.ComboBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.txtBHYT = new System.Windows.Forms.TextBox();
            this.txtBenhNhanTra = new System.Windows.Forms.TextBox();
            this.btnTinhTien = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnXemHoaDon = new System.Windows.Forms.Button();
            this.SuspendLayout();
            AddLabel("THANH TOÁN VIỆN PHÍ", 24, 20, 600, true, 18F);
            AddLabel("Mã thanh toán", 40, 90, 150, false, 10F);
            AddLabel("Phiếu khám", 40, 140, 150, false, 10F);
            AddLabel("Tổng tiền (VND)", 40, 200, 150, false, 10F);
            AddLabel("BHYT chi trả (VND)", 40, 250, 160, false, 10F);
            AddLabel("Bệnh nhân trả (VND)", 40, 300, 160, false, 10F);
            this.txtMaTT.Location = new System.Drawing.Point(220, 88);
            this.txtMaTT.Size = new System.Drawing.Size(300, 23);
            this.cboPhieuKham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhieuKham.Location = new System.Drawing.Point(220, 138);
            this.cboPhieuKham.Size = new System.Drawing.Size(400, 24);
            ConfigureMoneyBox(this.txtTongTien, 220, 198);
            ConfigureMoneyBox(this.txtBHYT, 220, 248);
            ConfigureMoneyBox(this.txtBenhNhanTra, 220, 298);
            this.txtBenhNhanTra.ReadOnly = true;
            ConfigureButton(this.btnTinhTien, "Tính tiền", 220, 355, 110);
            ConfigureButton(this.btnThanhToan, "Thanh toán", 350, 355, 120);
            ConfigureButton(this.btnXemHoaDon, "Xem hóa đơn", 490, 355, 130);
            this.btnTinhTien.Click += new System.EventHandler(this.btnTinhTien_Click);
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            this.btnXemHoaDon.Click += new System.EventHandler(this.btnXemHoaDon_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtMaTT, this.cboPhieuKham, this.txtTongTien, this.txtBHYT, this.txtBenhNhanTra, this.btnTinhTien, this.btnThanhToan, this.btnXemHoaDon });
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thanh toán - Bệnh viện Đông Thương";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}