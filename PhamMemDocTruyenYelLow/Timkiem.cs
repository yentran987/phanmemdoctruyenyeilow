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
    public partial class frmTimkiem : Form
    {

        Story s;
        Genre g;

        public DataTable tblH;
        public string tentruyendachon;
        public string matruyendachon;

        public frmTimkiem()
        {
            InitializeComponent();
            s = new Story();
            g = new Genre();
            dgvTimkiem.DataSource = s.listtruyen();


            DataTable genreTable = g.listtruyen();
            foreach (DataRow row in genreTable.Rows)
            {
                cmbtheloai.Items.Add(row[0].ToString());
            }
        }
        private void ResetValues()
        {
            txttentruyen.Text = "";
            cmbtheloai.Text = "";
            cmbtinhtrang.Text = "";
            txtmatruyen.Text = " ";
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbtheloai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtnhieutheloai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttentruyen_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbtinhtrang_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void frmTimkiem_Load(object sender, EventArgs e)
        {

        }




        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM [Story] WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtmatruyen.Text))
                sql += " AND stiry_id LIKE N'%" + txtmatruyen.Text + "%'";

            if (!string.IsNullOrWhiteSpace(txttentruyen.Text))
                sql += " AND title LIKE N'%" + txttentruyen.Text + "%'";
       
            if (!string.IsNullOrWhiteSpace(cmbtinhtrang.Text))
                  sql += " AND status LIKE N'%" + cmbtinhtrang.Text + "%'";

            if (!string.IsNullOrWhiteSpace(cmbtheloai.Text))
               sql += " AND genre_name LIKE N'%" + cmbtheloai.Text + "%'";

            tblH = ThietLapCSDL.Laybang(sql);

            if (tblH.Rows.Count == 0)
                MessageBox.Show("Rất tiếc. Không tìm thấy truyện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Có " + tblH.Rows.Count + " truyện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dgvTimkiem.DataSource = tblH;
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnreset_Click(object sender, EventArgs e)
        {
            dgvTimkiem.DataSource = s.listtruyen();
            ResetValues();
        }

        private void btntruycap_Click(object sender, EventArgs e)
        {
            tentruyendachon = txttentruyen.Text;
            matruyendachon = txtmatruyen.Text;

            frmChuongtruyen chuong = new frmChuongtruyen(tentruyendachon, matruyendachon);
            // frmChuongtruyen chuong = new frmChuongtruyen();
            chuong.TopLevel = false;
            chuong.FormBorderStyle = FormBorderStyle.None;
            chuong.Dock = DockStyle.Fill;
            pntimkiem.Controls.Add(chuong);
            pntimkiem.Tag = chuong;
            chuong.BringToFront();
            chuong.Show();
        }

        private void cmbtheloai_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dgvTimkiem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvTimkiem.CurrentRow.Index;
            txtmatruyen.Text = dgvTimkiem.Rows[i].Cells[0].Value.ToString();
            txttentruyen.Text = dgvTimkiem.Rows[i].Cells[1].Value.ToString();
            cmbtinhtrang.Text = dgvTimkiem.Rows[i].Cells[3].Value.ToString();
            cmbtheloai.Text = dgvTimkiem.Rows[i].Cells[4].Value.ToString();
         
        }

        private void frmTimkiem_Load_1(object sender, EventArgs e)
        {

        }

        private void txtmatruyen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


