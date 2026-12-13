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

        public FrmPhieuKham()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(
        object sender,
        EventArgs e)
        {
            PhieuKhamDTO dto =
                new()
                {
                    MaPK = txtMaPK.Text,

                    MaHS =
                        cboHoSo.SelectedValue
                        .ToString()!,

                    MaBS =
                        cboBacSi.SelectedValue
                        .ToString()!,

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
