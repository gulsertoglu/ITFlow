namespace ITFlow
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
            this.pnlYesil = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pcPapatya = new System.Windows.Forms.PictureBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.pcGoz = new System.Windows.Forms.PictureBox();
            this.lblGirisyap = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.pnlYesil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcPapatya)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcGoz)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlYesil
            // 
            this.pnlYesil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.pnlYesil.Controls.Add(this.lblBaslik);
            this.pnlYesil.Controls.Add(this.pcPapatya);
            this.pnlYesil.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.pnlYesil.Location = new System.Drawing.Point(1, 1);
            this.pnlYesil.Name = "pnlYesil";
            this.pnlYesil.Size = new System.Drawing.Size(531, 688);
            this.pnlYesil.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(168, 67);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(169, 49);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "IT Flow";
            // 
            // pcPapatya
            // 
            this.pcPapatya.Image = ((System.Drawing.Image)(resources.GetObject("pcPapatya.Image")));
            this.pcPapatya.Location = new System.Drawing.Point(0, 176);
            this.pcPapatya.Name = "pcPapatya";
            this.pcPapatya.Size = new System.Drawing.Size(531, 277);
            this.pcPapatya.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcPapatya.TabIndex = 1;
            this.pcPapatya.TabStop = false;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.txtEmail.Location = new System.Drawing.Point(700, 226);
            this.txtEmail.Multiline = true;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(298, 36);
            this.txtEmail.TabIndex = 1;
            // 
            // txtSifre
            // 
            this.txtSifre.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.txtSifre.Location = new System.Drawing.Point(700, 314);
            this.txtSifre.Multiline = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(298, 36);
            this.txtSifre.TabIndex = 2;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(209)))), ((int)(((byte)(220)))));
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGiris.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGiris.Location = new System.Drawing.Point(700, 399);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(298, 55);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Giriş";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // pcGoz
            // 
            this.pcGoz.BackColor = System.Drawing.Color.LavenderBlush;
            this.pcGoz.Image = ((System.Drawing.Image)(resources.GetObject("pcGoz.Image")));
            this.pcGoz.Location = new System.Drawing.Point(959, 323);
            this.pcGoz.Name = "pcGoz";
            this.pcGoz.Size = new System.Drawing.Size(39, 27);
            this.pcGoz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcGoz.TabIndex = 4;
            this.pcGoz.TabStop = false;
            this.pcGoz.Click += new System.EventHandler(this.pcGoz_Click);
            // 
            // lblGirisyap
            // 
            this.lblGirisyap.AutoSize = true;
            this.lblGirisyap.Font = new System.Drawing.Font("Georgia", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGirisyap.Location = new System.Drawing.Point(671, 109);
            this.lblGirisyap.Name = "lblGirisyap";
            this.lblGirisyap.Size = new System.Drawing.Size(360, 49);
            this.lblGirisyap.TabIndex = 2;
            this.lblGirisyap.Text = "Sisteme Giriş Yap";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Georgia", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmail.Location = new System.Drawing.Point(696, 203);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(67, 20);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "E-posta";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Georgia", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifre.Location = new System.Drawing.Point(696, 291);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(45, 20);
            this.lblSifre.TabIndex = 6;
            this.lblSifre.Text = "Şifre";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1172, 687);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblGirisyap);
            this.Controls.Add(this.pcGoz);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.pnlYesil);
            this.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlYesil.ResumeLayout(false);
            this.pnlYesil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcPapatya)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcGoz)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlYesil;
        private System.Windows.Forms.PictureBox pcPapatya;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.PictureBox pcGoz;
        private System.Windows.Forms.Label lblGirisyap;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblSifre;
    }
}

