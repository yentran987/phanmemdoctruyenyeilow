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
    class Genre
    {
        ThietLapCSDL s;
        public Genre()
        {
            s = new ThietLapCSDL();
        }

        public DataTable listtruyen()
        {
            DataTable dt;
            string l = "select*from Genre";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

    }
}
