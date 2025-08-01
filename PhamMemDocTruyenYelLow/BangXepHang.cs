using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Collections;
using System.Windows.Forms;
using System.Data.SqlTypes;

namespace PhamMemDocTruyenYelLow
{
    public partial class frmBangXepHang : Form
    {
        Story s;
        Genre g;



        public string tentruyendachon;
        public string matruyendachon;
        public int diemtrungbinh;


        public frmBangXepHang()
        {
            InitializeComponent();
            s = new Story();
            g = new Genre();

            dgvBXH.DataSource = s.danhgia();

  
        }

   

        private void frmBangXepHang_Load(object sender, EventArgs e)
        {
            DataGridViewColumn column = dgvBXH.Columns["diemtrungbinh"];

            if (column != null)
            {
                dgvBXH.Sort(column, ListSortDirection.Descending);
            }
        }


        private void btnexit_Click(object sender, EventArgs e)
        {
            
                this.Close();
            
        }

        private void ResetValues()
        {
            txtdiemdanhgia.Text = "";
            txtmatruyen.Text = "";
            txttentruyen.Text = "";
            txtthuhang.Text = "";
        }

        private void btntruycap_Click(object sender, EventArgs e)
        {
            tentruyendachon = txttentruyen.Text;
            matruyendachon = txtmatruyen.Text;

            frmChuongtruyen chuong = new frmChuongtruyen(tentruyendachon, matruyendachon);
            chuong.TopLevel = false;
            chuong.FormBorderStyle = FormBorderStyle.None;
            chuong.Dock = DockStyle.Fill;
            pnbangxephang.Controls.Add(chuong);
            pnbangxephang.Tag = chuong;
            chuong.BringToFront();
            chuong.Show();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

        private void dgvBXH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = dgvBXH.CurrentRow.Index;

            // Tính thứ hạng
            int ranking = rowIndex + 1;

            // Hiển thị thứ hạng trong TextBox txtthuhang
            txtthuhang.Text = ranking.ToString();

            int i;
            i = dgvBXH.CurrentRow.Index;
            txtmatruyen.Text = dgvBXH.Rows[i].Cells["story_id"].Value.ToString();
            txttentruyen.Text = dgvBXH.Rows[i].Cells["title"].Value.ToString();
            txtdiemdanhgia.Text = dgvBXH.Rows[i].Cells["diemtrungbinh"].Value.ToString();
        }

        private void pnbangxephang_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    
}
