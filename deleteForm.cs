using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OkuwcyKontrolApp
{
    public partial class deleteForm : Form
    {
        public deleteForm()
        {
            InitializeComponent();
        }

        private void deleteForm_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
            conn.Open();

            String sql1 = "select * from okuwcydatabase.okuwcylar";
            MySqlCommand cmd1 = new MySqlCommand(sql1, conn);
            MySqlDataReader rdr = cmd1.ExecuteReader();
            while (rdr.Read())
            {
                comboBox1.Items.Add(rdr[1] + " " + rdr[2] + " " + rdr[3]);
            }
            comboBox1.SelectedIndex = 0;

        }
        DataTable table = new DataTable();
        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click_1(object sender, EventArgs e)
        {

            string[] s = comboBox1.SelectedItem.ToString().Split(" ");
            MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
            conn.Open();
            string sql = "delete from okuwcydatabase.okuwcylar where ady=\"" + s[0] + "\" && familiya=\"" + s[1] + "\" && doglanyyly=" + s[2] + " ";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Class2.RenderingTable(table);
                this.Close();
            }
            else
                MessageBox.Show("Yalnyslyk doredi");
        }
    }
}
