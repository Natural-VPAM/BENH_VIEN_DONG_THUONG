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

        public FrmLichKham()
        {
            InitializeComponent();
        }

        private void FrmLichKham_Load(
        object sender,
        EventArgs e)
        {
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

                    MaBN =
                        cboBenhNhan
                        .SelectedValue
                        .ToString()!,

                    MaBS =
                        cboBacSi
                        .SelectedValue
                        .ToString()!,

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
