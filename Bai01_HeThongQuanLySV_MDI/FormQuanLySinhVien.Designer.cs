
namespace Bai01_HeThongQuanLySV_MDI
{
    partial class FormQuanLySinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            txtDiemTB = new TextBox();
            label5 = new Label();
            cboKhoa = new ComboBox();
            label6 = new Label();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            label7 = new Label();
            dgvSinhVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(119, 44);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(125, 27);
            txtMaSV.TabIndex = 0;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(473, 47);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(125, 27);
            txtHoTen.TabIndex = 1;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(119, 114);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(191, 27);
            dtpNgaySinh.TabIndex = 2;
            dtpNgaySinh.ValueChanged += dtpNgaySinh_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 47);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 3;
            label1.Text = "Mã SV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(336, 54);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 4;
            label2.Text = "Họ Tên: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 114);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 5;
            label3.Text = "Ngày Sinh: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(324, 119);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 6;
            label4.Text = "Giới Tính: ";
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(415, 119);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 7;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(493, 119);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(54, 24);
            rdoNu.TabIndex = 8;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(663, 119);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(125, 27);
            txtDiemTB.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(583, 124);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 10;
            label5.Text = "Điểm TB:";
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(119, 181);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(151, 28);
            cboKhoa.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 184);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 12;
            label6.Text = "Khoa:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Location = new Point(50, 235);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 76);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.Cyan;
            btnCapNhat.Location = new Point(191, 235);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 76);
            btnCapNhat.TabIndex = 14;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(0, 0, 192);
            btnXoa.Location = new Point(363, 235);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 76);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnCapNhat_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.Fuchsia;
            btnLamMoi.Location = new Point(528, 235);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 76);
            btnLamMoi.TabIndex = 16;
            btnLamMoi.Text = "Làm mới ";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(191, 329);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(431, 27);
            txtTimKiem.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(50, 329);
            label7.Name = "label7";
            label7.Size = new Size(75, 20);
            label7.TabIndex = 18;
            label7.Text = "Tìm Kiếm:";
            label7.Click += label7_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(50, 372);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(654, 149);
            dgvSinhVien.TabIndex = 19;
            // 
            // FormQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 557);
            Controls.Add(dgvSinhVien);
            Controls.Add(label7);
            Controls.Add(txtTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(label6);
            Controls.Add(cboKhoa);
            Controls.Add(label5);
            Controls.Add(txtDiemTB);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSV);
            Name = "FormQuanLySinhVien";
            Text = "FormQuanLySinhVien";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private DateTimePicker dtpNgaySinh;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private TextBox txtDiemTB;
        private Label label5;
        private ComboBox cboKhoa;
        private Label label6;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;
        private TextBox txtTimKiem;
        private Label label7;
        private DataGridView dgvSinhVien;
    }
}