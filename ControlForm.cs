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
    public partial class ControlForm : Form
    {
        public ControlForm()
        {
            InitializeComponent();
        }

        private void BTN_P1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void BTN_P5_Click(object sender, EventArgs e)
        {
            calculator form5 = new calculator();
            form5.Show();

        }

        private void BTN_P4_Click(object sender, EventArgs e)
        {
            ASMDcs form4 = new ASMDcs();
            form4.Show();
        }

        private void BTN_P2_Click(object sender, EventArgs e)
        {
            Message form2 = new Message();
            form2.Show();
        }

        private void BTN_P3_Click(object sender, EventArgs e)
        {
            Back_Fore_Ground form3 = new Back_Fore_Ground();
            form3.Show();
            
        }
    }
}
