using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai01_HeThongQuanLySV_MDI
{
    public partial class FormQuanLySinhVien : Form
    {
        private class SinhVienItem
        {
            public string MaSV { get; set; } = string.Empty;
            public string HoTen { get; set; } = string.Empty;
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; } = "Nam";
            public string Khoa { get; set; } = string.Empty;
            public double DiemTB { get; set; }
        }

        private readonly List<SinhVienItem> _danhSachSV = new List<SinhVienItem>();

        public FormQuanLySinhVien()
        {
            InitializeComponent();
            KhoiTaoKhoa();
            Load += FormQuanLySinhVien_Load;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
        }

        private void KhoiTaoKhoa()
        {
            if (cboKhoa.Items.Count == 0)
            {
                cboKhoa.Items.AddRange(new object[]
                {
                    "Công nghệ thông tin",
                    "Quản trị kinh doanh",
                    "Kỹ thuật Công trình",
                    "Ngôn ngữ Anh"
                });
            }
            if (cboKhoa.SelectedIndex < 0 && cboKhoa.Items.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
            rdoNam.Checked = true;
        }

        private void FormQuanLySinhVien_Load(object? sender, EventArgs e)
        {
            HienThiDanhSach(_danhSachSV);
        }

        private void HienThiDanhSach(IEnumerable<SinhVienItem> danhSach)
        {
            var duLieu = danhSach.Select(sv => new
            {
                sv.MaSV,
                sv.HoTen,
                NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                sv.GioiTinh,
                sv.Khoa,
                sv.DiemTB
            }).ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = duLieu;
        }

        private bool LayVaKiemTraDuLieu(out SinhVienItem sv, out string loi)
        {
            sv = new SinhVienItem();
            loi = string.Empty;

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diemText = txtDiemTB.Text.Trim();
            string khoa = cboKhoa.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV))
            {
                loi = "Vui lòng nhập Mã SV!";
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                loi = "Vui lòng nhập Họ và Tên!";
                txtHoTen.Focus();
                return false;
            }

            if (!double.TryParse(diemText, NumberStyles.Any, CultureInfo.InvariantCulture, out double diemTB) &&
                !double.TryParse(diemText, out diemTB))
            {
                loi = "Điểm TB phải là số hợp lệ!";
                txtDiemTB.Focus();
                return false;
            }

            if (diemTB < 0 || diemTB > 10)
            {
                loi = "Điểm TB phải nằm trong khoảng 0 đến 10!";
                txtDiemTB.Focus();
                return false;
            }

            sv = new SinhVienItem
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                Khoa = khoa,
                DiemTB = diemTB
            };

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!LayVaKiemTraDuLieu(out SinhVienItem svMoi, out string loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool trungMa = _danhSachSV.Any(x => string.Equals(x.MaSV, svMoi.MaSV, StringComparison.OrdinalIgnoreCase));
            if (trungMa)
            {
                MessageBox.Show("Mã SV đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            _danhSachSV.Add(svMoi);
            HienThiDanhSach(_danhSachSV);
            LamMoiNhapLieu();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!LayVaKiemTraDuLieu(out SinhVienItem svCapNhat, out string loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int viTri = _danhSachSV.FindIndex(x => string.Equals(x.MaSV, svCapNhat.MaSV, StringComparison.OrdinalIgnoreCase));
            if (viTri < 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên có Mã SV này để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _danhSachSV[viTri] = svCapNhat;
            HienThiDanhSach(_danhSachSV);
            LamMoiNhapLieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (string.IsNullOrWhiteSpace(maSV) && dgvSinhVien.CurrentRow != null)
            {
                maSV = dgvSinhVien.CurrentRow.Cells[0].Value?.ToString() ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Mã SV cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVienItem? svCanXoa = _danhSachSV.FirstOrDefault(x => string.Equals(x.MaSV, maSV, StringComparison.OrdinalIgnoreCase));
            if (svCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên '{svCanXoa.HoTen}' ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                _danhSachSV.Remove(svCanXoa);
                HienThiDanhSach(_danhSachSV);
                LamMoiNhapLieu();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhapLieu();
            txtTimKiem.Clear();
            HienThiDanhSach(_danhSachSV);
        }

        private void LamMoiNhapLieu()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                HienThiDanhSach(_danhSachSV);
                return;
            }

            var ketQua = _danhSachSV.Where(sv =>
                sv.MaSV.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                sv.HoTen.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            HienThiDanhSach(ketQua);
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSinhVien.Rows.Count) return;

            string? maSV = dgvSinhVien.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maSV)) return;

            SinhVienItem? sv = _danhSachSV.FirstOrDefault(x => x.MaSV == maSV);
            if (sv == null) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            rdoNam.Checked = sv.GioiTinh != "Nữ";
            cboKhoa.Text = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB.ToString(CultureInfo.InvariantCulture);
        }
    }
}