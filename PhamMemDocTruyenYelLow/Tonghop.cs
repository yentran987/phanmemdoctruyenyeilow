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
    public partial class frmTonghop : Form
    {
        Story truyen;
        public string tentruyendachon;
        public string matruyendachon;

        public frmTonghop()
        {
            InitializeComponent();
            truyen = new Story();
            dgvtonghop.DataSource = truyen.listtruyen();
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvtonghop.CurrentRow.Index;
            txtmatruyen.Text = dgvtonghop.Rows[i].Cells[0].Value.ToString();
            txttentruyen.Text = dgvtonghop.Rows[i].Cells[1].Value.ToString();
            txtmota.Text = dgvtonghop.Rows[i].Cells[2].Value.ToString();
            cmbtinhtrang.Text = dgvtonghop.Rows[i].Cells[3].Value.ToString();
            txttheloai.Text = dgvtonghop.Rows[i].Cells[4].Value.ToString();


        }


        private void frmTonghop_Load(object sender, EventArgs e)
        {


        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtmatruyen.Text = "";
            txttentruyen.Text = "";
            txtmota.Text = "";
            cmbtinhtrang.Text = "";
            txttheloai.Text = "";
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
            pntonghop.Controls.Add(chuong);
            pntonghop.Tag = chuong;
            chuong.BringToFront(); 
            chuong.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
    }

