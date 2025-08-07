using MySql.Data.MySqlClient;
using Mysqlx.Prepare;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OkuwcyKontrolApp
{
    public partial class AddForm : Form
    {

        public AddForm()
        {
            InitializeComponent();
        }
        DataTable table = new DataTable();
        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
            conn.Open();
            if (textBox3.Text == "" || textBox2.Text == "")
                MessageBox.Show("Bosluk goyman!");
            else
            {
                if (Class2.Databarmy(textBox3.Text, textBox2.Text, int.Parse(numericUpDown1.Text)))
                    MessageBox.Show("Munun yaly maglumat bar.");
                else
                {

                    string sql = "insert okuwcylar(ady,familiya,doglanyyly) values(\"" + textBox3.Text + "\",\"" + textBox2.Text + "\"," + numericUpDown1.Text + ")";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {

                        Class2.RenderingTable(table);
                        this.Close();
                    }
                    else
                        MessageBox.Show("Okuwcy gosulanda yalnyslyk doredi!");



                    conn.Close();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void AddForm_Load(object sender, EventArgs e)
        {

        }
    }
}
