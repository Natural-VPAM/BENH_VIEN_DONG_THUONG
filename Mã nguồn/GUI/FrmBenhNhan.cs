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
    public partial class FrmBenhNhan : Form
    {
        private readonly BenhNhanBUS _bus =
        new();

        public FrmBenhNhan()
        {
            InitializeComponent();
        }

        private void FrmBenhNhan_Load(
        object sender,
        EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvBenhNhan.DataSource =
                _bus.GetAll();
        }

        private void btnThem_Click(
            object sender,
            EventArgs e)
        {
            BenhNhanDTO dto =
                new()
                {
                    MaBN = txtMaBN.Text,
                    HoTen = txtHoTen.Text,
                    GioiTinh =
                        cboGioiTinh.Text,

                    NgaySinh =
                        dtNgaySinh.Value.Date,

                    CCCD = txtCCCD.Text,

                    DienThoai =
                        txtDienThoai.Text,

                    SoBHYT =
                        txtBHYT.Text
                };

            var result =
                _bus.Insert(dto);

            MessageBox.Show(
                result.Message);

            if (result.Success)
                LoadData();
        }

        private void btnSua_Click(
            object sender,
            EventArgs e)
        {
            BenhNhanDTO dto =
                new()
                {
                    MaBN = txtMaBN.Text,
                    HoTen = txtHoTen.Text,
                    GioiTinh =
                        cboGioiTinh.Text,

                    NgaySinh =
                        dtNgaySinh.Value.Date,

                    CCCD = txtCCCD.Text,

                    DienThoai =
                        txtDienThoai.Text,

                    SoBHYT =
                        txtBHYT.Text
                };

            var result =
                _bus.Update(dto);

            MessageBox.Show(
                result.Message);

            if (result.Success)
                LoadData();
        }

        private void btnXoa_Click(
            object sender,
            EventArgs e)
        {
            var result =
                _bus.Delete(
                    txtMaBN.Text);

            MessageBox.Show(
                result.Message);

            if (result.Success)
                LoadData();
        }
    }
}
