namespace T5_23SOECE11606_RAM
{
    partial class ControlForm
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
            this.BTN_P1 = new System.Windows.Forms.Button();
            this.BTN_P2 = new System.Windows.Forms.Button();
            this.BTN_P3 = new System.Windows.Forms.Button();
            this.BTN_P4 = new System.Windows.Forms.Button();
            this.BTN_P5 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // BTN_P1
            // 
            this.BTN_P1.Location = new System.Drawing.Point(12, 106);
            this.BTN_P1.Name = "BTN_P1";
            this.BTN_P1.Size = new System.Drawing.Size(165, 38);
            this.BTN_P1.TabIndex = 0;
            this.BTN_P1.Text = "PROGRAM: 1";
            this.BTN_P1.UseVisualStyleBackColor = true;
            this.BTN_P1.Click += new System.EventHandler(this.BTN_P1_Click);
            // 
            // BTN_P2
            // 
            this.BTN_P2.Location = new System.Drawing.Point(12, 168);
            this.BTN_P2.Name = "BTN_P2";
            this.BTN_P2.Size = new System.Drawing.Size(165, 38);
            this.BTN_P2.TabIndex = 1;
            this.BTN_P2.Text = "PROGRAM: 2";
            this.BTN_P2.UseVisualStyleBackColor = true;
            this.BTN_P2.Click += new System.EventHandler(this.BTN_P2_Click);
            // 
            // BTN_P3
            // 
            this.BTN_P3.Location = new System.Drawing.Point(12, 229);
            this.BTN_P3.Name = "BTN_P3";
            this.BTN_P3.Size = new System.Drawing.Size(165, 38);
            this.BTN_P3.TabIndex = 2;
            this.BTN_P3.Text = "PROGRAM: 3";
            this.BTN_P3.UseVisualStyleBackColor = true;
            this.BTN_P3.Click += new System.EventHandler(this.BTN_P3_Click);
            // 
            // BTN_P4
            // 
            this.BTN_P4.Location = new System.Drawing.Point(12, 286);
            this.BTN_P4.Name = "BTN_P4";
            this.BTN_P4.Size = new System.Drawing.Size(165, 38);
            this.BTN_P4.TabIndex = 3;
            this.BTN_P4.Text = "PROGRAM: 4";
            this.BTN_P4.UseVisualStyleBackColor = true;
            this.BTN_P4.Click += new System.EventHandler(this.BTN_P4_Click);
            // 
            // BTN_P5
            // 
            this.BTN_P5.Location = new System.Drawing.Point(12, 340);
            this.BTN_P5.Name = "BTN_P5";
            this.BTN_P5.Size = new System.Drawing.Size(165, 38);
            this.BTN_P5.TabIndex = 4;
            this.BTN_P5.Text = "PROGRAM: 5";
            this.BTN_P5.UseVisualStyleBackColor = true;
            this.BTN_P5.Click += new System.EventHandler(this.BTN_P5_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.Red;
            this.textBox1.Location = new System.Drawing.Point(12, 56);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(165, 31);
            this.textBox1.TabIndex = 5;
            this.textBox1.Text = "Control_FORM";
            // 
            // ControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::T5_23SOECE11606_RAM.Properties.Resources.colorful_stylized_illustration_magical_forest_36682_142197;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.BTN_P5);
            this.Controls.Add(this.BTN_P4);
            this.Controls.Add(this.BTN_P3);
            this.Controls.Add(this.BTN_P2);
            this.Controls.Add(this.BTN_P1);
            this.Name = "ControlForm";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTN_P1;
        private System.Windows.Forms.Button BTN_P2;
        private System.Windows.Forms.Button BTN_P3;
        private System.Windows.Forms.Button BTN_P4;
        private System.Windows.Forms.Button BTN_P5;
        private System.Windows.Forms.TextBox textBox1;
    }
}