using System;
using System.Windows.Forms;

namespace Bai01_HeThongQuanLySV_MDI
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenKH.Text.Trim();
            int soTinChi = (int)nudSoTinChi.Value;

            if (string.IsNullOrWhiteSpace(maKH) || string.IsNullOrWhiteSpace(tenKH))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Mã khóa học và Tên khóa học!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (soTinChi <= 0)
            {
                MessageBox.Show(
                    "Số tín chỉ phải lớn hơn 0!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lstKhoaHoc.Rows.Add(maKH, tenKH, soTinChi);

            txtMaKH.Clear();
            txtTenKH.Clear();
            nudSoTinChi.Value = 1;
            txtMaKH.Focus();
        }
    }
}