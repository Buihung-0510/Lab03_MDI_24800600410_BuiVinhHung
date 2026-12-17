
namespace Bai01_HeThongQuanLySV_MDI
{
    partial class FormQuanLyKhoaHoc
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
            txtMaKH = new TextBox();
            txtTenKH = new TextBox();
            nudSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lstKhoaHoc = new DataGridView();
            Colum1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lstKhoaHoc).BeginInit();
            SuspendLayout();
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(249, 40);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(237, 27);
            txtMaKH.TabIndex = 0;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(249, 111);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(237, 27);
            txtTenKH.TabIndex = 1;
            txtTenKH.TextChanged += textBox2_TextChanged;
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(249, 186);
            nudSoTinChi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(150, 27);
            nudSoTinChi.TabIndex = 2;
            nudSoTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.BackColor = SystemColors.ActiveCaption;
            btnThemKhoaHoc.Location = new Point(529, 147);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(94, 75);
            btnThemKhoaHoc.TabIndex = 3;
            btnThemKhoaHoc.Text = "Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 39);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 4;
            label1.Text = "Mã khóa học:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 118);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 5;
            label2.Text = "Tên khóa học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 188);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 6;
            label3.Text = "Số tín chỉ:";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lstKhoaHoc.Columns.AddRange(new DataGridViewColumn[] { Colum1, Column2, Column3 });
            lstKhoaHoc.Location = new Point(67, 278);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.RowHeadersWidth = 51;
            lstKhoaHoc.Size = new Size(631, 160);
            lstKhoaHoc.TabIndex = 7;
            // 
            // Colum1
            // 
            Colum1.HeaderText = "1";
            Colum1.MinimumWidth = 6;
            Colum1.Name = "Colum1";
            Colum1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "2";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "3";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstKhoaHoc);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(nudSoTinChi);
            Controls.Add(txtTenKH);
            Controls.Add(txtMaKH);
            Name = "FormQuanLyKhoaHoc";
            Text = "FormQuanLyKhoaHoc";
            Load += FormQuanLyKhoaHoc_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ((System.ComponentModel.ISupportInitialize)lstKhoaHoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void FormQuanLyKhoaHoc_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox txtMaKH;
        private TextBox txtTenKH;
        private NumericUpDown nudSoTinChi;
        private Button btnThemKhoaHoc;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView lstKhoaHoc;
        private DataGridViewTextBoxColumn Colum1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
    }
}