namespace GUI
{
    partial class FrmLichKham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMaLich;
        private System.Windows.Forms.ComboBox cboBenhNhan;
        private System.Windows.Forms.ComboBox cboBacSi;
        private System.Windows.Forms.DateTimePicker dtNgay;
        private System.Windows.Forms.DateTimePicker dtGio;
        private System.Windows.Forms.DataGridView dgvLichKham;
        private System.Windows.Forms.Button btnDatLich;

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
            this.txtMaLich = new System.Windows.Forms.TextBox();
            this.cboBenhNhan = new System.Windows.Forms.ComboBox();
            this.cboBacSi = new System.Windows.Forms.ComboBox();
            this.dtNgay = new System.Windows.Forms.DateTimePicker();
            this.dtGio = new System.Windows.Forms.DateTimePicker();
            this.dgvLichKham = new System.Windows.Forms.DataGridView();
            this.btnDatLich = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).BeginInit();
            this.SuspendLayout();
            AddLabel("QUẢN LÝ LỊCH KHÁM", 24, 18, 500, true, 18F);
            AddLabel("Mã lịch", 24, 72, 100, false, 9F);
            AddLabel("Bệnh nhân", 300, 72, 100, false, 9F);
            AddLabel("Bác sĩ", 24, 116, 100, false, 9F);
            AddLabel("Ngày khám", 300, 116, 100, false, 9F);
            AddLabel("Giờ khám", 570, 116, 100, false, 9F);
            this.txtMaLich.Location = new System.Drawing.Point(125, 68);
            this.txtMaLich.Size = new System.Drawing.Size(150, 23);
            this.cboBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBenhNhan.Location = new System.Drawing.Point(400, 68);
            this.cboBenhNhan.Size = new System.Drawing.Size(280, 24);
            this.cboBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBacSi.Location = new System.Drawing.Point(125, 112);
            this.cboBacSi.Size = new System.Drawing.Size(220, 24);
            this.dtNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgay.Location = new System.Drawing.Point(400, 112);
            this.dtNgay.Size = new System.Drawing.Size(150, 23);
            this.dtGio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtGio.CustomFormat = "HH:mm";
            this.dtGio.ShowUpDown = true;
            this.dtGio.Location = new System.Drawing.Point(670, 112);
            this.dtGio.Size = new System.Drawing.Size(100, 23);
            this.btnDatLich.Location = new System.Drawing.Point(790, 105);
            this.btnDatLich.Size = new System.Drawing.Size(100, 34);
            this.btnDatLich.Text = "Đặt lịch";
            this.btnDatLich.UseVisualStyleBackColor = true;
            this.btnDatLich.Click += new System.EventHandler(this.btnDatLich_Click);
            this.dgvLichKham.AllowUserToAddRows = false;
            this.dgvLichKham.AllowUserToDeleteRows = false;
            this.dgvLichKham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLichKham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichKham.Location = new System.Drawing.Point(24, 170);
            this.dgvLichKham.ReadOnly = true;
            this.dgvLichKham.RowHeadersVisible = false;
            this.dgvLichKham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichKham.Size = new System.Drawing.Size(872, 350);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtMaLich, this.cboBenhNhan, this.cboBacSi, this.dtNgay, this.dtGio, this.btnDatLich, this.dgvLichKham });
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 550);
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lịch khám - Bệnh viện Đông Thương";
            this.Load += new System.EventHandler(this.FrmLichKham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).EndInit();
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
            label.Font = new System.Drawing.Font("Segoe UI", size, bold
                ? System.Drawing.FontStyle.Bold
                : System.Drawing.FontStyle.Regular);
            this.Controls.Add(label);
        }

        #endregion
    }
}