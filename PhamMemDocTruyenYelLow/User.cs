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
    class User
    {
        ThietLapCSDL u;
        public User()
        {
            u = new ThietLapCSDL();
        }

        public DataTable listuser()
        {
            DataTable dt;
            string l = "select*from User";
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

        public DataTable listuser(string iduser)
        {
            DataTable dt;
            string l = string.Format("select* from[User] where user_id like '{0}'", iduser);
            dt = ThietLapCSDL.Laybang(l);
            return dt;
        }

    }
}
