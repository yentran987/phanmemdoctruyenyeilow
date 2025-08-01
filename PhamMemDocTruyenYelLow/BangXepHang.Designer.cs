namespace PhamMemDocTruyenYelLow
{
    partial class frmBangXepHang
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangXepHang));
            this.rankingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cSDLPhanMemDocTruyenDataSet = new PhamMemDocTruyenYelLow.CSDLPhanMemDocTruyenDataSet();
            this.rankingTableAdapter = new PhamMemDocTruyenYelLow.CSDLPhanMemDocTruyenDataSetTableAdapters.RankingTableAdapter();
            this.label2 = new System.Windows.Forms.Label();
            this.txttentruyen = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtthuhang = new System.Windows.Forms.TextBox();
            this.btnexit = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.btnreset = new System.Windows.Forms.Button();
            this.btntruycap = new System.Windows.Forms.Button();
            this.pnbangxephang = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtdiemdanhgia = new System.Windows.Forms.TextBox();
            this.txtmatruyen = new System.Windows.Forms.TextBox();
            this.lblmatruyen = new System.Windows.Forms.Label();
            this.dgvBXH = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.rankingBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cSDLPhanMemDocTruyenDataSet)).BeginInit();
            this.pnbangxephang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBXH)).BeginInit();
            this.SuspendLayout();
            // 
            // rankingBindingSource
            // 
            this.rankingBindingSource.DataMember = "Ranking";
            this.rankingBindingSource.DataSource = this.cSDLPhanMemDocTruyenDataSet;
            // 
            // cSDLPhanMemDocTruyenDataSet
            // 
            this.cSDLPhanMemDocTruyenDataSet.DataSetName = "CSDLPhanMemDocTruyenDataSet";
            this.cSDLPhanMemDocTruyenDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rankingTableAdapter
            // 
            this.rankingTableAdapter.ClearBeforeFill = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(715, 406);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 28);
            this.label2.TabIndex = 36;
            this.label2.Text = "Tên truyện";
            // 
            // txttentruyen
            // 
            this.txttentruyen.Location = new System.Drawing.Point(659, 451);
            this.txttentruyen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txttentruyen.Multiline = true;
            this.txttentruyen.Name = "txttentruyen";
            this.txttentruyen.Size = new System.Drawing.Size(331, 29);
            this.txttentruyen.TabIndex = 37;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(715, 188);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 28);
            this.label5.TabIndex = 43;
            this.label5.Text = "Thứ hạng";
            // 
            // txtthuhang
            // 
            this.txtthuhang.Location = new System.Drawing.Point(659, 233);
            this.txtthuhang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtthuhang.Multiline = true;
            this.txtthuhang.Name = "txtthuhang";
            this.txtthuhang.Size = new System.Drawing.Size(324, 29);
            this.txtthuhang.TabIndex = 44;
            // 
            // btnexit
            // 
            this.btnexit.Location = new System.Drawing.Point(1082, 290);
            this.btnexit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(135, 65);
            this.btnexit.TabIndex = 49;
            this.btnexit.Text = "Exit";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("#9Slide05 Legendaria", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(252, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(804, 76);
            this.label9.TabIndex = 50;
            this.label9.Text = "Bảng xếp hạng truyện theo điểm đánh giá";
            // 
            // btnreset
            // 
            this.btnreset.Location = new System.Drawing.Point(1082, 394);
            this.btnreset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(135, 65);
            this.btnreset.TabIndex = 59;
            this.btnreset.Text = "Reset";
            this.btnreset.UseVisualStyleBackColor = true;
            this.btnreset.Click += new System.EventHandler(this.btnreset_Click);
            // 
            // btntruycap
            // 
            this.btntruycap.Location = new System.Drawing.Point(1082, 500);
            this.btntruycap.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btntruycap.Name = "btntruycap";
            this.btntruycap.Size = new System.Drawing.Size(135, 65);
            this.btntruycap.TabIndex = 60;
            this.btntruycap.Text = "Truy cập truyện";
            this.btntruycap.UseVisualStyleBackColor = true;
            this.btntruycap.Click += new System.EventHandler(this.btntruycap_Click);
            // 
            // pnbangxephang
            // 
            this.pnbangxephang.BackColor = System.Drawing.Color.Linen;
            this.pnbangxephang.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnbangxephang.BackgroundImage")));
            this.pnbangxephang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnbangxephang.Controls.Add(this.dgvBXH);
            this.pnbangxephang.Controls.Add(this.label1);
            this.pnbangxephang.Controls.Add(this.txtdiemdanhgia);
            this.pnbangxephang.Controls.Add(this.txtmatruyen);
            this.pnbangxephang.Controls.Add(this.lblmatruyen);
            this.pnbangxephang.Controls.Add(this.btntruycap);
            this.pnbangxephang.Controls.Add(this.btnreset);
            this.pnbangxephang.Controls.Add(this.label9);
            this.pnbangxephang.Controls.Add(this.btnexit);
            this.pnbangxephang.Controls.Add(this.txtthuhang);
            this.pnbangxephang.Controls.Add(this.label5);
            this.pnbangxephang.Controls.Add(this.txttentruyen);
            this.pnbangxephang.Controls.Add(this.label2);
            this.pnbangxephang.Location = new System.Drawing.Point(0, 0);
            this.pnbangxephang.Name = "pnbangxephang";
            this.pnbangxephang.Size = new System.Drawing.Size(1288, 682);
            this.pnbangxephang.TabIndex = 0;
            this.pnbangxephang.Paint += new System.Windows.Forms.PaintEventHandler(this.pnbangxephang_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(715, 537);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 28);
            this.label1.TabIndex = 64;
            this.label1.Text = "Điểm đánh giá";
            // 
            // txtdiemdanhgia
            // 
            this.txtdiemdanhgia.Location = new System.Drawing.Point(659, 582);
            this.txtdiemdanhgia.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtdiemdanhgia.Multiline = true;
            this.txtdiemdanhgia.Name = "txtdiemdanhgia";
            this.txtdiemdanhgia.Size = new System.Drawing.Size(324, 29);
            this.txtdiemdanhgia.TabIndex = 63;
            // 
            // txtmatruyen
            // 
            this.txtmatruyen.Location = new System.Drawing.Point(659, 343);
            this.txtmatruyen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtmatruyen.Multiline = true;
            this.txtmatruyen.Name = "txtmatruyen";
            this.txtmatruyen.Size = new System.Drawing.Size(324, 29);
            this.txtmatruyen.TabIndex = 62;
            // 
            // lblmatruyen
            // 
            this.lblmatruyen.AutoSize = true;
            this.lblmatruyen.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold);
            this.lblmatruyen.Location = new System.Drawing.Point(715, 299);
            this.lblmatruyen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblmatruyen.Name = "lblmatruyen";
            this.lblmatruyen.Size = new System.Drawing.Size(112, 28);
            this.lblmatruyen.TabIndex = 61;
            this.lblmatruyen.Text = "Mã truyện";
            // 
            // dgvBXH
            // 
            this.dgvBXH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBXH.Location = new System.Drawing.Point(35, 123);
            this.dgvBXH.Name = "dgvBXH";
            this.dgvBXH.RowTemplate.Height = 28;
            this.dgvBXH.Size = new System.Drawing.Size(485, 536);
            this.dgvBXH.TabIndex = 65;
            this.dgvBXH.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBXH_CellContentClick);
            // 
            // frmBangXepHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 678);
            this.Controls.Add(this.pnbangxephang);
            this.Name = "frmBangXepHang";
            this.Text = "BangXepHang";
            this.Load += new System.EventHandler(this.frmBangXepHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rankingBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cSDLPhanMemDocTruyenDataSet)).EndInit();
            this.pnbangxephang.ResumeLayout(false);
            this.pnbangxephang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBXH)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private CSDLPhanMemDocTruyenDataSet cSDLPhanMemDocTruyenDataSet;
        private System.Windows.Forms.BindingSource rankingBindingSource;
        private CSDLPhanMemDocTruyenDataSetTableAdapters.RankingTableAdapter rankingTableAdapter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttentruyen;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtthuhang;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnreset;
        private System.Windows.Forms.Button btntruycap;
        private System.Windows.Forms.Panel pnbangxephang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtdiemdanhgia;
        private System.Windows.Forms.TextBox txtmatruyen;
        private System.Windows.Forms.Label lblmatruyen;
        private System.Windows.Forms.DataGridView dgvBXH;
    }
}