using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Windows.Forms;
using System.Data.SqlTypes;

namespace PhamMemDocTruyenYelLow
{
    public partial class frmlichsudoc : Form
    {
        Story story;
        ReadingList l;
        Genre g;

        public string tentruyendachon;
        public string matruyendachon;

        public frmlichsudoc()
        {
            InitializeComponent();
            story = new Story();
            l = new ReadingList();
            g = new Genre();
            dgvlichsudoc.DataSource = l.listtruyendadoc();
            dgvStory.DataSource = story.listtruyen();

            DataTable genreTable = g.listtruyen();
            foreach (DataRow row in genreTable.Rows)
            {
                cmbtheloai.Items.Add(row[0].ToString());
            }
        }
        DataTable tblH;
        private void ResetValues()
        {
            txtchuong.Text = "";
            txtcmt.Text = "";
            txtmatruyen.Text = "";
            txtmota.Text = "";
            txtnguoidung.Text = "";
            txttentruyen.Text = "";
            cmbtheloai.Text = "";
            cmbtinhtrang.Text = "";
        }

        private void bindingNavigatorMoveNextItem_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bNlichsudoc_RefreshItems(object sender, EventArgs e)
        {

        }

        private void dgvlichsudoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvlichsudoc.CurrentRow.Index;
            txtchuong.Text = dgvlichsudoc.Rows[i].Cells[2].Value.ToString();
            txtcmt.Text = dgvlichsudoc.Rows[i].Cells[6].Value.ToString();
            txtmatruyen.Text = dgvlichsudoc.Rows[i].Cells[3].Value.ToString();
            txtmota.Text = dgvlichsudoc.Rows[i].Cells[7].Value.ToString();
            txtnguoidung.Text = dgvlichsudoc.Rows[i].Cells[0].Value.ToString();
            txttentruyen.Text = dgvlichsudoc.Rows[i].Cells[1].Value.ToString();
            cmbtheloai.Text = dgvlichsudoc.Rows[i].Cells[4].Value.ToString();
            cmbtinhtrang.Text = dgvlichsudoc.Rows[i].Cells[5].Value.ToString();
        }



        private void btnThem_Click(object sender, EventArgs e)
        {

            try
            {

                string nguoidung = txtnguoidung.Text;
                string tentruyen = txttentruyen.Text;
                string chuong = txtchuong.Text;
                string mota = txtmota.Text;
                string matruyen = txtmatruyen.Text;
                string cmt = txtcmt.Text;
                string theloai = cmbtheloai.Text;
                string tinhtrang = cmbtinhtrang.Text;
                
                DataTable updatedData = l.ThemTruyen(nguoidung, tentruyen, chuong, matruyen, theloai, tinhtrang, cmt, mota);

                dgvlichsudoc.DataSource = updatedData;
               

                MessageBox.Show("Đã thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Thêm Thất bại. Kiểm tra id người dùng đã đúng chưa?!", "Thông báo",
                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }   

        private void btnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                string xemxet = txtidxoa.Text;
                string idnguoidung = txtnguoidung.Text;
                string chuong = txtchuong.Text;
                string matruyen = txtmatruyen.Text;


                if (xemxet == idnguoidung)
                {
               
                    l.XoaTruyenTheoNguoiDung(idnguoidung, chuong, matruyen);

                 dgvlichsudoc.DataSource = l.listtruyendadoc();

                    MessageBox.Show("Đã xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không phải người dùng đã đăng tải! Xóa thất bại!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Xóa Thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM [ReadingList] WHERE 1=1";


            if (!string.IsNullOrWhiteSpace(cmbtheloai.Text))
                sql += " AND genre_name LIKE N'%" + cmbtheloai.Text + "%'";

            if (!string.IsNullOrWhiteSpace(txtmatruyen.Text))
                sql += " AND story_id LIKE N'%" + txtmatruyen.Text + "%'";

            if (!string.IsNullOrWhiteSpace(txttentruyen.Text))
                sql += " AND story_name LIKE N'%" + txttentruyen.Text + "%'";
            
            tblH = ThietLapCSDL.Laybang(sql);

            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Truyện này hiện không có bình luận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvlichsudoc.DataSource = l.listtruyendadoc();
            }
            else
            {
                MessageBox.Show("Có " + tblH.Rows.Count + " bình luận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvlichsudoc.DataSource = tblH;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvStory.CurrentRow.Index;
            txtmatruyen.Text = dgvStory.Rows[i].Cells[0].Value.ToString();
            cmbtheloai.Text = dgvStory.Rows[i].Cells[4].Value.ToString();
            cmbtinhtrang.Text = dgvStory.Rows[i].Cells[3].Value.ToString();
            txttentruyen.Text = dgvStory.Rows[i].Cells[1].Value.ToString();
            txtmota.Text = dgvStory.Rows[i].Cells[2].Value.ToString();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txttinhtrang_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmLichsudoc_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            dgvlichsudoc.DataSource = l.listtruyendadoc();
            ResetValues();
        }

        private void btntruycap_Click(object sender, EventArgs e)
        {
            tentruyendachon = txttentruyen.Text;
            matruyendachon = txtmatruyen.Text;

            frmChuongtruyen chuong = new frmChuongtruyen(tentruyendachon, matruyendachon);
            chuong.TopLevel = false;
            chuong.FormBorderStyle = FormBorderStyle.None;
            chuong.Dock = DockStyle.Fill;
            pnLichsudoc.Controls.Add(chuong);
            pnLichsudoc.Tag = chuong;
            chuong.BringToFront();
            chuong.Show();
        }
    }
}
