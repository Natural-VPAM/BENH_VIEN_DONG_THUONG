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

namespace GUI
{
    public partial class FrmThemDichVu : Form
    {
        private readonly DichVuBUS _bus =
        new();

        public FrmThemDichVu()
        {
            InitializeComponent();
        }

        private void btnThem_Click(
        object sender,
        EventArgs e)
        {
            int soLuong =
                (int)numSoLuong.Value;

            var result =
                _bus.ValidateSoLuong(
                    soLuong);

            MessageBox.Show(
                result.Message);

            if (!result.Success)
                return;

            DialogResult =
                DialogResult.OK;
        }
    }
}
