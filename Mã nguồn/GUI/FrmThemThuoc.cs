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
    public partial class FrmThemThuoc : Form
    {
        private readonly ThuocBUS _bus =
        new();

        public string MaThuoc { get; private set; }
        public int SoLuong { get; private set; }
        public string CachDung { get; private set; }

        public FrmThemThuoc()
        {
            InitializeComponent();
            this.Load += FrmThemThuoc_Load;
        }

        private void FrmThemThuoc_Load(object sender, EventArgs e)
        {
            try
            {
                cboThuoc.DisplayMember = "TenThuoc";
                cboThuoc.ValueMember = "MaThuoc";
                cboThuoc.DataSource = _bus.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách thuốc: " + ex.Message,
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

            if (cboThuoc.SelectedValue == null)
            {
                MessageBox.Show("Chọn thuốc trước khi thêm.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MaThuoc = cboThuoc.SelectedValue.ToString();
            SoLuong = soLuong;
            CachDung = txtCachDung.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
