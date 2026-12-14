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
    public partial class FrmLichKham : Form
    {
        private readonly LichKhamBUS _bus =
        new();
        private readonly BenhNhanBUS _benhNhanBus = new BenhNhanBUS();
        private readonly BacSiBUS _bacSiBus = new BacSiBUS();

        public FrmLichKham()
        {
            InitializeComponent();
        }

        private void FrmLichKham_Load(
        object sender,
        EventArgs e)
        {
            try
            {
                cboBenhNhan.DisplayMember = "HoTen";
                cboBenhNhan.ValueMember = "MaBN";
                cboBenhNhan.DataSource = _benhNhanBus.GetAll();

                cboBacSi.DisplayMember = "HoTen";
                cboBacSi.ValueMember = "MaBS";
                cboBacSi.DataSource = _bacSiBus.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân/bác sĩ: " + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
        }

        private void LoadData()
        {
            dgvLichKham.DataSource =
                _bus.GetAll();
        }

        private void btnDatLich_Click(
            object sender,
            EventArgs e)
        {
            LichKhamDTO dto =
                new()
                {
                    MaLich = txtMaLich.Text,

                    MaBN = cboBenhNhan.SelectedValue?.ToString() ?? string.Empty,

                    MaBS = cboBacSi.SelectedValue?.ToString() ?? string.Empty,

                    NgayKham =
                        dtNgay.Value.Date,

                    GioKham =
                        dtGio.Value.TimeOfDay
                };

            var result =
                _bus.DatLich(dto);

            MessageBox.Show(
                result.Message);

            if (result.Success)
                LoadData();
        }
    }
}
