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
    class Chapter
    {
        ThietLapCSDL s;

        public Chapter()
        {
            s = new ThietLapCSDL();
        }

        public void CapNhat(string sql)
        {
            ThietLapCSDL.Themxoasua(sql);
        }

        public DataTable listchuongtruyen()
        {
            DataTable dt;
            string l = "select*from Chapter";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

        public DataTable listchuongtruyendadangtheoid(string madsdang)
        {
            DataTable dt;
            string l = string.Format("select* from[Chapter] where story_id = '{0}'", madsdang);
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

    }
}
