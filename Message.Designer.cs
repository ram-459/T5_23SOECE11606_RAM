namespace T5_23SOECE11606_RAM
{
    partial class Message
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonSend = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.labelOrganisation = new System.Windows.Forms.Label();
            this.labelComment = new System.Windows.Forms.Label();
            this.textName = new System.Windows.Forms.TextBox();
            this.textOrganisation = new System.Windows.Forms.TextBox();
            this.textComment = new System.Windows.Forms.TextBox();
            this.labelMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonSend
            // 
            this.buttonSend.Location = new System.Drawing.Point(154, 136);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(113, 23);
            this.buttonSend.TabIndex = 0;
            this.buttonSend.Text = "Send Message";
            this.buttonSend.UseVisualStyleBackColor = true;
            this.buttonSend.Click += new System.EventHandler(this.buttonSend_Click);
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(57, 39);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(38, 13);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "Name:";
            // 
            // labelOrganisation
            // 
            this.labelOrganisation.AutoSize = true;
            this.labelOrganisation.Location = new System.Drawing.Point(57, 73);
            this.labelOrganisation.Name = "labelOrganisation";
            this.labelOrganisation.Size = new System.Drawing.Size(69, 13);
            this.labelOrganisation.TabIndex = 2;
            this.labelOrganisation.Text = "Organisation:";
            // 
            // labelComment
            // 
            this.labelComment.AutoSize = true;
            this.labelComment.Location = new System.Drawing.Point(57, 102);
            this.labelComment.Name = "labelComment";
            this.labelComment.Size = new System.Drawing.Size(54, 13);
            this.labelComment.TabIndex = 3;
            this.labelComment.Text = "Comment:";
            // 
            // textName
            // 
            this.textName.Location = new System.Drawing.Point(154, 31);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(230, 20);
            this.textName.TabIndex = 4;
            // 
            // textOrganisation
            // 
            this.textOrganisation.Location = new System.Drawing.Point(154, 66);
            this.textOrganisation.Name = "textOrganisation";
            this.textOrganisation.Size = new System.Drawing.Size(230, 20);
            this.textOrganisation.TabIndex = 5;
            // 
            // textComment
            // 
            this.textComment.Location = new System.Drawing.Point(154, 95);
            this.textComment.Name = "textComment";
            this.textComment.Size = new System.Drawing.Size(230, 20);
            this.textComment.TabIndex = 6;
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Location = new System.Drawing.Point(60, 200);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(0, 13);
            this.labelMessage.TabIndex = 7;
            this.labelMessage.Visible = false;
            // 
            // Message
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.textComment);
            this.Controls.Add(this.textOrganisation);
            this.Controls.Add(this.textName);
            this.Controls.Add(this.labelComment);
            this.Controls.Add(this.labelOrganisation);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.buttonSend);
            this.Name = "Message";
            this.Text = "Message";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelOrganisation;
        private System.Windows.Forms.Label labelComment;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.TextBox textOrganisation;
        private System.Windows.Forms.TextBox textComment;
        private System.Windows.Forms.Label labelMessage;
    }
}