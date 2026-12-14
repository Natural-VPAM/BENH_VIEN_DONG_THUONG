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

        public string MaDV { get; private set; }
        public int SoLuong { get; private set; }

        public FrmThemDichVu()
        {
            InitializeComponent();
            this.Load += FrmThemDichVu_Load;
        }

        private void FrmThemDichVu_Load(object sender, EventArgs e)
        {
            try
            {
                cboDichVu.DisplayMember = "TenDV";
                cboDichVu.ValueMember = "MaDV";
                cboDichVu.DataSource = _bus.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách dịch vụ: " + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

            if (cboDichVu.SelectedValue == null)
            {
                MessageBox.Show("Chọn dịch vụ trước khi thêm.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MaDV = cboDichVu.SelectedValue.ToString();
            SoLuong = soLuong;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
