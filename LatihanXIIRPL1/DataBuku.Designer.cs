namespace LatihanXIIRPL1
{
    partial class DataBuku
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
            lblID = new Label();
            lblISBN = new Label();
            lblPengarang = new Label();
            lbllJudukBuku = new Label();
            lblPenerbit = new Label();
            txtID = new TextBox();
            txtPenerbit = new TextBox();
            txtJudulBuku = new TextBox();
            txtPengarang = new TextBox();
            txtISBN = new TextBox();
            tblTahunTerbit = new Label();
            txtTahunTerbit = new TextBox();
            dgvBuku = new DataGridView();
            dgID = new DataGridViewTextBoxColumn();
            dgISBN = new DataGridViewTextBoxColumn();
            dgPengarang = new DataGridViewTextBoxColumn();
            dgJudulBuku = new DataGridViewTextBoxColumn();
            dgPenerbit = new DataGridViewTextBoxColumn();
            dgTahunTerbit = new DataGridViewTextBoxColumn();
            btnSimpan = new Button();
            btnHapus = new Button();
            btnTutup = new Button();
            lblDataBuku = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).BeginInit();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(41, 101);
            lblID.Name = "lblID";
            lblID.Size = new Size(24, 20);
            lblID.TabIndex = 0;
            lblID.Text = "ID";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(41, 144);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(41, 20);
            lblISBN.TabIndex = 1;
            lblISBN.Text = "ISBN";
            // 
            // lblPengarang
            // 
            lblPengarang.AutoSize = true;
            lblPengarang.Location = new Point(41, 188);
            lblPengarang.Name = "lblPengarang";
            lblPengarang.Size = new Size(79, 20);
            lblPengarang.TabIndex = 2;
            lblPengarang.Text = "Pengarang";
            // 
            // lbllJudukBuku
            // 
            lbllJudukBuku.AutoSize = true;
            lbllJudukBuku.Location = new Point(41, 235);
            lbllJudukBuku.Name = "lbllJudukBuku";
            lbllJudukBuku.Size = new Size(79, 20);
            lbllJudukBuku.TabIndex = 3;
            lbllJudukBuku.Text = "Judul Buku";
            // 
            // lblPenerbit
            // 
            lblPenerbit.AutoSize = true;
            lblPenerbit.Location = new Point(41, 280);
            lblPenerbit.Name = "lblPenerbit";
            lblPenerbit.Size = new Size(63, 20);
            lblPenerbit.TabIndex = 4;
            lblPenerbit.Text = "Penerbit";
            // 
            // txtID
            // 
            txtID.Location = new Point(208, 94);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 5;
            txtID.TextChanged += tbID_TextChanged;
            // 
            // txtPenerbit
            // 
            txtPenerbit.Location = new Point(208, 273);
            txtPenerbit.Name = "txtPenerbit";
            txtPenerbit.Size = new Size(218, 27);
            txtPenerbit.TabIndex = 6;
            // 
            // txtJudulBuku
            // 
            txtJudulBuku.Location = new Point(208, 228);
            txtJudulBuku.Name = "txtJudulBuku";
            txtJudulBuku.Size = new Size(218, 27);
            txtJudulBuku.TabIndex = 7;
            // 
            // txtPengarang
            // 
            txtPengarang.Location = new Point(208, 181);
            txtPengarang.Name = "txtPengarang";
            txtPengarang.Size = new Size(218, 27);
            txtPengarang.TabIndex = 8;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(208, 137);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(218, 27);
            txtISBN.TabIndex = 9;
            // 
            // tblTahunTerbit
            // 
            tblTahunTerbit.AutoSize = true;
            tblTahunTerbit.Location = new Point(41, 322);
            tblTahunTerbit.Name = "tblTahunTerbit";
            tblTahunTerbit.Size = new Size(89, 20);
            tblTahunTerbit.TabIndex = 10;
            tblTahunTerbit.Text = "Tahun Terbit";
            // 
            // txtTahunTerbit
            // 
            txtTahunTerbit.Location = new Point(208, 315);
            txtTahunTerbit.Name = "txtTahunTerbit";
            txtTahunTerbit.Size = new Size(125, 27);
            txtTahunTerbit.TabIndex = 11;
            // 
            // dgvBuku
            // 
            dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuku.Columns.AddRange(new DataGridViewColumn[] { dgID, dgISBN, dgPengarang, dgJudulBuku, dgPenerbit, dgTahunTerbit });
            dgvBuku.Location = new Point(41, 416);
            dgvBuku.Name = "dgvBuku";
            dgvBuku.RowHeadersWidth = 51;
            dgvBuku.Size = new Size(800, 147);
            dgvBuku.TabIndex = 12;
            dgvBuku.CellContentClick += dgvBuku_CellContentClick;
            // 
            // dgID
            // 
            dgID.HeaderText = "ID";
            dgID.MinimumWidth = 6;
            dgID.Name = "dgID";
            dgID.Width = 125;
            // 
            // dgISBN
            // 
            dgISBN.HeaderText = "ISBN";
            dgISBN.MinimumWidth = 6;
            dgISBN.Name = "dgISBN";
            dgISBN.Width = 125;
            // 
            // dgPengarang
            // 
            dgPengarang.HeaderText = "Pengarang";
            dgPengarang.MinimumWidth = 6;
            dgPengarang.Name = "dgPengarang";
            dgPengarang.Width = 125;
            // 
            // dgJudulBuku
            // 
            dgJudulBuku.HeaderText = "Judul Buku";
            dgJudulBuku.MinimumWidth = 6;
            dgJudulBuku.Name = "dgJudulBuku";
            dgJudulBuku.Width = 125;
            // 
            // dgPenerbit
            // 
            dgPenerbit.HeaderText = "Penerbit";
            dgPenerbit.MinimumWidth = 6;
            dgPenerbit.Name = "dgPenerbit";
            dgPenerbit.Width = 125;
            // 
            // dgTahunTerbit
            // 
            dgTahunTerbit.HeaderText = "Tahun Terbit";
            dgTahunTerbit.MinimumWidth = 6;
            dgTahunTerbit.Name = "dgTahunTerbit";
            dgTahunTerbit.Width = 125;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(208, 359);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(94, 29);
            btnSimpan.TabIndex = 13;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(325, 359);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(94, 29);
            btnHapus.TabIndex = 14;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnTutup
            // 
            btnTutup.Location = new Point(450, 359);
            btnTutup.Name = "btnTutup";
            btnTutup.Size = new Size(94, 29);
            btnTutup.TabIndex = 15;
            btnTutup.Text = "Tutup";
            btnTutup.UseVisualStyleBackColor = true;
            btnTutup.Click += btnTutup_Click;
            // 
            // lblDataBuku
            // 
            lblDataBuku.AutoSize = true;
            lblDataBuku.Font = new Font("SimSun", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataBuku.Location = new Point(367, 18);
            lblDataBuku.Name = "lblDataBuku";
            lblDataBuku.Size = new Size(177, 34);
            lblDataBuku.TabIndex = 16;
            lblDataBuku.Text = "DATA BUKU";
            lblDataBuku.Click += lblDataBuku_Click;
            // 
            // DataBuku
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 641);
            Controls.Add(lblDataBuku);
            Controls.Add(btnTutup);
            Controls.Add(btnHapus);
            Controls.Add(btnSimpan);
            Controls.Add(dgvBuku);
            Controls.Add(txtTahunTerbit);
            Controls.Add(tblTahunTerbit);
            Controls.Add(txtISBN);
            Controls.Add(txtPengarang);
            Controls.Add(txtJudulBuku);
            Controls.Add(txtPenerbit);
            Controls.Add(txtID);
            Controls.Add(lblPenerbit);
            Controls.Add(lbllJudukBuku);
            Controls.Add(lblPengarang);
            Controls.Add(lblISBN);
            Controls.Add(lblID);
            Name = "DataBuku";
            Text = "DataBuku";
            Load += DataBuku_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBuku).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Label lblISBN;
        private Label lblPengarang;
        private Label lbllJudukBuku;
        private Label lblPenerbit;
        private TextBox txtID;
        private TextBox txtPenerbit;
        private TextBox txtJudulBuku;
        private TextBox txtPengarang;
        private TextBox txtISBN;
        private Label tblTahunTerbit;
        private TextBox txtTahunTerbit;
        private DataGridView dgvBuku;
        private DataGridViewTextBoxColumn dgID;
        private DataGridViewTextBoxColumn dgISBN;
        private DataGridViewTextBoxColumn dgPengarang;
        private DataGridViewTextBoxColumn dgJudulBuku;
        private DataGridViewTextBoxColumn dgPenerbit;
        private DataGridViewTextBoxColumn dgTahunTerbit;
        private Button btnSimpan;
        private Button btnHapus;
        private Button btnTutup;
        private Label lblDataBuku;
    }
}