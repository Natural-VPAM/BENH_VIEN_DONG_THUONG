namespace GUI
{
    partial class FrmPhieuKham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMaPK;
        private System.Windows.Forms.ComboBox cboHoSo;
        private System.Windows.Forms.ComboBox cboBacSi;
        private System.Windows.Forms.TextBox txtTrieuChung;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.TextBox txtKetLuan;
        private System.Windows.Forms.Button btnLuu;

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
            this.txtMaPK = new System.Windows.Forms.TextBox();
            this.cboHoSo = new System.Windows.Forms.ComboBox();
            this.cboBacSi = new System.Windows.Forms.ComboBox();
            this.txtTrieuChung = new System.Windows.Forms.TextBox();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.txtKetLuan = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            AddLabel("LẬP PHIẾU KHÁM", 24, 18, 500, true, 18F);
            AddLabel("Mã phiếu khám", 24, 72, 120, false, 9F);
            AddLabel("Hồ sơ bệnh án", 420, 72, 120, false, 9F);
            AddLabel("Bác sĩ", 24, 116, 100, false, 9F);
            AddLabel("Triệu chứng", 24, 164, 120, false, 9F);
            AddLabel("Chẩn đoán", 24, 274, 120, false, 9F);
            AddLabel("Kết luận", 24, 384, 120, false, 9F);
            this.txtMaPK.Location = new System.Drawing.Point(150, 68);
            this.txtMaPK.Size = new System.Drawing.Size(220, 23);
            this.cboHoSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHoSo.Location = new System.Drawing.Point(550, 68);
            this.cboHoSo.Size = new System.Drawing.Size(300, 24);
            this.cboBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBacSi.Location = new System.Drawing.Point(150, 112);
            this.cboBacSi.Size = new System.Drawing.Size(300, 24);
            ConfigureTextArea(this.txtTrieuChung, 150, 158, 700, 85);
            ConfigureTextArea(this.txtChanDoan, 150, 268, 700, 85);
            ConfigureTextArea(this.txtKetLuan, 150, 378, 700, 85);
            this.btnLuu.Location = new System.Drawing.Point(730, 490);
            this.btnLuu.Size = new System.Drawing.Size(120, 36);
            this.btnLuu.Text = "Lưu phiếu khám";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtMaPK, this.cboHoSo, this.cboBacSi, this.txtTrieuChung, this.txtChanDoan, this.txtKetLuan, this.btnLuu });
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.MinimumSize = new System.Drawing.Size(780, 500);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phiếu khám - Bệnh viện Đông Thương";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}