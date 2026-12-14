using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class FrmPhieuKham : Form
    {
        private readonly PhieuKhamBUS _bus =
        new();
        private readonly BacSiBUS _bacSiBus = new BacSiBUS();

        public FrmPhieuKham()
        {
            InitializeComponent();
            this.Load += FrmPhieuKham_Load;
            AddLabel("Mã phiếu khám", 24, 64, 120, false, 9F);
            AddLabel("Hồ sơ bệnh án", 420, 64, 120, false, 9F);
            AddLabel("Bác sĩ", 24, 108, 100, false, 9F);
            AddLabel("Triệu chứng", 24, 154, 120, false, 9F);
            AddLabel("Chẩn đoán", 24, 264, 120, false, 9F);
            AddLabel("Kết luận", 24, 374, 120, false, 9F);
            ConfigureTextArea(txtTrieuChung, 150, 150, 700, 85);
            ConfigureTextArea(txtChanDoan, 150, 260, 700, 85);
            ConfigureTextArea(txtKetLuan, 150, 370, 700, 85);
        }

        private void FrmPhieuKham_Load(object sender, EventArgs e)
        {
            try
            {
                cboHoSo.DisplayMember = "HienThi";
                cboHoSo.ValueMember = "MaHS";
                cboHoSo.DataSource = _bus.GetHoSoKham();

                cboBacSi.DisplayMember = "HoTen";
                cboBacSi.ValueMember = "MaBS";
                cboBacSi.DataSource = _bacSiBus.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải hồ sơ/bác sĩ: " + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(
        object sender,
        EventArgs e)
        {
            PhieuKhamDTO dto =
                new()
                {
                    MaPK = txtMaPK.Text,

                    MaHS = cboHoSo.SelectedValue?.ToString() ?? string.Empty,

                    MaBS = cboBacSi.SelectedValue?.ToString() ?? string.Empty,

                    NgayKham =
                        DateTime.Now,

                    TrieuChung =
                        txtTrieuChung.Text,

                    ChanDoan =
                        txtChanDoan.Text,

                    KetLuan =
                        txtKetLuan.Text
                };

            var result =
                _bus.Insert(dto);

            MessageBox.Show(
                result.Message);
        }
    }
}
