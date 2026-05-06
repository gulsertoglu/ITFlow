namespace ITFlow.Forms
{
    partial class CalisanForm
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
            this.tpDestekTalepleri = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblKonu = new System.Windows.Forms.Label();
            this.btnGonder = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtKonu = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblDestekTalepleriYonetimi = new System.Windows.Forms.Label();
            this.dgvDestekTalep = new System.Windows.Forms.DataGridView();
            this.tpVarlikYonetimi = new System.Windows.Forms.TabPage();
            this.tcMudur = new System.Windows.Forms.TabControl();
            this.lblVarlikBilgileri = new System.Windows.Forms.Label();
            this.dgvVarlik = new System.Windows.Forms.DataGridView();
            this.tpDestekTalepleri.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDestekTalep)).BeginInit();
            this.tpVarlikYonetimi.SuspendLayout();
            this.tcMudur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVarlik)).BeginInit();
            this.SuspendLayout();
            // 
            // tpDestekTalepleri
            // 
            this.tpDestekTalepleri.Controls.Add(this.tableLayoutPanel1);
            this.tpDestekTalepleri.Location = new System.Drawing.Point(4, 25);
            this.tpDestekTalepleri.Name = "tpDestekTalepleri";
            this.tpDestekTalepleri.Padding = new System.Windows.Forms.Padding(3);
            this.tpDestekTalepleri.Size = new System.Drawing.Size(1302, 676);
            this.tpDestekTalepleri.TabIndex = 3;
            this.tpDestekTalepleri.Text = "Destek Taleplerim";
            this.tpDestekTalepleri.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel4, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel5, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1296, 670);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.LavenderBlush;
            this.panel5.Controls.Add(this.txtAciklama);
            this.panel5.Controls.Add(this.txtKonu);
            this.panel5.Controls.Add(this.lblAciklama);
            this.panel5.Controls.Add(this.btnGonder);
            this.panel5.Controls.Add(this.lblKonu);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(3, 3);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(642, 664);
            this.panel5.TabIndex = 2;
            // 
            // lblKonu
            // 
            this.lblKonu.AutoSize = true;
            this.lblKonu.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblKonu.Location = new System.Drawing.Point(62, 108);
            this.lblKonu.Name = "lblKonu";
            this.lblKonu.Size = new System.Drawing.Size(48, 20);
            this.lblKonu.TabIndex = 10;
            this.lblKonu.Text = "Konu:";
            // 
            // btnGonder
            // 
            this.btnGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(223)))), ((int)(((byte)(246)))));
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(33)))), ((int)(((byte)(79)))));
            this.btnGonder.Location = new System.Drawing.Point(386, 312);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(115, 46);
            this.btnGonder.TabIndex = 13;
            this.btnGonder.Text = "Gönder 🚀";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblAciklama.Location = new System.Drawing.Point(35, 169);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(71, 20);
            this.lblAciklama.TabIndex = 18;
            this.lblAciklama.Text = "Açıklama:";
            // 
            // txtKonu
            // 
            this.txtKonu.Location = new System.Drawing.Point(168, 105);
            this.txtKonu.Name = "txtKonu";
            this.txtKonu.Size = new System.Drawing.Size(197, 22);
            this.txtKonu.TabIndex = 22;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(168, 163);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(197, 103);
            this.txtAciklama.TabIndex = 23;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.panel4.Controls.Add(this.dgvDestekTalep);
            this.panel4.Controls.Add(this.lblDestekTalepleriYonetimi);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(651, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(642, 664);
            this.panel4.TabIndex = 3;
            // 
            // lblDestekTalepleriYonetimi
            // 
            this.lblDestekTalepleriYonetimi.AutoSize = true;
            this.lblDestekTalepleriYonetimi.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDestekTalepleriYonetimi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblDestekTalepleriYonetimi.Location = new System.Drawing.Point(24, 17);
            this.lblDestekTalepleriYonetimi.Name = "lblDestekTalepleriYonetimi";
            this.lblDestekTalepleriYonetimi.Size = new System.Drawing.Size(136, 20);
            this.lblDestekTalepleriYonetimi.TabIndex = 0;
            this.lblDestekTalepleriYonetimi.Text = "Destek Taleplerim\r\n";
            // 
            // dgvDestekTalep
            // 
            this.dgvDestekTalep.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDestekTalep.Location = new System.Drawing.Point(28, 63);
            this.dgvDestekTalep.Name = "dgvDestekTalep";
            this.dgvDestekTalep.RowHeadersWidth = 51;
            this.dgvDestekTalep.RowTemplate.Height = 24;
            this.dgvDestekTalep.Size = new System.Drawing.Size(609, 592);
            this.dgvDestekTalep.TabIndex = 1;
            // 
            // tpVarlikYonetimi
            // 
            this.tpVarlikYonetimi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.tpVarlikYonetimi.Controls.Add(this.dgvVarlik);
            this.tpVarlikYonetimi.Controls.Add(this.lblVarlikBilgileri);
            this.tpVarlikYonetimi.Location = new System.Drawing.Point(4, 25);
            this.tpVarlikYonetimi.Name = "tpVarlikYonetimi";
            this.tpVarlikYonetimi.Padding = new System.Windows.Forms.Padding(3);
            this.tpVarlikYonetimi.Size = new System.Drawing.Size(1302, 676);
            this.tpVarlikYonetimi.TabIndex = 2;
            this.tpVarlikYonetimi.Text = "Varlıklarım";
            // 
            // tcMudur
            // 
            this.tcMudur.Controls.Add(this.tpVarlikYonetimi);
            this.tcMudur.Controls.Add(this.tpDestekTalepleri);
            this.tcMudur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcMudur.Location = new System.Drawing.Point(0, 0);
            this.tcMudur.Name = "tcMudur";
            this.tcMudur.SelectedIndex = 0;
            this.tcMudur.Size = new System.Drawing.Size(1310, 705);
            this.tcMudur.TabIndex = 2;
            // 
            // lblVarlikBilgileri
            // 
            this.lblVarlikBilgileri.AutoSize = true;
            this.lblVarlikBilgileri.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVarlikBilgileri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblVarlikBilgileri.Location = new System.Drawing.Point(30, 24);
            this.lblVarlikBilgileri.Name = "lblVarlikBilgileri";
            this.lblVarlikBilgileri.Size = new System.Drawing.Size(90, 20);
            this.lblVarlikBilgileri.TabIndex = 0;
            this.lblVarlikBilgileri.Text = "Varlıklarım";
            // 
            // dgvVarlik
            // 
            this.dgvVarlik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVarlik.Location = new System.Drawing.Point(34, 89);
            this.dgvVarlik.Name = "dgvVarlik";
            this.dgvVarlik.RowHeadersWidth = 51;
            this.dgvVarlik.RowTemplate.Height = 24;
            this.dgvVarlik.Size = new System.Drawing.Size(1169, 533);
            this.dgvVarlik.TabIndex = 1;
            // 
            // CalisanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 705);
            this.Controls.Add(this.tcMudur);
            this.Name = "CalisanForm";
            this.Text = "IT-Flow | Çalışan Paneli";
            this.tpDestekTalepleri.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDestekTalep)).EndInit();
            this.tpVarlikYonetimi.ResumeLayout(false);
            this.tpVarlikYonetimi.PerformLayout();
            this.tcMudur.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVarlik)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tpDestekTalepleri;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataGridView dgvDestekTalep;
        private System.Windows.Forms.Label lblDestekTalepleriYonetimi;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtKonu;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Label lblKonu;
        private System.Windows.Forms.TabPage tpVarlikYonetimi;
        private System.Windows.Forms.TabControl tcMudur;
        private System.Windows.Forms.DataGridView dgvVarlik;
        private System.Windows.Forms.Label lblVarlikBilgileri;
    }
}