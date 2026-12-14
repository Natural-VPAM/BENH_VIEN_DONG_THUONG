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
            this.txtMaLich = new System.Windows.Forms.TextBox();
            this.cboBenhNhan = new System.Windows.Forms.ComboBox();
            this.cboBacSi = new System.Windows.Forms.ComboBox();
            this.dtNgay = new System.Windows.Forms.DateTimePicker();
            this.dtGio = new System.Windows.Forms.DateTimePicker();
            this.dgvLichKham = new System.Windows.Forms.DataGridView();
            this.btnDatLich = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMaLich
            // 
            this.txtMaLich.Location = new System.Drawing.Point(125, 68);
            this.txtMaLich.Name = "txtMaLich";
            this.txtMaLich.Size = new System.Drawing.Size(150, 22);
            this.txtMaLich.TabIndex = 0;
            // 
            // cboBenhNhan
            // 
            this.cboBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBenhNhan.Location = new System.Drawing.Point(458, 65);
            this.cboBenhNhan.Name = "cboBenhNhan";
            this.cboBenhNhan.Size = new System.Drawing.Size(280, 24);
            this.cboBenhNhan.TabIndex = 1;
            // 
            // cboBacSi
            // 
            this.cboBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBacSi.Location = new System.Drawing.Point(125, 112);
            this.cboBacSi.Name = "cboBacSi";
            this.cboBacSi.Size = new System.Drawing.Size(220, 24);
            this.cboBacSi.TabIndex = 2;
            // 
            // dtNgay
            // 
            this.dtNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgay.Location = new System.Drawing.Point(458, 114);
            this.dtNgay.Name = "dtNgay";
            this.dtNgay.Size = new System.Drawing.Size(150, 22);
            this.dtNgay.TabIndex = 3;
            // 
            // dtGio
            // 
            this.dtGio.CustomFormat = "HH:mm";
            this.dtGio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtGio.Location = new System.Drawing.Point(670, 112);
            this.dtGio.Name = "dtGio";
            this.dtGio.ShowUpDown = true;
            this.dtGio.Size = new System.Drawing.Size(100, 22);
            this.dtGio.TabIndex = 4;
            // 
            // dgvLichKham
            // 
            this.dgvLichKham.AllowUserToAddRows = false;
            this.dgvLichKham.AllowUserToDeleteRows = false;
            this.dgvLichKham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLichKham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichKham.ColumnHeadersHeight = 29;
            this.dgvLichKham.Location = new System.Drawing.Point(24, 170);
            this.dgvLichKham.Name = "dgvLichKham";
            this.dgvLichKham.ReadOnly = true;
            this.dgvLichKham.RowHeadersVisible = false;
            this.dgvLichKham.RowHeadersWidth = 51;
            this.dgvLichKham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichKham.Size = new System.Drawing.Size(872, 350);
            this.dgvLichKham.TabIndex = 6;
            // 
            // btnDatLich
            // 
            this.btnDatLich.Location = new System.Drawing.Point(790, 105);
            this.btnDatLich.Name = "btnDatLich";
            this.btnDatLich.Size = new System.Drawing.Size(100, 34);
            this.btnDatLich.TabIndex = 5;
            this.btnDatLich.Text = "Đặt lịch";
            this.btnDatLich.UseVisualStyleBackColor = true;
            this.btnDatLich.Click += new System.EventHandler(this.btnDatLich_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(376, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Bệnh nhân: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(63, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Mã lịch: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(387, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Ngày: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(620, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Giờ: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(66, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "Bác sĩ: ";
            // 
            // FrmLichKham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 550);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtMaLich);
            this.Controls.Add(this.cboBenhNhan);
            this.Controls.Add(this.cboBacSi);
            this.Controls.Add(this.dtNgay);
            this.Controls.Add(this.dtGio);
            this.Controls.Add(this.btnDatLich);
            this.Controls.Add(this.dgvLichKham);
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.Name = "FrmLichKham";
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

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}