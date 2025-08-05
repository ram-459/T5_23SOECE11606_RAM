using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T5_23SOECE11606_RAM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BTN_OK_Click(object sender, EventArgs e)
        {
            lbl_message.Text = "Welcome to First Windows Application";
            lbl_message.Font = new Font("Arial", 40, FontStyle.Bold);
            lbl_message.ForeColor = Color.DarkBlue;
            lbl_message.Visible = true;
        }

        private void BTN_CANCEL_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
