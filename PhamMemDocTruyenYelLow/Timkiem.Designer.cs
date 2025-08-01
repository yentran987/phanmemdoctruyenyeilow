namespace PhamMemDocTruyenYelLow
{
    partial class frmTimkiem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTimkiem));
            this.pntimkiem = new System.Windows.Forms.Panel();
            this.txtmatruyen = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btntruycap = new System.Windows.Forms.Button();
            this.btnreset = new System.Windows.Forms.Button();
            this.cmbtheloai = new System.Windows.Forms.ComboBox();
            this.btnexit = new System.Windows.Forms.Button();
            this.btntimkiem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbtinhtrang = new System.Windows.Forms.ComboBox();
            this.txttentruyen = new System.Windows.Forms.TextBox();
            this.lbltentruyen = new System.Windows.Forms.Label();
            this.lbltinhtrang = new System.Windows.Forms.Label();
            this.lbltheloai = new System.Windows.Forms.Label();
            this.dgvTimkiem = new System.Windows.Forms.DataGridView();
            this.pntimkiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimkiem)).BeginInit();
            this.SuspendLayout();
            // 
            // pntimkiem
            // 
            this.pntimkiem.BackColor = System.Drawing.Color.Linen;
            this.pntimkiem.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pntimkiem.BackgroundImage")));
            this.pntimkiem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pntimkiem.Controls.Add(this.txtmatruyen);
            this.pntimkiem.Controls.Add(this.label1);
            this.pntimkiem.Controls.Add(this.btntruycap);
            this.pntimkiem.Controls.Add(this.btnreset);
            this.pntimkiem.Controls.Add(this.cmbtheloai);
            this.pntimkiem.Controls.Add(this.btnexit);
            this.pntimkiem.Controls.Add(this.btntimkiem);
            this.pntimkiem.Controls.Add(this.label2);
            this.pntimkiem.Controls.Add(this.cmbtinhtrang);
            this.pntimkiem.Controls.Add(this.txttentruyen);
            this.pntimkiem.Controls.Add(this.lbltentruyen);
            this.pntimkiem.Controls.Add(this.lbltinhtrang);
            this.pntimkiem.Controls.Add(this.lbltheloai);
            this.pntimkiem.Controls.Add(this.dgvTimkiem);
            this.pntimkiem.Location = new System.Drawing.Point(-4, 0);
            this.pntimkiem.Name = "pntimkiem";
            this.pntimkiem.Size = new System.Drawing.Size(1287, 682);
            this.pntimkiem.TabIndex = 0;
            this.pntimkiem.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtmatruyen
            // 
            this.txtmatruyen.Location = new System.Drawing.Point(789, 168);
            this.txtmatruyen.Multiline = true;
            this.txtmatruyen.Name = "txtmatruyen";
            this.txtmatruyen.Size = new System.Drawing.Size(403, 26);
            this.txtmatruyen.TabIndex = 25;
            this.txtmatruyen.TextChanged += new System.EventHandler(this.txtmatruyen_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(606, 162);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 28);
            this.label1.TabIndex = 24;
            this.label1.Text = "Mã truyện";
            // 
            // btntruycap
            // 
            this.btntruycap.Location = new System.Drawing.Point(816, 598);
            this.btntruycap.Name = "btntruycap";
            this.btntruycap.Size = new System.Drawing.Size(208, 45);
            this.btntruycap.TabIndex = 23;
            this.btntruycap.Text = "Truy cập truyện";
            this.btntruycap.UseVisualStyleBackColor = true;
            this.btntruycap.Click += new System.EventHandler(this.btntruycap_Click);
            // 
            // btnreset
            // 
            this.btnreset.Location = new System.Drawing.Point(1002, 522);
            this.btnreset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(177, 45);
            this.btnreset.TabIndex = 22;
            this.btnreset.Text = "Reset";
            this.btnreset.UseVisualStyleBackColor = true;
            this.btnreset.Click += new System.EventHandler(this.btnreset_Click);
            // 
            // cmbtheloai
            // 
            this.cmbtheloai.FormattingEnabled = true;
            this.cmbtheloai.Location = new System.Drawing.Point(789, 346);
            this.cmbtheloai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbtheloai.Name = "cmbtheloai";
            this.cmbtheloai.Size = new System.Drawing.Size(403, 28);
            this.cmbtheloai.TabIndex = 21;
            this.cmbtheloai.SelectedIndexChanged += new System.EventHandler(this.cmbtheloai_SelectedIndexChanged_1);
            // 
            // btnexit
            // 
            this.btnexit.Location = new System.Drawing.Point(1197, 617);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(72, 52);
            this.btnexit.TabIndex = 20;
            this.btnexit.Text = "exit";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btntimkiem
            // 
            this.btntimkiem.Location = new System.Drawing.Point(626, 522);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(208, 45);
            this.btntimkiem.TabIndex = 19;
            this.btntimkiem.Text = "Tìm kiếm";
            this.btntimkiem.UseVisualStyleBackColor = true;
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("#9Slide05 Anna Clara", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(794, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(293, 73);
            this.label2.TabIndex = 14;
            this.label2.Text = "Tìm truyện";
            // 
            // cmbtinhtrang
            // 
            this.cmbtinhtrang.FormattingEnabled = true;
            this.cmbtinhtrang.Items.AddRange(new object[] {
            "Đã hoàn",
            "Đang tiến hành",
            "Dừng truyện"});
            this.cmbtinhtrang.Location = new System.Drawing.Point(789, 446);
            this.cmbtinhtrang.Name = "cmbtinhtrang";
            this.cmbtinhtrang.Size = new System.Drawing.Size(403, 28);
            this.cmbtinhtrang.TabIndex = 8;
            // 
            // txttentruyen
            // 
            this.txttentruyen.Location = new System.Drawing.Point(789, 254);
            this.txttentruyen.Multiline = true;
            this.txttentruyen.Name = "txttentruyen";
            this.txttentruyen.Size = new System.Drawing.Size(403, 26);
            this.txttentruyen.TabIndex = 6;
            // 
            // lbltentruyen
            // 
            this.lbltentruyen.AutoSize = true;
            this.lbltentruyen.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltentruyen.Location = new System.Drawing.Point(606, 249);
            this.lbltentruyen.Name = "lbltentruyen";
            this.lbltentruyen.Size = new System.Drawing.Size(118, 28);
            this.lbltentruyen.TabIndex = 3;
            this.lbltentruyen.Text = "Tên truyện";
            // 
            // lbltinhtrang
            // 
            this.lbltinhtrang.AutoSize = true;
            this.lbltinhtrang.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltinhtrang.Location = new System.Drawing.Point(606, 443);
            this.lbltinhtrang.Name = "lbltinhtrang";
            this.lbltinhtrang.Size = new System.Drawing.Size(113, 28);
            this.lbltinhtrang.TabIndex = 2;
            this.lbltinhtrang.Text = "Tình trạng";
            // 
            // lbltheloai
            // 
            this.lbltheloai.AutoSize = true;
            this.lbltheloai.Font = new System.Drawing.Font("#9Slide03 SFU Salzburg", 9.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltheloai.Location = new System.Drawing.Point(606, 349);
            this.lbltheloai.Name = "lbltheloai";
            this.lbltheloai.Size = new System.Drawing.Size(92, 28);
            this.lbltheloai.TabIndex = 1;
            this.lbltheloai.Text = "Thể loại";
            // 
            // dgvTimkiem
            // 
            this.dgvTimkiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimkiem.Location = new System.Drawing.Point(27, 22);
            this.dgvTimkiem.Name = "dgvTimkiem";
            this.dgvTimkiem.RowTemplate.Height = 28;
            this.dgvTimkiem.Size = new System.Drawing.Size(526, 632);
            this.dgvTimkiem.TabIndex = 0;
            this.dgvTimkiem.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTimkiem_CellContentClick);
            // 
            // frmTimkiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 678);
            this.Controls.Add(this.pntimkiem);
            this.Name = "frmTimkiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Timkiem";
            this.Load += new System.EventHandler(this.frmTimkiem_Load_1);
            this.pntimkiem.ResumeLayout(false);
            this.pntimkiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimkiem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pntimkiem;
        private System.Windows.Forms.Label lbltheloai;
        private System.Windows.Forms.DataGridView dgvTimkiem;
        private System.Windows.Forms.Label lbltinhtrang;
        private System.Windows.Forms.ComboBox cmbtinhtrang;
        private System.Windows.Forms.TextBox txttentruyen;
        private System.Windows.Forms.Label lbltentruyen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btntimkiem;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.ComboBox cmbtheloai;
        private System.Windows.Forms.Button btnreset;
        private System.Windows.Forms.Button btntruycap;
        private System.Windows.Forms.TextBox txtmatruyen;
        private System.Windows.Forms.Label label1;
    }
}