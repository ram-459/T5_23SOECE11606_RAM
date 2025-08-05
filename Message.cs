using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace T5_23SOECE11606_RAM
{
    public partial class Message : Form
    {
        public Message()
        {
            InitializeComponent();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string Name = textName.Text;
            string Organisation = textOrganisation.Text;
            string Comment = textComment.Text;

            labelMessage.Text= $"Message of {Name} from {Organisation} with {Comment}..!";
            labelMessage.Font = new Font("Arial", 20, FontStyle.Bold);
            labelMessage.ForeColor = Color.DarkBlue;
            labelMessage.Visible = true;
        }
    }
}
