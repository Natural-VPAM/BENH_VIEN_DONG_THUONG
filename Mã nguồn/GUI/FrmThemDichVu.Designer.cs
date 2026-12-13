namespace GUI
{
    partial class FrmThemDichVu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnHuy;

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
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.SuspendLayout();
            var title = new System.Windows.Forms.Label();
            title.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(24, 18);
            title.Size = new System.Drawing.Size(520, 36);
            title.Text = "THÊM DỊCH VỤ KHÁM";
            title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            var lblDichVu = new System.Windows.Forms.Label();
            lblDichVu.Location = new System.Drawing.Point(32, 90);
            lblDichVu.Size = new System.Drawing.Size(110, 26);
            lblDichVu.Text = "Dịch vụ";
            lblDichVu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            var lblSoLuong = new System.Windows.Forms.Label();
            lblSoLuong.Location = new System.Drawing.Point(32, 142);
            lblSoLuong.Size = new System.Drawing.Size(110, 26);
            lblSoLuong.Text = "Số lượng";
            lblSoLuong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDichVu.Location = new System.Drawing.Point(150, 90);
            this.cboDichVu.Size = new System.Drawing.Size(370, 24);
            this.numSoLuong.Location = new System.Drawing.Point(150, 142);
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numSoLuong.Size = new System.Drawing.Size(120, 23);
            ConfigureButton(this.btnThem, "Thêm", 300, 220);
            ConfigureButton(this.btnHuy, "Hủy", 410, 220);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { title, lblDichVu, lblSoLuong, this.cboDichVu, this.numSoLuong, this.btnThem, this.btnHuy });
            this.AcceptButton = this.btnThem;
            this.CancelButton = this.btnHuy;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 290);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm dịch vụ";
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}