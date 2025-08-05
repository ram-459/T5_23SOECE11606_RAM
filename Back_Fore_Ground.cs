using System;
using System.Drawing;
using System.Windows.Forms;

namespace T5_23SOECE11606_RAM
{
    public partial class Back_Fore_Ground : Form
    {
        public Back_Fore_Ground()
        {
            InitializeComponent();
        }

        private void radioBtn_Red_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_Red.Checked)
                this.BackColor = Color.Red;
        }

        private void radioBtn_Green_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_Green.Checked)
                this.BackColor = Color.Green;
        }

        private void radioBtn_Blue_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_Blue.Checked)
                this.BackColor = Color.Blue;
        }

        private void radioBtn_Black_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_Black.Checked)
                SetForeColor(Color.Black);
        }

        private void radioBtn_White_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_White.Checked)
                SetForeColor(Color.White);
        }

        private void radioBtn_redf_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_redf.Checked)
                SetForeColor(Color.Red);
        }

        private void SetForeColor(Color color)
        {
            this.ForeColor = color;

            foreach (Control control in this.Controls)
            {
                control.ForeColor = color;

                if (control is GroupBox)
                {
                    foreach (Control inner in control.Controls)
                        inner.ForeColor = color;
                }
            }
        }
    }
}
