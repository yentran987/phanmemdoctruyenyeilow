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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {


                ThietLapCSDL u = new ThietLapCSDL();
                string tk = txtTendangnhap.Text;
                string mk = txtMatkhau.Text;
                string l = "select*from [User] where user_id = N'" + tk + "'and password = N'" + mk + "'";
                object kq = u.executeScalar(l);

                if(kq != null && kq.ToString() != "")
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    frmGiaodienchinh giaodienchinh = new frmGiaodienchinh();
                    giaodienchinh.Show();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTendangnhap.SelectAll();
                    txtMatkhau.Clear();
                    txtTendangnhap.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMatkhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDangkyngay dangky = new frmDangkyngay();
            dangky.TopLevel = false;  //cho phép nó được hiển thị như một form con bình thường.
            dangky.FormBorderStyle = FormBorderStyle.None;
            dangky.Dock = DockStyle.Fill; //để form con chiếm toàn bộ không gian của panel cha 
            pndangnhap.Controls.Add(dangky); //Thêm form con vào panel cha để nó được hiển thị
            pndangnhap.Tag = dangky;  //lưu trữ tham chiếu
            dangky.BringToFront();  //Đảm bảo form con được đưa lên phía trước, để nó hiển thị trước mọi control khác trong panel.
            dangky.Show();
        }
    }
    }
