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
    class ThietLapCSDL
    {
       private static string DuongDan = @"Data Source=DELL;Initial Catalog=CSDLPhanMemDocTruyen;Integrated Security=True";
       private static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(DuongDan);
        }
        
        public static DataTable Laybang(string sql)
        {
            SqlConnection Ketnoi = TaoKetNoi();
            Ketnoi.Open();
            SqlDataAdapter LayDL = new SqlDataAdapter(sql, Ketnoi);
            DataTable kq = new DataTable();
            LayDL.Fill(kq);
            Ketnoi.Close();
            LayDL.Dispose();
            return kq;
        }

        public static void Themxoasua(string sql)
        {
            SqlConnection KetNoi = TaoKetNoi();
            KetNoi.Open();
            SqlCommand Lenh = new SqlCommand(sql, KetNoi);
            Lenh.ExecuteNonQuery();
            KetNoi.Close();
            Lenh.Dispose();
        }

        public object executeScalar(string sql)
        {
            SqlConnection KetNoi = TaoKetNoi();
            KetNoi.Open();
            SqlCommand Lenh = new SqlCommand(sql, KetNoi);
            object kq = Lenh.ExecuteScalar();
            KetNoi.Close();
            if (kq != null)
            {
                return kq.ToString();
            }
            else return "";

        }
    }
}
