namespace PhamMemDocTruyenYelLow
{
    partial class frmTonghop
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTonghop));
            this.pntonghop = new System.Windows.Forms.Panel();
            this.btntruycap = new System.Windows.Forms.Button();
            this.btnreset = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.cmbtinhtrang = new System.Windows.Forms.ComboBox();
            this.txttheloai = new System.Windows.Forms.TextBox();
            this.txtmota = new System.Windows.Forms.TextBox();
            this.txttentruyen = new System.Windows.Forms.TextBox();
            this.lbltheloai = new System.Windows.Forms.Label();
            this.lblTinhtrang = new System.Windows.Forms.Label();
            this.txtmatruyen = new System.Windows.Forms.TextBox();
            this.lblmota = new System.Windows.Forms.Label();
            this.lbltentruyen = new System.Windows.Forms.Label();
            this.lblmatruyen = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvtonghop = new System.Windows.Forms.DataGridView();
            this.cSDLPhanMemDocTruyenDataSet = new PhamMemDocTruyenYelLow.CSDLPhanMemDocTruyenDataSet();
            this.pntonghop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtonghop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cSDLPhanMemDocTruyenDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // pntonghop
            // 
            this.pntonghop.BackColor = System.Drawing.Color.Linen;
            this.pntonghop.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pntonghop.BackgroundImage")));
            this.pntonghop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pntonghop.Controls.Add(this.btntruycap);
            this.pntonghop.Controls.Add(this.btnreset);
            this.pntonghop.Controls.Add(this.btnexit);
            this.pntonghop.Controls.Add(this.cmbtinhtrang);
            this.pntonghop.Controls.Add(this.txttheloai);
            this.pntonghop.Controls.Add(this.txtmota);
            this.pntonghop.Controls.Add(this.txttentruyen);
            this.pntonghop.Controls.Add(this.lbltheloai);
            this.pntonghop.Controls.Add(this.lblTinhtrang);
            this.pntonghop.Controls.Add(this.txtmatruyen);
            this.pntonghop.Controls.Add(this.lblmota);
            this.pntonghop.Controls.Add(this.lbltentruyen);
            this.pntonghop.Controls.Add(this.lblmatruyen);
            this.pntonghop.Controls.Add(this.label1);
            this.pntonghop.Controls.Add(this.dgvtonghop);
            this.pntonghop.Location = new System.Drawing.Point(1, 1);
            this.pntonghop.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pntonghop.Name = "pntonghop";
            this.pntonghop.Size = new System.Drawing.Size(858, 443);
            this.pntonghop.TabIndex = 0;
            this.pntonghop.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btntruycap
            // 
            this.btntruycap.Location = new System.Drawing.Point(589, 361);
            this.btntruycap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btntruycap.Name = "btntruycap";
            this.btntruycap.Size = new System.Drawing.Size(139, 29);
            this.btntruycap.TabIndex = 24;
            this.btntruycap.Text = "Truy cập truyện";
            this.btntruycap.UseVisualStyleBackColor = true;
            this.btntruycap.Click += new System.EventHandler(this.btntruycap_Click);
            // 
            // btnreset
            // 
            this.btnreset.Location = new System.Drawing.Point(378, 361);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(114, 42);
            this.btnreset.TabIndex = 21;
            this.btnreset.Text = "reset";
            this.btnreset.UseVisualStyleBackColor = true;
            this.btnreset.Click += new System.EventHandler(this.btnreset_Click);
            // 
            // btnexit
            // 
            this.btnexit.Location = new System.Drawing.Point(760, 386);
            this.btnexit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(73, 36);
            this.btnexit.TabIndex = 20;
            this.btnexit.Text = "exit";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // cmbtinhtrang
            // 
            this.cmbtinhtrang.FormattingEnabled = true;
            this.cmbtinhtrang.Items.AddRange(new object[] {
            "Đã hoàn",
            "Dừng truyện",
            "Đang tiến hành"});
            this.cmbtinhtrang.Location = new System.Drawing.Point(511, 251);
            this.cmbtinhtrang.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbtinhtrang.Name = "cmbtinhtrang";
            this.cmbtinhtrang.Size = new System.Drawing.Size(304, 21);
            this.cmbtinhtrang.TabIndex = 13;
            // 
            // txttheloai
            // 
            this.txttheloai.Location = new System.Drawing.Point(511, 297);
            this.txttheloai.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txttheloai.Multiline = true;
            this.txttheloai.Name = "txttheloai";
            this.txttheloai.Size = new System.Drawing.Size(304, 18);
            this.txttheloai.TabIndex = 12;
            // 
            // txtmota
            // 
            this.txtmota.Location = new System.Drawing.Point(511, 204);
            this.txtmota.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtmota.Multiline = true;
            this.txtmota.Name = "txtmota";
            this.txtmota.Size = new System.Drawing.Size(304, 18);
            this.txtmota.TabIndex = 11;
            // 
            // txttentruyen
            // 
            this.txttentruyen.Location = new System.Drawing.Point(511, 157);
            this.txttentruyen.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txttentruyen.Multiline = true;
            this.txttentruyen.Name = "txttentruyen";
            this.txttentruyen.Size = new System.Drawing.Size(304, 18);
            this.txttentruyen.TabIndex = 10;
            // 
            // lbltheloai
            // 
            this.lbltheloai.AutoSize = true;
            this.lbltheloai.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltheloai.Location = new System.Drawing.Point(388, 297);
            this.lbltheloai.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltheloai.Name = "lbltheloai";
            this.lbltheloai.Size = new System.Drawing.Size(67, 19);
            this.lbltheloai.TabIndex = 9;
            this.lbltheloai.Text = "Thể Loại";
            // 
            // lblTinhtrang
            // 
            this.lblTinhtrang.AutoSize = true;
            this.lblTinhtrang.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTinhtrang.Location = new System.Drawing.Point(388, 251);
            this.lblTinhtrang.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTinhtrang.Name = "lblTinhtrang";
            this.lblTinhtrang.Size = new System.Drawing.Size(79, 19);
            this.lblTinhtrang.TabIndex = 8;
            this.lblTinhtrang.Text = "Tình trạng";
            // 
            // txtmatruyen
            // 
            this.txtmatruyen.Location = new System.Drawing.Point(511, 108);
            this.txtmatruyen.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtmatruyen.Name = "txtmatruyen";
            this.txtmatruyen.Size = new System.Drawing.Size(304, 20);
            this.txtmatruyen.TabIndex = 7;
            // 
            // lblmota
            // 
            this.lblmota.AutoSize = true;
            this.lblmota.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmota.Location = new System.Drawing.Point(388, 204);
            this.lblmota.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblmota.Name = "lblmota";
            this.lblmota.Size = new System.Drawing.Size(49, 19);
            this.lblmota.TabIndex = 4;
            this.lblmota.Text = "Mô tả";
            // 
            // lbltentruyen
            // 
            this.lbltentruyen.AutoSize = true;
            this.lbltentruyen.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltentruyen.Location = new System.Drawing.Point(388, 157);
            this.lbltentruyen.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltentruyen.Name = "lbltentruyen";
            this.lbltentruyen.Size = new System.Drawing.Size(83, 19);
            this.lbltentruyen.TabIndex = 3;
            this.lbltentruyen.Text = "Tên truyện";
            // 
            // lblmatruyen
            // 
            this.lblmatruyen.AutoSize = true;
            this.lblmatruyen.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmatruyen.Location = new System.Drawing.Point(388, 107);
            this.lblmatruyen.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblmatruyen.Name = "lblmatruyen";
            this.lblmatruyen.Size = new System.Drawing.Size(79, 19);
            this.lblmatruyen.TabIndex = 2;
            this.lblmatruyen.Text = "Mã truyện";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("#9Slide05 Anna Clara", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(457, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thông tin truyện";
            // 
            // dgvtonghop
            // 
            this.dgvtonghop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtonghop.Location = new System.Drawing.Point(8, 12);
            this.dgvtonghop.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvtonghop.Name = "dgvtonghop";
            this.dgvtonghop.RowTemplate.Height = 28;
            this.dgvtonghop.Size = new System.Drawing.Size(356, 415);
            this.dgvtonghop.TabIndex = 0;
            this.dgvtonghop.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cSDLPhanMemDocTruyenDataSet
            // 
            this.cSDLPhanMemDocTruyenDataSet.DataSetName = "CSDLPhanMemDocTruyenDataSet";
            this.cSDLPhanMemDocTruyenDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // frmTonghop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 441);
            this.Controls.Add(this.pntonghop);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmTonghop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tonghop";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTonghop_Load);
            this.pntonghop.ResumeLayout(false);
            this.pntonghop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtonghop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cSDLPhanMemDocTruyenDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pntonghop;
        private System.Windows.Forms.DataGridView dgvtonghop;
        private System.Windows.Forms.ComboBox cmbtinhtrang;
        private System.Windows.Forms.TextBox txttheloai;
        private System.Windows.Forms.TextBox txtmota;
        private System.Windows.Forms.TextBox txttentruyen;
        private System.Windows.Forms.Label lbltheloai;
        private System.Windows.Forms.Label lblTinhtrang;
        private System.Windows.Forms.TextBox txtmatruyen;
        private System.Windows.Forms.Label lblmota;
        private System.Windows.Forms.Label lbltentruyen;
        private System.Windows.Forms.Label lblmatruyen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnreset;
        private System.Windows.Forms.Button btntruycap;
        private CSDLPhanMemDocTruyenDataSet cSDLPhanMemDocTruyenDataSet;
    }
}