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

    public partial class Patient : Form
    {
        
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-52RJHIT; Database=DBO_Dream_Lab;Integrated Security=True;"  
           );
        

        public Patient()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-52RJHIT; Database=DBO_Dream_Lab;Integrated Security=True;");
                conn.Open();
                string str = "insert into Patient_table(pat_Fname,pat_Mname,pat_Lname,pat_Mob1,pat_Mob2,pat_Telephone,pat_Gender,pat_Nat_ID)" +
                    "\r\nvalues('"+pat_FNametxtbox.Text+"','"+pat_MName_txtbox.Text+"','"+Pat_LNametxtbox.Text+"','"+Pat_telephonetxtbox.Text+
                    "','" + pat_Mobile1txtbox.Text +"','"+mobile2_txtbox.Text+"','"+(Male.Checked?1:0)+"','"+national_IDtxtbox.Text+"')";


                SqlCommand cmd = new SqlCommand(str,conn);
                int response = cmd.ExecuteNonQuery();

                MessageBox.Show(response.ToString());

                conn.Close();
            }
            catch(Exception ex)  
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void select_btn_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string str = "select * from Patient_table;";    

                SqlCommand cmd = new SqlCommand(str,conn);
                SqlDataReader reader = cmd.ExecuteReader();
                BindingSource source = new BindingSource();
                source.DataSource = reader;
                DataTable dt = new DataTable();

                dt.Load(reader);
                
                dataGridView1.DataSource = source;

                conn.Close();
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message.ToString());
            }
            


        }


    }
}
