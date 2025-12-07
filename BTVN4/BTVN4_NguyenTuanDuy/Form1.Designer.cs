namespace BTVN4_NguyenTuanDuy
{
    partial class frmQuanLiSinhVien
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.radMale = new System.Windows.Forms.RadioButton();
            this.radFemale = new System.Windows.Forms.RadioButton();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.lblChuyenNganh = new System.Windows.Forms.Label();
            this.lblMSSV = new System.Windows.Forms.Label();
            this.cmbFaculty = new System.Windows.Forms.ComboBox();
            this.dgvStudent = new System.Windows.Forms.DataGridView();
            this.MSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ho_va_Ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gioi_Tinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Khoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtAverageScore = new System.Windows.Forms.TextBox();
            this.lblTongSVNam = new System.Windows.Forms.Label();
            this.lblTongSVNu = new System.Windows.Forms.Label();
            this.lblNam = new System.Windows.Forms.Label();
            this.lblNu = new System.Windows.Forms.Label();
            this.txtTongNam = new System.Windows.Forms.TextBox();
            this.txtTongNu = new System.Windows.Forms.TextBox();
            this.btnAddOrUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(360, 29);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(761, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HE THONG QUAN LI SINH VIEN";
            // 
            // radMale
            // 
            this.radMale.AutoSize = true;
            this.radMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.radMale.Location = new System.Drawing.Point(290, 394);
            this.radMale.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.radMale.Name = "radMale";
            this.radMale.Size = new System.Drawing.Size(102, 35);
            this.radMale.TabIndex = 3;
            this.radMale.TabStop = true;
            this.radMale.Text = "Nam";
            this.radMale.UseVisualStyleBackColor = true;
            // 
            // radFemale
            // 
            this.radFemale.AutoSize = true;
            this.radFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.radFemale.Location = new System.Drawing.Point(440, 394);
            this.radFemale.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.radFemale.Name = "radFemale";
            this.radFemale.Size = new System.Drawing.Size(80, 35);
            this.radFemale.TabIndex = 4;
            this.radFemale.TabStop = true;
            this.radFemale.Text = "Nu";
            this.radFemale.UseVisualStyleBackColor = true;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblThongTin.Location = new System.Drawing.Point(38, 171);
            this.lblThongTin.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(308, 36);
            this.lblThongTin.TabIndex = 5;
            this.lblThongTin.Text = "Thong Tin Sinh Vien";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblHoTen.Location = new System.Drawing.Point(40, 324);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(154, 31);
            this.lblHoTen.TabIndex = 6;
            this.lblHoTen.Text = "Ho va Ten: ";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblGioiTinh.Location = new System.Drawing.Point(40, 394);
            this.lblGioiTinh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(137, 31);
            this.lblGioiTinh.TabIndex = 7;
            this.lblGioiTinh.Text = "Gioi Tinh: ";
            // 
            // lblDiemTB
            // 
            this.lblDiemTB.AutoSize = true;
            this.lblDiemTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDiemTB.Location = new System.Drawing.Point(40, 462);
            this.lblDiemTB.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Size = new System.Drawing.Size(134, 31);
            this.lblDiemTB.TabIndex = 8;
            this.lblDiemTB.Text = "Diem TB: ";
            // 
            // lblChuyenNganh
            // 
            this.lblChuyenNganh.AutoSize = true;
            this.lblChuyenNganh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblChuyenNganh.Location = new System.Drawing.Point(40, 529);
            this.lblChuyenNganh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChuyenNganh.Name = "lblChuyenNganh";
            this.lblChuyenNganh.Size = new System.Drawing.Size(210, 31);
            this.lblChuyenNganh.TabIndex = 10;
            this.lblChuyenNganh.Text = "Chuyen Nganh: ";
            // 
            // lblMSSV
            // 
            this.lblMSSV.AutoSize = true;
            this.lblMSSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMSSV.Location = new System.Drawing.Point(40, 257);
            this.lblMSSV.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMSSV.Name = "lblMSSV";
            this.lblMSSV.Size = new System.Drawing.Size(105, 31);
            this.lblMSSV.TabIndex = 12;
            this.lblMSSV.Text = "MSSV: ";
            // 
            // cmbFaculty
            // 
            this.cmbFaculty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cmbFaculty.FormattingEnabled = true;
            this.cmbFaculty.Items.AddRange(new object[] {
            "QTKD",
            "CNTT",
            "NNA"});
            this.cmbFaculty.Location = new System.Drawing.Point(290, 523);
            this.cmbFaculty.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbFaculty.Name = "cmbFaculty";
            this.cmbFaculty.Size = new System.Drawing.Size(396, 39);
            this.cmbFaculty.TabIndex = 13;
            // 
            // dgvStudent
            // 
            this.dgvStudent.AllowUserToAddRows = false;
            this.dgvStudent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MSSV,
            this.Ho_va_Ten,
            this.Gioi_Tinh,
            this.DTB,
            this.Khoa});
            this.dgvStudent.Location = new System.Drawing.Point(740, 115);
            this.dgvStudent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dgvStudent.Name = "dgvStudent";
            this.dgvStudent.RowHeadersVisible = false;
            this.dgvStudent.RowHeadersWidth = 82;
            this.dgvStudent.Size = new System.Drawing.Size(1100, 615);
            this.dgvStudent.TabIndex = 14;
            this.dgvStudent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudent_CellClick);
            // 
            // MSSV
            // 
            this.MSSV.HeaderText = "MSSV";
            this.MSSV.MinimumWidth = 10;
            this.MSSV.Name = "MSSV";
            // 
            // Ho_va_Ten
            // 
            this.Ho_va_Ten.HeaderText = "Ho va Ten";
            this.Ho_va_Ten.MinimumWidth = 10;
            this.Ho_va_Ten.Name = "Ho_va_Ten";
            // 
            // Gioi_Tinh
            // 
            this.Gioi_Tinh.HeaderText = "Gioi Tinh";
            this.Gioi_Tinh.MinimumWidth = 10;
            this.Gioi_Tinh.Name = "Gioi_Tinh";
            // 
            // DTB
            // 
            this.DTB.HeaderText = "DTB";
            this.DTB.MinimumWidth = 10;
            this.DTB.Name = "DTB";
            // 
            // Khoa
            // 
            this.Khoa.HeaderText = "Khoa";
            this.Khoa.MinimumWidth = 10;
            this.Khoa.Name = "Khoa";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtFullName.Location = new System.Drawing.Point(290, 318);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(396, 38);
            this.txtFullName.TabIndex = 16;
            // 
            // txtAverageScore
            // 
            this.txtAverageScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtAverageScore.Location = new System.Drawing.Point(290, 456);
            this.txtAverageScore.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtAverageScore.Name = "txtAverageScore";
            this.txtAverageScore.Size = new System.Drawing.Size(396, 38);
            this.txtAverageScore.TabIndex = 17;
            // 
            // lblTongSVNam
            // 
            this.lblTongSVNam.AutoSize = true;
            this.lblTongSVNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongSVNam.Location = new System.Drawing.Point(740, 760);
            this.lblTongSVNam.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTongSVNam.Name = "lblTongSVNam";
            this.lblTongSVNam.Size = new System.Drawing.Size(198, 31);
            this.lblTongSVNam.TabIndex = 18;
            this.lblTongSVNam.Text = "Tong SV Nam: ";
            // 
            // lblTongSVNu
            // 
            this.lblTongSVNu.AutoSize = true;
            this.lblTongSVNu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongSVNu.Location = new System.Drawing.Point(1240, 760);
            this.lblTongSVNu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTongSVNu.Name = "lblTongSVNu";
            this.lblTongSVNu.Size = new System.Drawing.Size(176, 31);
            this.lblTongSVNu.TabIndex = 19;
            this.lblTongSVNu.Text = "Tong SV Nu: ";
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNam.Location = new System.Drawing.Point(980, 762);
            this.lblNam.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(64, 29);
            this.lblNam.TabIndex = 20;
            this.lblNam.Text = "Nam";
            // 
            // lblNu
            // 
            this.lblNu.AutoSize = true;
            this.lblNu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNu.Location = new System.Drawing.Point(1446, 762);
            this.lblNu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNu.Name = "lblNu";
            this.lblNu.Size = new System.Drawing.Size(44, 29);
            this.lblNu.TabIndex = 21;
            this.lblNu.Text = "Nu";
            // 
            // txtTongNam
            // 
            this.txtTongNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTongNam.Location = new System.Drawing.Point(1070, 754);
            this.txtTongNam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtTongNam.Name = "txtTongNam";
            this.txtTongNam.ReadOnly = true;
            this.txtTongNam.Size = new System.Drawing.Size(116, 38);
            this.txtTongNam.TabIndex = 22;
            this.txtTongNam.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTongNu
            // 
            this.txtTongNu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTongNu.Location = new System.Drawing.Point(1510, 754);
            this.txtTongNu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtTongNu.Name = "txtTongNu";
            this.txtTongNu.ReadOnly = true;
            this.txtTongNu.Size = new System.Drawing.Size(116, 38);
            this.txtTongNu.TabIndex = 23;
            this.txtTongNu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAddOrUpdate
            // 
            this.btnAddOrUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddOrUpdate.Location = new System.Drawing.Point(46, 615);
            this.btnAddOrUpdate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAddOrUpdate.Name = "btnAddOrUpdate";
            this.btnAddOrUpdate.Size = new System.Drawing.Size(300, 67);
            this.btnAddOrUpdate.TabIndex = 24;
            this.btnAddOrUpdate.Text = "Them / Sua";
            this.btnAddOrUpdate.UseVisualStyleBackColor = true;
            this.btnAddOrUpdate.Click += new System.EventHandler(this.btnAddOrUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDelete.Location = new System.Drawing.Point(390, 615);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(300, 67);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Xoa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtStudentID
            // 
            this.txtStudentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtStudentID.Location = new System.Drawing.Point(290, 251);
            this.txtStudentID.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(396, 38);
            this.txtStudentID.TabIndex = 15;
            // 
            // frmQuanLiSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1880, 837);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAddOrUpdate);
            this.Controls.Add(this.txtTongNu);
            this.Controls.Add(this.txtTongNam);
            this.Controls.Add(this.lblNu);
            this.Controls.Add(this.lblNam);
            this.Controls.Add(this.lblTongSVNu);
            this.Controls.Add(this.lblTongSVNam);
            this.Controls.Add(this.txtAverageScore);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtStudentID);
            this.Controls.Add(this.dgvStudent);
            this.Controls.Add(this.cmbFaculty);
            this.Controls.Add(this.lblMSSV);
            this.Controls.Add(this.lblChuyenNganh);
            this.Controls.Add(this.lblDiemTB);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.radFemale);
            this.Controls.Add(this.radMale);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MaximizeBox = false;
            this.Name = "frmQuanLiSinhVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quan Li Sinh Vien - Nguyen Tuan Duy";
            this.Load += new System.EventHandler(this.frmQuanLiSinhVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.RadioButton radMale;
        private System.Windows.Forms.RadioButton radFemale;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.Label lblChuyenNganh;
        private System.Windows.Forms.Label lblMSSV;
        private System.Windows.Forms.ComboBox cmbFaculty;
        private System.Windows.Forms.DataGridView dgvStudent;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtAverageScore;
        private System.Windows.Forms.Label lblTongSVNam;
        private System.Windows.Forms.Label lblTongSVNu;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.Label lblNu;
        private System.Windows.Forms.TextBox txtTongNam;
        private System.Windows.Forms.TextBox txtTongNu;
        private System.Windows.Forms.Button btnAddOrUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn MSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ho_va_Ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gioi_Tinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn DTB;
        private System.Windows.Forms.DataGridViewTextBoxColumn Khoa;
        private System.Windows.Forms.TextBox txtStudentID;
    }
}
