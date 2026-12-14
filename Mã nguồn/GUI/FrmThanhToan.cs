using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using BUS;
using DTO;

namespace GUI
{
    public partial class FrmThanhToan : Form
    {
        private readonly ThanhToanBUS _bus =
        new();
        private readonly PhieuKhamBUS _phieuKhamBus = new PhieuKhamBUS();

        public FrmThanhToan()
        {
            InitializeComponent();
            this.Load += FrmThanhToan_Load;
        }

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                cboPhieuKham.DisplayMember = "MaPK";
                cboPhieuKham.ValueMember = "MaPK";
                cboPhieuKham.DataSource = _phieuKhamBus.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách phiếu khám: " + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryGetPaymentAmounts(out decimal tongTien, out decimal bhyt)
        {
            bool totalValid = decimal.TryParse(txtTongTien.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out tongTien);
            bool insuranceValid = decimal.TryParse(txtBHYT.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out bhyt);

            if (!totalValid || !insuranceValid || tongTien < 0 || bhyt < 0 || bhyt > tongTien)
            {
                MessageBox.Show("Nhập số tiền hợp lệ; BHYT phải từ 0 đến tổng tiền.",
                    "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnTinhTien_Click(
        object sender,
        EventArgs e)
        {
            if (!TryGetPaymentAmounts(out decimal tongTien, out decimal bhyt))
                return;

            txtBenhNhanTra.Text = _bus.TinhTienBenhNhan(tongTien, bhyt)
                .ToString(CultureInfo.CurrentCulture);
        }

        private void btnThanhToan_Click(
            object sender,
            EventArgs e)
        {
            if (!TryGetPaymentAmounts(out decimal tongTien, out decimal bhyt))
                return;

            if (string.IsNullOrWhiteSpace(txtMaTT.Text) || cboPhieuKham.SelectedValue == null)
            {
                MessageBox.Show("Nhập mã thanh toán và chọn phiếu khám.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal benhNhanTra = _bus.TinhTienBenhNhan(tongTien, bhyt);
            txtBenhNhanTra.Text = benhNhanTra.ToString(CultureInfo.CurrentCulture);
            ThanhToanDTO dto = new ThanhToanDTO
            {
                MaTT = txtMaTT.Text.Trim(),
                MaPK = cboPhieuKham.SelectedValue.ToString(),
                TongTien = tongTien,
                TienBHYT = bhyt,
                TienBenhNhanTra = benhNhanTra,
                NgayThanhToan = DateTime.Now
            };

            var result = _bus.Insert(dto);
            MessageBox.Show(result.Message);
        }

        private void btnXemHoaDon_Click(
            object sender,
            EventArgs e)
        {
            string maTT = txtMaTT.Text.Trim();
            if (string.IsNullOrWhiteSpace(maTT))
            {
                MessageBox.Show("Nhập mã thanh toán để xem hóa đơn.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable hoaDon = _bus.GetById(maTT);
            if (hoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thanh toán này. Hãy lưu thanh toán trước.",
                    "Chưa có hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FrmHoaDon frm = new FrmHoaDon())
            {
                frm.LoadHoaDon(hoaDon);
                frm.ShowDialog(this);
            }
        }
    }
}
