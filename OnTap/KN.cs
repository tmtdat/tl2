using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Data.SqlTypes;
using System.Data;

namespace OnTap
{
    class KN
    {

        SqlConnection sqlcon;

        string chuoikn = @"Data Source=.\SQLEXPRESS; Initial Catalog=QLBH; Integrated Security=True; TrustServerCertificate=True;";
        public KN()
        {
            try
            {
                sqlcon = new SqlConnection();
                sqlcon.ConnectionString = chuoikn;
                sqlcon.Open();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public bool dangnhap(string tk, string mk, ref string tb)
        {
            bool kq = false;

            string caulenh = "select * from T_DN where TK='" + tk + "'";
            SqlCommand sqlcom;
            try
            {
                sqlcom = new SqlCommand(caulenh, sqlcon);
                SqlDataReader dr = sqlcom.ExecuteReader();
                if (dr.Read())
                {
                    string m = dr.GetString(1);
                    if (m == mk)
                    {
                        kq = true;
                    }
                    else
                    {
                        tb = "sai mk";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return kq;
        }

        public DataTable laydl(string caulenh)
        {
            DataTable dt = new DataTable();

            //b2
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(caulenh, sqlcon);
                da.Fill(dt);
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString());
            }

            return dt;
        }


        public void close()
        {
            try
            {
                sqlcon.Close();
                sqlcon.Dispose();
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        public bool themlk(string caulenh)
        {
            bool kq = false;
            SqlCommand sqlcom;
            try
            {
                sqlcom = new SqlCommand(caulenh, sqlcon);
                sqlcom.ExecuteNonQuery();
                kq = true;
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString());
            }

            return kq;
        }

    }
}
