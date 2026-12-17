using System;
using System.Windows.Forms;

namespace Bai01_HeThongQuanLySV_MDI
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
            MdiChildActivate += FormChinh_MdiChildActivate;
            FormClosing += FormChinh_FormClosing;
        }

        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T formMoi = new T();
            formMoi.MdiParent = this;
            formMoi.Show();
        }

        private void mnuMoSinhVien_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLySinhVien>();
        }

        private void mnuMoKhoaHoc_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLyKhoaHoc>();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool CoCuaSoDangMo()
        {
            if (MdiChildren.Length == 0)
            {
                MessageBox.Show(
                    "Chưa có cửa sổ nào để sắp xếp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void mnuSapXepTang_Click(object sender, EventArgs e)
        {
            if (!CoCuaSoDangMo()) return;
            LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuSapXepNgang_Click(object sender, EventArgs e)
        {
            if (!CoCuaSoDangMo()) return;
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuSapXepDoc_Click(object sender, EventArgs e)
        {
            if (!CoCuaSoDangMo()) return;
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            if (MdiChildren.Length == 0)
            {
                MessageBox.Show(
                    "Không có cửa sổ nào đang mở!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var chon = MessageBox.Show(
                $"Bạn có chắc muốn đóng tất cả {MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (chon == DialogResult.Yes)
            {
                foreach (Form child in MdiChildren)
                {
                    child.Close();
                }
            }
        }

        private void FormChinh_MdiChildActivate(object sender, EventArgs e)
        {
            if (ActiveMdiChild != null)
            {
                Text = $"Hệ Thống Quản Lý — HUTECH | Đang xem: {ActiveMdiChild.Text}";
            }
            else
            {
                Text = "Hệ Thống Quản Lý — HUTECH";
            }
        }

        private void FormChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MdiChildren.Length > 0)
            {
                var chon = MessageBox.Show(
                    "Đang có cửa sổ con đang mở. Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (chon != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}