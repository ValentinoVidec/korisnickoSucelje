namespace korisnickoSucelje
{
    partial class Form1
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1Ime = new System.Windows.Forms.TextBox();
            this.textBox2Prezime = new System.Windows.Forms.TextBox();
            this.textBox3GodinaRođenja = new System.Windows.Forms.TextBox();
            this.textBox4EmailAdresa = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(285, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ime";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(285, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Prezime";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(285, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Godina rođenja";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(285, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "E-mail adresa";
            // 
            // textBox1Ime
            // 
            this.textBox1Ime.Location = new System.Drawing.Point(377, 87);
            this.textBox1Ime.Name = "textBox1Ime";
            this.textBox1Ime.Size = new System.Drawing.Size(92, 20);
            this.textBox1Ime.TabIndex = 4;
            // 
            // textBox2Prezime
            // 
            this.textBox2Prezime.Location = new System.Drawing.Point(377, 121);
            this.textBox2Prezime.Name = "textBox2Prezime";
            this.textBox2Prezime.Size = new System.Drawing.Size(92, 20);
            this.textBox2Prezime.TabIndex = 5;
            // 
            // textBox3GodinaRođenja
            // 
            this.textBox3GodinaRođenja.Location = new System.Drawing.Point(377, 159);
            this.textBox3GodinaRođenja.Name = "textBox3GodinaRođenja";
            this.textBox3GodinaRođenja.Size = new System.Drawing.Size(92, 20);
            this.textBox3GodinaRođenja.TabIndex = 6;
            // 
            // textBox4EmailAdresa
            // 
            this.textBox4EmailAdresa.Location = new System.Drawing.Point(377, 195);
            this.textBox4EmailAdresa.Name = "textBox4EmailAdresa";
            this.textBox4EmailAdresa.Size = new System.Drawing.Size(92, 20);
            this.textBox4EmailAdresa.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(330, 261);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 22);
            this.button1.TabIndex = 8;
            this.button1.Text = "Export u CSV";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox4EmailAdresa);
            this.Controls.Add(this.textBox3GodinaRođenja);
            this.Controls.Add(this.textBox2Prezime);
            this.Controls.Add(this.textBox1Ime);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1Ime;
        private System.Windows.Forms.TextBox textBox2Prezime;
        private System.Windows.Forms.TextBox textBox3GodinaRođenja;
        private System.Windows.Forms.TextBox textBox4EmailAdresa;
        private System.Windows.Forms.Button button1;
    }
}

