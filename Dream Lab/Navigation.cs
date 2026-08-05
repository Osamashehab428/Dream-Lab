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
    public partial class Navigation : Form
    {
        public Navigation()
        {
            InitializeComponent();
        }

        private void patientToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Patient().Show();
            this.Hide();
        }

        private void openToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            new Category().Show();
            this.Hide();
        }

        private void openToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            new Reservation().Show();
            this.Hide();
        }

        private void openToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new Test().Show();
            this.Hide();
        }

        private void openToolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            new Category().Show();
            this.Hide();
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
