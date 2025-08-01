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
    class Story
    {
        ThietLapCSDL s;
        public Story()
        {
            s = new ThietLapCSDL();  
        }

        public void CapNhat(string sql)
        {
            ThietLapCSDL.Themxoasua(sql);
        }

        public DataTable listtruyen()
        {
            DataTable dt;
            string l = "select*from Story";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

        public DataTable danhgia()
        {
            DataTable dt;
            string l = "select*from [Ranking]";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

        public DataTable listtruyendadang(string madsdang)
        {
            DataTable dt;
            string l = string.Format("select* from[Story] where story_id '{0}'", madsdang);
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

    }
}
