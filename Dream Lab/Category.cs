using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Dream_Lab
{
    public partial class Category : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-52RJHIT; Database=DBO_Dream_Lab;Integrated Security=True;");
        public Category()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            
            
            conn.Open();
            string str = "insert into Category_table(Category_Name)\r\nvalues('"+cat_name.Text+"');\r\n";
            SqlCommand cmd = new SqlCommand(str,conn);
            int x = cmd.ExecuteNonQuery();

            MessageBox.Show(x.ToString());
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            string str = "select * from Category_table;";
            SqlCommand cmd = new SqlCommand(str, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            BindingSource source = new BindingSource();
            source.DataSource = reader;
            DataTable dt = new DataTable();

            dt.Load(reader);

            dataGridView1.DataSource = source;

            conn.Close();
        }
    }
}
