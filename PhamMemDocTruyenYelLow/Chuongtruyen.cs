using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhamMemDocTruyenYelLow
{
    public partial class frmChuongtruyen : Form
    {
        Story s;
        Chapter c;

        DataTable tblH;

        public frmChuongtruyen()
        {
            InitializeComponent();
            s = new Story();
            c = new Chapter();
            DataTable chapterTable = c.listchuongtruyen();
            foreach (DataRow row in chapterTable.Rows)
            {
                cmbchuong.Items.Add(row[0].ToString());
            }

        }

        public frmChuongtruyen(string tentruyen, string matruyen)
        {
            InitializeComponent();
            s = new Story();
            c = new Chapter();
            txttentruyen.Text = tentruyen;
            txtmatruyen.Text = matruyen;

            DataTable chapterTable = c.listchuongtruyendadangtheoid(matruyen);
            foreach (DataRow row in chapterTable.Rows)
            {
                cmbchuong.Items.Add(row[0].ToString());
            }

        }
      


        private void btnDoc_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM [Chapter] WHERE 1=1";

           
            if (!string.IsNullOrWhiteSpace(txttentruyen.Text))
                sql += " AND tilter LIKE N'%" + txttentruyen.Text + "%'";


            if (cmbchuong.SelectedItem != null && !string.IsNullOrWhiteSpace(cmbchuong.SelectedItem.ToString()))
                sql += " AND chapter_id LIKE N'%" + cmbchuong.SelectedItem.ToString() + "%'";

            if (!string.IsNullOrWhiteSpace(txtmatruyen.Text))
                sql += " AND story_id LIKE N'%" + txtmatruyen.Text + "%'";
            
            tblH = ThietLapCSDL.Laybang(sql);

            if (tblH.Rows.Count == 0)
                MessageBox.Show("Không có bản ghi thoả mãn điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                
                string s = tblH.Rows[0]["content"].ToString();
                txtnoidung.Text = s;
            }


        }

      
        private void txttentruyen_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtmatruyen_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbchuong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtnoidung_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnchuong_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmChuongtruyen_Load(object sender, EventArgs e)
        {

        }
    }
}


