using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dream_Lab
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0) 
                {
                    MessageBox.Show("Please enter a value.");
                }
                if(textBox1.Text != "Admin" ||  textBox2.Text != "Password")
                {
                    MessageBox.Show("Please enter the right username and password");
                }
                if(textBox1.Text == "Admin" && textBox2.Text == "Password")
                {
                    new Navigation().Show();
                    this.Close();
                }
            
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
            }
        }
    }
}
