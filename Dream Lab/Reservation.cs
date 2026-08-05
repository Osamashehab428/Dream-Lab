using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Dream_Lab
{
    public partial class Reservation : Form
    {
        public Reservation()
        {
            InitializeComponent();
        }

        private void Reservation_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-52RJHIT;Database=DBO_Dream_Lab;Integrated Security=True;");
            conn.Open();

            string str = "select concat(pat_Fname,' ',pat_Mname,' ',pat_Lname) as 'Patient Full Name'\r\nfrom Patient_table;";
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(str,conn);    
        
            DataTable dt = new DataTable();

            sqlDataAdapter.Fill(dt);
            Pat_ComboBox.DataSource = dt;
            Pat_ComboBox.DisplayMember = "Patient Full Name";

            string str2 = "select Test_Name from Test_Table";
            SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter(str2,conn);

            DataTable dTableForTest = new DataTable();
            sqlDataAdapter1.Fill(dTableForTest);

            Test_ComboBox.DataSource = dTableForTest;
            Test_ComboBox.DisplayMember = "Test_Name";
            conn.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
           

            using (var connection = new SqlConnection("Data Source=DESKTOP-52RJHIT;Database=DBO_Dream_Lab;Integrated Security=True;"))
            {
                connection.Open();
                

                int pat_id;
                bool Pat_result = int.TryParse(Pat_ComboBox.SelectedValue.ToString(), out pat_id);

                int test_id;
                bool Test_result = int.TryParse(Test_ComboBox.SelectedValue.ToString(), out test_id);

                var junctionRecord = new { pat_id, test_id };


                string query = "INSERT INTO Reservation_Table (Pat_ID,Test_ID) VALUES (" + pat_id+","+test_id+");";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue(pat_id, pat_id);
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                SqlDataReader reader = cmd.ExecuteReader();
                BindingSource source = new BindingSource();
                source.DataSource = reader;
                DataTable dt = new DataTable();

                dt.Load(reader);

                dataGridView1.DataSource = source;

                connection.Close();

            }

            //string str = " select concat(pat_Fname,' ',pat_Mname,' ',pat_Lname)" +
            //    "\r\n as 'full name',Test_table.Test_Name from Patient_table inner join " +
            //    "\r\n Reservation_Table on Patient_table.pat_id = Reservation_Table.Pat_ID" +
            //    "\r\ninner join Test_Table on Test_Table.Test_ID = Reservation_Table.Test_ID;";


            ////string str_2 = "insert into Reservation_Table \r\n(Pat_ID,Test_ID) values('"+Pat_ComboBox.ValueMember+"','"+Test_ComboBox.ValueMember+"');";
            //SqlCommand cmd = new SqlCommand (str,con);

            //SqlDataReader reader = cmd.ExecuteReader();
            //BindingSource source = new BindingSource();
            //source.DataSource = reader;
            //DataTable dt = new DataTable();

            //dt.Load(reader);

            //dataGridView1.DataSource = source;

            //con.Close();



            //string str = "insert into Reservation_Table(Pat_ID,Test_ID)\r\nselect concat(Patient_table.pat_Fname,Patient_table.pat_Mname,Patient_table.pat_Lname)\r\n" +
            //    "as 'patient full name',Test_Name\r\n" +
            //    "from Patient_table inner join Reservation_Table\r\non Reservation_Table.Pat_ID = Patient_table.pat_id\r\ninner join Test_Table on Reservation_Table.Test_ID \r\n= Test_Table.Test_ID;";






        }
        private void Test_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Pat_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
