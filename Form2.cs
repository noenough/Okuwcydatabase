using MySql.Data.MySqlClient;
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
    public partial class UpdateForm : Form
    {
        public UpdateForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mg = comboBox1.SelectedItem.ToString();
            string[] ar = mg.Split(" ");
            textBox1.Text = ar[0];
            textBox2.Text = ar[1];
            numericUpDown1.Text = ar[2];

        }
        DataTable table= new DataTable();  
        private void button1_Click(object sender, EventArgs e)
        {
            string[] s = comboBox1.SelectedItem.ToString().Split(" ");
            if (Class2.Databarmy(textBox1.Text, textBox2.Text, int.Parse(numericUpDown1.Text)))
                MessageBox.Show("Munun yaly maglumat bar.");
            else
            {
                MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=0delixsioxnal8;database=okuwcydatabase;");
                conn.Open();
                string sql = "update okuwcylar set ady=\"" + textBox1.Text + "\",familiya=\"" + textBox2.Text + "\", doglanyyly=" + numericUpDown1.Text + " where ady=\"" + s[0] + "\" && familiya=\"" + s[1] + "\" && doglanyyly=" + s[2] + " ";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    Class2.RenderingTable(table);
                    this.Close();
                }
            }
            }
              

        }
}
