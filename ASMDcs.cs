using System;
using System.Windows.Forms;

namespace T5_23SOECE11606_RAM
{
    public partial class ASMDcs : Form
    {
        public ASMDcs()
        {
            InitializeComponent();
        }

        private void radioBTN_ADDITION_CheckedChanged(object sender, EventArgs e)
        {
            // Do nothing
        }

        private void radioBTN_SUBTRACTION_CheckedChanged(object sender, EventArgs e)
        {
            // Do nothing
        }

        private void radioBTN_MULTIPLICATION_CheckedChanged(object sender, EventArgs e)
        {
            // Do nothing
        }

        private void radioBTN_DIVISION_CheckedChanged(object sender, EventArgs e)
        {
            // Do nothing
        }

        private void buttonANSWER_Click(object sender, EventArgs e)
        {
            if (radioBTN_ADDITION.Checked)
                CalculateResult("+");
            else if (radioBTN_SUBTRACTION.Checked)
                CalculateResult("-");
            else if (radioBTN_MULTIPLICATION.Checked)
                CalculateResult("*");
            else if (radioBTN_DIVISION.Checked)
                CalculateResult("/");
            else
            {
                labelANSWER.Text = "Please select an operation.";
                labelANSWER.Visible = true;
            }
        }

        private void CalculateResult(string operation)
        {
            try
            {
                double num1 = double.Parse(textBox1.Text);
                double num2 = double.Parse(textBox2.Text);
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            labelANSWER.Text = "Cannot divide by zero.";
                            labelANSWER.Visible = true;
                            return;
                        }
                        break;
                }

                labelANSWER.Text = "Result: " + result.ToString();
                labelANSWER.Visible = true;
            }
            catch (FormatException)
            {
                labelANSWER.Text = "Please enter valid numbers.";
                labelANSWER.Visible = true;
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // Optional: Remove if unused
        }

        private void ASMDcs_Load(object sender, EventArgs e)
        {
            // Optional: Set label hidden initially
            labelANSWER.Visible = false;
        }
    }
}
