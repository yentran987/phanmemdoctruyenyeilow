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
    class ReadingList
    {
        ThietLapCSDL r;
        public ReadingList()
        {
          r = new ThietLapCSDL();
        }
        public void CapNhat(string sql)
        {
            ThietLapCSDL.Themxoasua(sql);
        }

        public DataTable listtruyendadoc()
        {
            DataTable dt;
            string l = "select*from [ReadingList]";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

        public DataTable ThemTruyen(string nguoidung, string tentruyen, string chuong, string madsdoc, string tends, string matruyen, string theloai, string tinhtrang)
        {
            string sql = string.Format("INSERT INTO [ReadingList] VALUES ('{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}')",
                nguoidung, tentruyen, chuong, madsdoc, tends, matruyen, theloai, tinhtrang);

            CapNhat(sql);

            return listtruyendadoc();
        }


        public void XoaTruyenTheoNguoiDung(string idNguoiDung, string chuong, string maTruyen)
        {
            string sql = string.Format("DELETE FROM [ReadingList] WHERE user_id = '{0}' AND chapter_id = '{1}' AND story_id = '{2}'",
                                    idNguoiDung, chuong, maTruyen);
            CapNhat(sql);
        }

        public DataTable listtruyendadoc(string madsdoc)
        {
            DataTable dt;
            string l = string.Format("select* from[ReadingList] where user_id = '{0}'", madsdoc);
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }
    }
}
