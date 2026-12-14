using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class FrmMain : Form
    {
        private Form? _currentForm;

        public FrmMain()
        {
            InitializeComponent();
            btnBenhNhan.Click += btnBenhNhan_Click;
            btnLichKham.Click += btnLichKham_Click;
            btnPhieuKham.Click += btnPhieuKham_Click;
            btnThanhToan.Click += btnThanhToan_Click;
        }

        private void OpenChildForm(
        Form frm)
        {
            _currentForm?.Close();

            _currentForm = frm;

            frm.TopLevel = false;

            frm.FormBorderStyle =
                FormBorderStyle.None;

            frm.Dock = DockStyle.Fill;

            panel5.Controls.Clear();

            panel5.Controls.Add(frm);

            frm.Show();
        }

        private void btnBenhNhan_Click(
        object sender,
        EventArgs e)
        {
            OpenChildForm(
                new FrmBenhNhan());
        }

        private void btnLichKham_Click(
            object sender,
            EventArgs e)
        {
            OpenChildForm(
                new FrmLichKham());
        }

        private void btnPhieuKham_Click(
            object sender,
            EventArgs e)
        {
            OpenChildForm(
                new FrmPhieuKham());
        }

        private void btnThanhToan_Click(
            object sender,
            EventArgs e)
        {
            OpenChildForm(
                new FrmThanhToan());
        }
    }
}
