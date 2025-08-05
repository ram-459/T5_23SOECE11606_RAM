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
    public partial class calculator : Form
    {
        double firstno, secondno, ans;
        string op = " ";

        public calculator()
        {
            InitializeComponent();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            secondno = Convert.ToDouble(richTextBox1.Text);
            if (op == "+")
            {
                ans = firstno + secondno;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "-")
            {
                ans = firstno - secondno;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "x")
            {
                ans = firstno * secondno;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "/")
            {
                if (secondno != 0)
                {
                    ans = firstno / secondno;
                    richTextBox1.Text = ans.ToString();
                }
                else
                {
                    MessageBox.Show("Cannot divide by zero");
                    richTextBox1.Text = "0";
                }
            }
            else if (op == "%")
            {
                ans = (firstno * secondno) / 100;
                richTextBox1.Text = ans.ToString();
            }

        }

        private void BTN_15_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "0";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "0";
            }

        }

        private void BTN_13_Click(object sender, EventArgs e)
        {
            firstno = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = "0";
            op = "/";

        }

        private void BTN_3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "9";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "9";
            }

        }

        private void BTN_2_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "8";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "8";
            }

        }

        private void BTN_1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "7";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "7";
            }

        }

        private void BTN_6_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "6";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "6";
            }

        }

        private void BTN_7_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "5";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "5";
            }

        }

        private void BTN_8_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "4";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "4";
            }

        }

        private void BTN_10_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "3";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "3";
            }

        }

        private void BTN_11_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "2";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "2";
            }

        }

        private void BTN_5_Click(object sender, EventArgs e)
        {
            firstno = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = "0";
            op = "-";

        }

        private void BTN_9_Click(object sender, EventArgs e)
        {
            firstno = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = "0";
            op = "x";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = ".";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + ".";
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            firstno = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = "0";
            op = "%";


        }

        private void BTN_16_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = " ";
        }

        private void BTN_12_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "1";
            }
            else
            {
                richTextBox1.Text = richTextBox1.Text + "1";
            }

        }

        private void BTN_4_Click(object sender, EventArgs e)
        {
            firstno = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = "0";
            op = "+";

        }
    }
}
