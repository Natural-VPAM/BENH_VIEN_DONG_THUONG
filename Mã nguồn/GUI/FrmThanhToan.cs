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
    public partial class FrmThanhToan : Form
    {
        private readonly ThanhToanBUS _bus =
        new();

        public FrmThanhToan()
        {
            InitializeComponent();
        }

        private void btnTinhTien_Click(
        object sender,
        EventArgs e)
        {
            decimal tongTien =
                decimal.Parse(
                    txtTongTien.Text);

            decimal bhyt =
                decimal.Parse(
                    txtBHYT.Text);

            txtBenhNhanTra.Text =
                _bus.TinhTienBenhNhan(
                    tongTien,
                    bhyt)
                .ToString();
        }

        private void btnThanhToan_Click(
            object sender,
            EventArgs e)
        {
            ThanhToanDTO dto =
                new()
                {
                    MaTT = txtMaTT.Text,

                    MaPK =
                        cboPhieuKham
                        .SelectedValue
                        .ToString()!,

                    TongTien =
                        decimal.Parse(
                            txtTongTien.Text),

                    TienBHYT =
                        decimal.Parse(
                            txtBHYT.Text),

                    TienBenhNhanTra =
                        decimal.Parse(
                            txtBenhNhanTra.Text),

                    NgayThanhToan =
                        DateTime.Now
                };

            var result =
                _bus.Insert(dto);

            MessageBox.Show(
                result.Message);
        }

        private void btnXemHoaDon_Click(
            object sender,
            EventArgs e)
        {
            FrmHoaDon frm =
                new FrmHoaDon();

            frm.ShowDialog();
        }
    }
}
