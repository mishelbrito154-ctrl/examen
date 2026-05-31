namespace examen
{
    partial class Form2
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
            this.textnota1 = new System.Windows.Forms.TextBox();
            this.Textnota2 = new System.Windows.Forms.TextBox();
            this.Textnota3 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textnota4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textnota1
            // 
            this.textnota1.Location = new System.Drawing.Point(462, 202);
            this.textnota1.Name = "textnota1";
            this.textnota1.Size = new System.Drawing.Size(100, 22);
            this.textnota1.TabIndex = 1;
            this.textnota1.Text = "Textnota1";
            // 
            // Textnota2
            // 
            this.Textnota2.Location = new System.Drawing.Point(462, 252);
            this.Textnota2.Name = "Textnota2";
            this.Textnota2.Size = new System.Drawing.Size(100, 22);
            this.Textnota2.TabIndex = 2;
            this.Textnota2.Text = "textnota2";
            // 
            // Textnota3
            // 
            this.Textnota3.Location = new System.Drawing.Point(462, 297);
            this.Textnota3.Name = "Textnota3";
            this.Textnota3.Size = new System.Drawing.Size(100, 22);
            this.Textnota3.TabIndex = 3;
            this.Textnota3.Text = "textnota3";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(506, 134);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textnota4
            // 
            this.textnota4.Location = new System.Drawing.Point(462, 341);
            this.textnota4.Name = "textnota4";
            this.textnota4.Size = new System.Drawing.Size(100, 22);
            this.textnota4.TabIndex = 5;
            this.textnota4.Text = " ";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textnota4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Textnota3);
            this.Controls.Add(this.Textnota2);
            this.Controls.Add(this.textnota1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textnota1;
        private System.Windows.Forms.TextBox Textnota2;
        private System.Windows.Forms.TextBox Textnota3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textnota4;
    }
}