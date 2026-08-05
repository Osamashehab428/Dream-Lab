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
    public partial class Test : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-52RJHIT;database =DBO_Dream_Lab;Integrated Security=True;");
        public Test()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                conn.Open();
                SqlCommand cmd = new SqlCommand("insert into Test_Table(Test_Name,Test_Price,Test_Category)\r\nvalues('" + test_txtbox.Text+
                    "','"+price_txtbox.Text+"','"+category_textbox.Text+"');", conn);
                int x =  cmd.ExecuteNonQuery();
                MessageBox.Show(x.ToString());
                conn.Close();

            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.ToString());
            }
            
        }

  

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            string str = "select * from Test_Table;";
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
