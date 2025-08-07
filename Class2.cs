using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkuwcyKontrolApp
{

    internal class Class2
    {
        public static string[] ayrysdyrma(string s,char c)
        {
            string[] j = s.Split(c);
            return j;
        }

        public static void RenderingTable(DataTable table)
        {
            MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
            conn.Open();

            String sql1 = "select * from okuwcydatabase.okuwcylar";
            MySqlCommand cmd1 = new MySqlCommand(sql1, conn);
            MySqlDataReader rdr = cmd1.ExecuteReader();

            table.Columns.Add("No", typeof(int));
            table.Columns.Add("Ady", typeof(string));
            table.Columns.Add("Familiyasy", typeof(string));
            table.Columns.Add("Doglan yyly", typeof(int));

            while (rdr.Read())
            {
                table.Rows.Add(rdr[0], rdr[1], rdr[2], rdr[3]);
            }
            Form1.pg.dtg.DataSource = table;
            conn.Close();
        }

        public static bool Databarmy(string ady, string familiya, int doglanyyly)
        {
            MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
            conn.Open();

            String sql1 = "select * from okuwcydatabase.okuwcylar where ady=\""+ady+ "\" && familiya=\"" +familiya+ "\" && doglanyyly="+doglanyyly.ToString()+"";
            MySqlCommand cmd1 = new MySqlCommand(sql1, conn);
            MySqlDataReader rdr = cmd1.ExecuteReader();
            return rdr.HasRows;
            
        }
    }
}
