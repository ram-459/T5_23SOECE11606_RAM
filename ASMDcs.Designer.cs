namespace T5_23SOECE11606_RAM
{
    partial class ASMDcs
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioBTN_DIVISION = new System.Windows.Forms.RadioButton();
            this.radioBTN_MULTIPLICATION = new System.Windows.Forms.RadioButton();
            this.radioBTN_SUBTRACTION = new System.Windows.Forms.RadioButton();
            this.radioBTN_ADDITION = new System.Windows.Forms.RadioButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.buttonANSWER = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.labelANSWER = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(62, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Number1:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(62, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Number2:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.radioBTN_DIVISION);
            this.groupBox1.Controls.Add(this.radioBTN_MULTIPLICATION);
            this.groupBox1.Controls.Add(this.radioBTN_SUBTRACTION);
            this.groupBox1.Controls.Add(this.radioBTN_ADDITION);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(55, 117);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(273, 115);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "OPERATIONS:";
            // 
            // radioBTN_DIVISION
            // 
            this.radioBTN_DIVISION.AutoSize = true;
            this.radioBTN_DIVISION.Location = new System.Drawing.Point(144, 82);
            this.radioBTN_DIVISION.Name = "radioBTN_DIVISION";
            this.radioBTN_DIVISION.Size = new System.Drawing.Size(80, 17);
            this.radioBTN_DIVISION.TabIndex = 3;
            this.radioBTN_DIVISION.TabStop = true;
            this.radioBTN_DIVISION.Text = "DIVISION";
            this.radioBTN_DIVISION.UseVisualStyleBackColor = true;
            this.radioBTN_DIVISION.CheckedChanged += new System.EventHandler(this.radioBTN_DIVISION_CheckedChanged);
            // 
            // radioBTN_MULTIPLICATION
            // 
            this.radioBTN_MULTIPLICATION.AutoSize = true;
            this.radioBTN_MULTIPLICATION.Location = new System.Drawing.Point(10, 82);
            this.radioBTN_MULTIPLICATION.Name = "radioBTN_MULTIPLICATION";
            this.radioBTN_MULTIPLICATION.Size = new System.Drawing.Size(128, 17);
            this.radioBTN_MULTIPLICATION.TabIndex = 2;
            this.radioBTN_MULTIPLICATION.TabStop = true;
            this.radioBTN_MULTIPLICATION.Text = "MULTIPLICATION";
            this.radioBTN_MULTIPLICATION.UseVisualStyleBackColor = true;
            this.radioBTN_MULTIPLICATION.CheckedChanged += new System.EventHandler(this.radioBTN_MULTIPLICATION_CheckedChanged);
            // 
            // radioBTN_SUBTRACTION
            // 
            this.radioBTN_SUBTRACTION.AutoSize = true;
            this.radioBTN_SUBTRACTION.Location = new System.Drawing.Point(144, 32);
            this.radioBTN_SUBTRACTION.Name = "radioBTN_SUBTRACTION";
            this.radioBTN_SUBTRACTION.Size = new System.Drawing.Size(113, 17);
            this.radioBTN_SUBTRACTION.TabIndex = 1;
            this.radioBTN_SUBTRACTION.TabStop = true;
            this.radioBTN_SUBTRACTION.Text = "SUBTRACTION";
            this.radioBTN_SUBTRACTION.UseVisualStyleBackColor = true;
            this.radioBTN_SUBTRACTION.CheckedChanged += new System.EventHandler(this.radioBTN_SUBTRACTION_CheckedChanged);
            // 
            // radioBTN_ADDITION
            // 
            this.radioBTN_ADDITION.AutoSize = true;
            this.radioBTN_ADDITION.Location = new System.Drawing.Point(10, 32);
            this.radioBTN_ADDITION.Name = "radioBTN_ADDITION";
            this.radioBTN_ADDITION.Size = new System.Drawing.Size(85, 17);
            this.radioBTN_ADDITION.TabIndex = 0;
            this.radioBTN_ADDITION.TabStop = true;
            this.radioBTN_ADDITION.Text = "ADDITION";
            this.radioBTN_ADDITION.UseVisualStyleBackColor = true;
            this.radioBTN_ADDITION.CheckedChanged += new System.EventHandler(this.radioBTN_ADDITION_CheckedChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(129, 45);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(129, 74);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 4;
            // 
            // buttonANSWER
            // 
            this.buttonANSWER.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.buttonANSWER.Location = new System.Drawing.Point(55, 238);
            this.buttonANSWER.Name = "buttonANSWER";
            this.buttonANSWER.Size = new System.Drawing.Size(75, 23);
            this.buttonANSWER.TabIndex = 5;
            this.buttonANSWER.Text = "ANSWER";
            this.buttonANSWER.UseVisualStyleBackColor = false;
            this.buttonANSWER.Click += new System.EventHandler(this.buttonANSWER_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.labelANSWER);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(55, 286);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 100);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ANSWER";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // labelANSWER
            // 
            this.labelANSWER.AutoSize = true;
            this.labelANSWER.Location = new System.Drawing.Point(7, 20);
            this.labelANSWER.Name = "labelANSWER";
            this.labelANSWER.Size = new System.Drawing.Size(0, 13);
            this.labelANSWER.TabIndex = 0;
            this.labelANSWER.Visible = false;
            // 
            // ASMDcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(400, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.buttonANSWER);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ASMDcs";
            this.Text = "ANSWER";
            this.Load += new System.EventHandler(this.ASMDcs_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button buttonANSWER;
        private System.Windows.Forms.RadioButton radioBTN_DIVISION;
        private System.Windows.Forms.RadioButton radioBTN_MULTIPLICATION;
        private System.Windows.Forms.RadioButton radioBTN_SUBTRACTION;
        private System.Windows.Forms.RadioButton radioBTN_ADDITION;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label labelANSWER;
    }
}