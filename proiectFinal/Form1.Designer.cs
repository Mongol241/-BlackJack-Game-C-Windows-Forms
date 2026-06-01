namespace proiectFinal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.buttonStart = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtValPlayer = new System.Windows.Forms.TextBox();
            this.labValDealer = new System.Windows.Forms.Label();
            this.txtValDealer = new System.Windows.Forms.TextBox();
            this.btnHit = new System.Windows.Forms.Button();
            this.btnStand = new System.Windows.Forms.Button();
            this.labRez = new System.Windows.Forms.Label();
            this.btnJoacaDinNou = new System.Windows.Forms.Button();
            this.btnIesire = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(290, 220);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(195, 46);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "Start Joc";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(290, 272);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(195, 43);
            this.button2.TabIndex = 1;
            this.button2.Text = "Joc in retea ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(279, 256);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Valoarea ta :";
            this.label1.Visible = false;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtValPlayer
            // 
            this.txtValPlayer.Location = new System.Drawing.Point(282, 272);
            this.txtValPlayer.Name = "txtValPlayer";
            this.txtValPlayer.Size = new System.Drawing.Size(64, 20);
            this.txtValPlayer.TabIndex = 3;
            this.txtValPlayer.Visible = false;
            this.txtValPlayer.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            // 
            // labValDealer
            // 
            this.labValDealer.AutoSize = true;
            this.labValDealer.Location = new System.Drawing.Point(287, 40);
            this.labValDealer.Name = "labValDealer";
            this.labValDealer.Size = new System.Drawing.Size(78, 13);
            this.labValDealer.TabIndex = 4;
            this.labValDealer.Text = "Valoare dealer:";
            this.labValDealer.Visible = false;
            this.labValDealer.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtValDealer
            // 
            this.txtValDealer.Location = new System.Drawing.Point(290, 56);
            this.txtValDealer.Name = "txtValDealer";
            this.txtValDealer.Size = new System.Drawing.Size(56, 20);
            this.txtValDealer.TabIndex = 5;
            this.txtValDealer.Visible = false;
            this.txtValDealer.TextChanged += new System.EventHandler(this.txtValDealer_TextChanged);
            // 
            // btnHit
            // 
            this.btnHit.Location = new System.Drawing.Point(290, 388);
            this.btnHit.Name = "btnHit";
            this.btnHit.Size = new System.Drawing.Size(75, 23);
            this.btnHit.TabIndex = 6;
            this.btnHit.Text = "Hit";
            this.btnHit.UseVisualStyleBackColor = true;
            this.btnHit.Visible = false;
            this.btnHit.Click += new System.EventHandler(this.btnHit_Click);
            // 
            // btnStand
            // 
            this.btnStand.Location = new System.Drawing.Point(410, 388);
            this.btnStand.Name = "btnStand";
            this.btnStand.Size = new System.Drawing.Size(75, 23);
            this.btnStand.TabIndex = 7;
            this.btnStand.Text = "Stand";
            this.btnStand.UseVisualStyleBackColor = true;
            this.btnStand.Visible = false;
            this.btnStand.Click += new System.EventHandler(this.btnStand_Click);
            // 
            // labRez
            // 
            this.labRez.AutoSize = true;
            this.labRez.Location = new System.Drawing.Point(287, 175);
            this.labRez.Name = "labRez";
            this.labRez.Size = new System.Drawing.Size(42, 13);
            this.labRez.TabIndex = 8;
            this.labRez.Text = "xxxxxxx";
            this.labRez.Visible = false;
            // 
            // btnJoacaDinNou
            // 
            this.btnJoacaDinNou.Location = new System.Drawing.Point(649, 154);
            this.btnJoacaDinNou.Name = "btnJoacaDinNou";
            this.btnJoacaDinNou.Size = new System.Drawing.Size(123, 34);
            this.btnJoacaDinNou.TabIndex = 9;
            this.btnJoacaDinNou.Text = "Joaca din nou";
            this.btnJoacaDinNou.UseVisualStyleBackColor = true;
            this.btnJoacaDinNou.Visible = false;
            this.btnJoacaDinNou.Click += new System.EventHandler(this.btnJoacaDinNou_Click);
            // 
            // btnIesire
            // 
            this.btnIesire.Location = new System.Drawing.Point(649, 194);
            this.btnIesire.Name = "btnIesire";
            this.btnIesire.Size = new System.Drawing.Size(123, 31);
            this.btnIesire.TabIndex = 10;
            this.btnIesire.Text = "Iesi din joc ";
            this.btnIesire.UseVisualStyleBackColor = true;
            this.btnIesire.Visible = false;
            this.btnIesire.Click += new System.EventHandler(this.btnIesire_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.btnIesire);
            this.Controls.Add(this.btnJoacaDinNou);
            this.Controls.Add(this.labRez);
            this.Controls.Add(this.btnStand);
            this.Controls.Add(this.btnHit);
            this.Controls.Add(this.txtValDealer);
            this.Controls.Add(this.labValDealer);
            this.Controls.Add(this.txtValPlayer);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.buttonStart);
            this.Name = "Form1";
            this.ShowInTaskbar = false;
            this.Text = "BlackJack Game ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtValPlayer;
        private System.Windows.Forms.Label labValDealer;
        private System.Windows.Forms.TextBox txtValDealer;
        private System.Windows.Forms.Button btnHit;
        private System.Windows.Forms.Button btnStand;
        private System.Windows.Forms.Label labRez;
        private System.Windows.Forms.Button btnJoacaDinNou;
        private System.Windows.Forms.Button btnIesire;
    }
}

