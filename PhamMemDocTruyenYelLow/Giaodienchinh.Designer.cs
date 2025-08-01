namespace PhamMemDocTruyenYelLow
{
    partial class frmGiaodienchinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiaodienchinh));
            this.pnFull = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnbxh = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.btnLichsu = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.btnTrangchu = new System.Windows.Forms.Button();
            this.pnFull.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnFull
            // 
            this.pnFull.BackColor = System.Drawing.Color.Linen;
            this.pnFull.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnFull.BackgroundImage")));
            this.pnFull.Controls.Add(this.pictureBox1);
            this.pnFull.Controls.Add(this.btnbxh);
            this.pnFull.Controls.Add(this.btnexit);
            this.pnFull.Controls.Add(this.btnLichsu);
            this.pnFull.Controls.Add(this.btnTimkiem);
            this.pnFull.Controls.Add(this.btnTrangchu);
            this.pnFull.Location = new System.Drawing.Point(-1, 0);
            this.pnFull.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnFull.Name = "pnFull";
            this.pnFull.Size = new System.Drawing.Size(858, 443);
            this.pnFull.TabIndex = 0;
            this.pnFull.Paint += new System.Windows.Forms.PaintEventHandler(this.pnFull_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, -1);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(857, 38);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // btnbxh
            // 
            this.btnbxh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnbxh.BackgroundImage")));
            this.btnbxh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnbxh.Font = new System.Drawing.Font("#9Slide05 Braxton Regular", 30F);
            this.btnbxh.ForeColor = System.Drawing.Color.Maroon;
            this.btnbxh.Location = new System.Drawing.Point(537, 33);
            this.btnbxh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnbxh.Name = "btnbxh";
            this.btnbxh.Size = new System.Drawing.Size(233, 419);
            this.btnbxh.TabIndex = 7;
            this.btnbxh.Text = "Bảng xếp hạng";
            this.btnbxh.UseVisualStyleBackColor = true;
            this.btnbxh.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnexit
            // 
            this.btnexit.BackColor = System.Drawing.Color.Tomato;
            this.btnexit.Location = new System.Drawing.Point(797, 58);
            this.btnexit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(49, 41);
            this.btnexit.TabIndex = 6;
            this.btnexit.Text = "Exit";
            this.btnexit.UseVisualStyleBackColor = false;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btnLichsu
            // 
            this.btnLichsu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLichsu.BackgroundImage")));
            this.btnLichsu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLichsu.Font = new System.Drawing.Font("#9Slide05 Braxton Regular", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLichsu.ForeColor = System.Drawing.Color.Maroon;
            this.btnLichsu.Location = new System.Drawing.Point(357, 34);
            this.btnLichsu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLichsu.Name = "btnLichsu";
            this.btnLichsu.Size = new System.Drawing.Size(177, 409);
            this.btnLichsu.TabIndex = 4;
            this.btnLichsu.Text = "Cộng đồng";
            this.btnLichsu.UseVisualStyleBackColor = true;
            this.btnLichsu.Click += new System.EventHandler(this.btnLichsu_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTimkiem.BackgroundImage")));
            this.btnTimkiem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTimkiem.Font = new System.Drawing.Font("#9Slide05 Braxton Regular", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiem.ForeColor = System.Drawing.Color.Maroon;
            this.btnTimkiem.Location = new System.Drawing.Point(178, 34);
            this.btnTimkiem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(177, 409);
            this.btnTimkiem.TabIndex = 3;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // btnTrangchu
            // 
            this.btnTrangchu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTrangchu.BackgroundImage")));
            this.btnTrangchu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTrangchu.Font = new System.Drawing.Font("#9Slide05 Braxton Regular", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrangchu.ForeColor = System.Drawing.Color.Maroon;
            this.btnTrangchu.Location = new System.Drawing.Point(-1, 36);
            this.btnTrangchu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTrangchu.Name = "btnTrangchu";
            this.btnTrangchu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnTrangchu.Size = new System.Drawing.Size(177, 407);
            this.btnTrangchu.TabIndex = 1;
            this.btnTrangchu.Text = "Trang chủ";
            this.btnTrangchu.UseVisualStyleBackColor = true;
            this.btnTrangchu.Click += new System.EventHandler(this.btnTrangchu_Click);
            // 
            // frmGiaodienchinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 441);
            this.Controls.Add(this.pnFull);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmGiaodienchinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giaodienchinh";
            this.Load += new System.EventHandler(this.frmGiaodienchinh_Load);
            this.pnFull.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnFull;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.Button btnTrangchu;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnLichsu;
        private System.Windows.Forms.Button btnbxh;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}