using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using OkuwcyKontrolApp;
using System.Data;



namespace OkuwcyKontrolApp
{

    public partial class Form1 : Form
    {
        public static Form1 pg;
        public DataGridView dtg;

        public Form1()
        {
            InitializeComponent();
            pg = this;
            dtg = schtable;

        }
        DataTable table = new DataTable();
        private void Form1_Load(object sender, EventArgs e)
        {
            label2.Text = DateAndTime.Now.ToString();

            Class2.RenderingTable(table);
            schtable.DataSource = table;
        }


        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            AddForm GosFrom = new AddForm();

            GosFrom.Show();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateForm updateForm = new UpdateForm();
            updateForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            deleteForm dltForm = new deleteForm();
            dltForm.Show();
        }
    }
}
  
 