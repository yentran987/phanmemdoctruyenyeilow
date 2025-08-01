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
    public partial class frmGiaodienchinh : Form
    {
        public frmGiaodienchinh()
        {
            InitializeComponent();
        }
        private Form Giaodienchinh;
        private void OpenChildForm(Form giaodiencon) //form cần mở
        {
            if (Giaodienchinh != null)   //khi có 1 giao diện con đang mở thì đóng giao diện chính 
            {
                Giaodienchinh.Close();
            }
            Giaodienchinh = giaodiencon;
            giaodiencon.TopLevel = false;  //cho phép nó được hiển thị như một form con bình thường.
            giaodiencon.FormBorderStyle = FormBorderStyle.None;
            giaodiencon.Dock = DockStyle.Fill; //để form con chiếm toàn bộ không gian của panel cha 
            pnFull.Controls.Add(giaodiencon); //Thêm form con vào panel cha để nó được hiển thị
            pnFull.Tag = giaodiencon;  //lưu trữ tham chiếu
            giaodiencon.BringToFront();  //Đảm bảo form con được đưa lên phía trước, để nó hiển thị trước mọi control khác trong panel.
            giaodiencon.Show();
        }
        private void frmGiaodienchinh_Load(object sender, EventArgs e)
        {

        }

        private void pnFull_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTrangchu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTonghop());
        }


        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTimkiem());
        }

        private void btnLichsu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmlichsudoc());
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thoát!!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.OK)
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBangXepHang());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
