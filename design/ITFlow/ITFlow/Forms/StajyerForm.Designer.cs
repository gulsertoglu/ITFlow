namespace ITFlow.Forms
{
    partial class StajyerForm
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
            this.tcMudur = new System.Windows.Forms.TabControl();
            this.tpStaj = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.notlar = new System.Windows.Forms.Panel();
            this.dgvNotlarim = new System.Windows.Forms.DataGridView();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.notlar2 = new System.Windows.Forms.Panel();
            this.btnGonder = new System.Windows.Forms.Button();
            this.lblNot = new System.Windows.Forms.Label();
            this.tpDestek = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvDestekTaleplerim = new System.Windows.Forms.DataGridView();
            this.lblDestekTaleplerim = new System.Windows.Forms.Label();
            this.s = new System.Windows.Forms.Panel();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtKonu = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.btnDestekTalepleri = new System.Windows.Forms.Button();
            this.lblKonu = new System.Windows.Forms.Label();
            this.tpDestekTalepleri = new System.Windows.Forms.TabPage();
            this.dgvVarlik = new System.Windows.Forms.DataGridView();
            this.lblVarlikBilgileri = new System.Windows.Forms.Label();
            this.rtxtnot = new System.Windows.Forms.RichTextBox();
            this.tcMudur.SuspendLayout();
            this.tpStaj.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.notlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlarim)).BeginInit();
            this.notlar2.SuspendLayout();
            this.tpDestek.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDestekTaleplerim)).BeginInit();
            this.s.SuspendLayout();
            this.tpDestekTalepleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVarlik)).BeginInit();
            this.SuspendLayout();
            // 
            // tcMudur
            // 
            this.tcMudur.Controls.Add(this.tpDestekTalepleri);
            this.tcMudur.Controls.Add(this.tpStaj);
            this.tcMudur.Controls.Add(this.tpDestek);
            this.tcMudur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcMudur.Location = new System.Drawing.Point(0, 0);
            this.tcMudur.Name = "tcMudur";
            this.tcMudur.SelectedIndex = 0;
            this.tcMudur.Size = new System.Drawing.Size(1292, 741);
            this.tcMudur.TabIndex = 3;
            // 
            // tpStaj
            // 
            this.tpStaj.Controls.Add(this.tableLayoutPanel2);
            this.tpStaj.Location = new System.Drawing.Point(4, 25);
            this.tpStaj.Name = "tpStaj";
            this.tpStaj.Padding = new System.Windows.Forms.Padding(3);
            this.tpStaj.Size = new System.Drawing.Size(1284, 712);
            this.tpStaj.TabIndex = 4;
            this.tpStaj.Text = "Staj Notlarım / Görevlerim";
            this.tpStaj.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.73709F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.26291F));
            this.tableLayoutPanel2.Controls.Add(this.notlar, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.notlar2, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1278, 706);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // notlar
            // 
            this.notlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.notlar.Controls.Add(this.dgvNotlarim);
            this.notlar.Controls.Add(this.lblNotlar);
            this.notlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.notlar.Location = new System.Drawing.Point(792, 3);
            this.notlar.Name = "notlar";
            this.notlar.Size = new System.Drawing.Size(483, 700);
            this.notlar.TabIndex = 3;
            // 
            // dgvNotlarim
            // 
            this.dgvNotlarim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotlarim.Location = new System.Drawing.Point(28, 54);
            this.dgvNotlarim.Name = "dgvNotlarim";
            this.dgvNotlarim.RowHeadersWidth = 51;
            this.dgvNotlarim.RowTemplate.Height = 24;
            this.dgvNotlarim.Size = new System.Drawing.Size(433, 599);
            this.dgvNotlarim.TabIndex = 1;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNotlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblNotlar.Location = new System.Drawing.Point(24, 17);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(72, 20);
            this.lblNotlar.TabIndex = 0;
            this.lblNotlar.Text = "Notlarım";
            // 
            // notlar2
            // 
            this.notlar2.BackColor = System.Drawing.Color.LavenderBlush;
            this.notlar2.Controls.Add(this.rtxtnot);
            this.notlar2.Controls.Add(this.btnGonder);
            this.notlar2.Controls.Add(this.lblNot);
            this.notlar2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.notlar2.Location = new System.Drawing.Point(3, 3);
            this.notlar2.Name = "notlar2";
            this.notlar2.Size = new System.Drawing.Size(783, 700);
            this.notlar2.TabIndex = 2;
            // 
            // btnGonder
            // 
            this.btnGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(223)))), ((int)(((byte)(246)))));
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(33)))), ((int)(((byte)(79)))));
            this.btnGonder.Location = new System.Drawing.Point(470, 404);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(115, 46);
            this.btnGonder.TabIndex = 13;
            this.btnGonder.Text = "Gönder 🚀";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // lblNot
            // 
            this.lblNot.AutoSize = true;
            this.lblNot.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblNot.Location = new System.Drawing.Point(62, 108);
            this.lblNot.Name = "lblNot";
            this.lblNot.Size = new System.Drawing.Size(68, 20);
            this.lblNot.TabIndex = 10;
            this.lblNot.Text = "Notlarım:";
            // 
            // tpDestek
            // 
            this.tpDestek.Controls.Add(this.tableLayoutPanel3);
            this.tpDestek.Location = new System.Drawing.Point(4, 25);
            this.tpDestek.Name = "tpDestek";
            this.tpDestek.Padding = new System.Windows.Forms.Padding(3);
            this.tpDestek.Size = new System.Drawing.Size(1284, 712);
            this.tpDestek.TabIndex = 5;
            this.tpDestek.Text = "Destek Al (Ticket)";
            this.tpDestek.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.s, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1278, 706);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.panel3.Controls.Add(this.dgvDestekTaleplerim);
            this.panel3.Controls.Add(this.lblDestekTaleplerim);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(642, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(633, 700);
            this.panel3.TabIndex = 3;
            // 
            // dgvDestekTaleplerim
            // 
            this.dgvDestekTaleplerim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDestekTaleplerim.Location = new System.Drawing.Point(28, 63);
            this.dgvDestekTaleplerim.Name = "dgvDestekTaleplerim";
            this.dgvDestekTaleplerim.RowHeadersWidth = 51;
            this.dgvDestekTaleplerim.RowTemplate.Height = 24;
            this.dgvDestekTaleplerim.Size = new System.Drawing.Size(609, 592);
            this.dgvDestekTaleplerim.TabIndex = 1;
            // 
            // lblDestekTaleplerim
            // 
            this.lblDestekTaleplerim.AutoSize = true;
            this.lblDestekTaleplerim.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDestekTaleplerim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblDestekTaleplerim.Location = new System.Drawing.Point(24, 17);
            this.lblDestekTaleplerim.Name = "lblDestekTaleplerim";
            this.lblDestekTaleplerim.Size = new System.Drawing.Size(136, 20);
            this.lblDestekTaleplerim.TabIndex = 0;
            this.lblDestekTaleplerim.Text = "Destek Taleplerim\r\n";
            // 
            // s
            // 
            this.s.BackColor = System.Drawing.Color.LavenderBlush;
            this.s.Controls.Add(this.txtAciklama);
            this.s.Controls.Add(this.txtKonu);
            this.s.Controls.Add(this.lblAciklama);
            this.s.Controls.Add(this.btnDestekTalepleri);
            this.s.Controls.Add(this.lblKonu);
            this.s.Dock = System.Windows.Forms.DockStyle.Fill;
            this.s.Location = new System.Drawing.Point(3, 3);
            this.s.Name = "s";
            this.s.Size = new System.Drawing.Size(633, 700);
            this.s.TabIndex = 2;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(168, 163);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(197, 103);
            this.txtAciklama.TabIndex = 23;
            // 
            // txtKonu
            // 
            this.txtKonu.Location = new System.Drawing.Point(168, 105);
            this.txtKonu.Name = "txtKonu";
            this.txtKonu.Size = new System.Drawing.Size(197, 22);
            this.txtKonu.TabIndex = 22;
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
            // btnDestekTalepleri
            // 
            this.btnDestekTalepleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(223)))), ((int)(((byte)(246)))));
            this.btnDestekTalepleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDestekTalepleri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(33)))), ((int)(((byte)(79)))));
            this.btnDestekTalepleri.Location = new System.Drawing.Point(386, 312);
            this.btnDestekTalepleri.Name = "btnDestekTalepleri";
            this.btnDestekTalepleri.Size = new System.Drawing.Size(115, 46);
            this.btnDestekTalepleri.TabIndex = 13;
            this.btnDestekTalepleri.Text = "Gönder 🚀";
            this.btnDestekTalepleri.UseVisualStyleBackColor = false;
            this.btnDestekTalepleri.Click += new System.EventHandler(this.btnDestekTalepleri_Click);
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
            // tpDestekTalepleri
            // 
            this.tpDestekTalepleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.tpDestekTalepleri.Controls.Add(this.dgvVarlik);
            this.tpDestekTalepleri.Controls.Add(this.lblVarlikBilgileri);
            this.tpDestekTalepleri.Location = new System.Drawing.Point(4, 25);
            this.tpDestekTalepleri.Name = "tpDestekTalepleri";
            this.tpDestekTalepleri.Padding = new System.Windows.Forms.Padding(3);
            this.tpDestekTalepleri.Size = new System.Drawing.Size(1284, 712);
            this.tpDestekTalepleri.TabIndex = 3;
            this.tpDestekTalepleri.Text = "Üzerimdeki Ekipmanlar";
            // 
            // dgvVarlik
            // 
            this.dgvVarlik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVarlik.Location = new System.Drawing.Point(60, 122);
            this.dgvVarlik.Name = "dgvVarlik";
            this.dgvVarlik.RowHeadersWidth = 51;
            this.dgvVarlik.RowTemplate.Height = 24;
            this.dgvVarlik.Size = new System.Drawing.Size(1169, 533);
            this.dgvVarlik.TabIndex = 3;
            // 
            // lblVarlikBilgileri
            // 
            this.lblVarlikBilgileri.AutoSize = true;
            this.lblVarlikBilgileri.Font = new System.Drawing.Font("Monotype Corsiva", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVarlikBilgileri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(85)))), ((int)(((byte)(45)))));
            this.lblVarlikBilgileri.Location = new System.Drawing.Point(56, 57);
            this.lblVarlikBilgileri.Name = "lblVarlikBilgileri";
            this.lblVarlikBilgileri.Size = new System.Drawing.Size(90, 20);
            this.lblVarlikBilgileri.TabIndex = 2;
            this.lblVarlikBilgileri.Text = "Varlıklarım";
            // 
            // rtxtnot
            // 
            this.rtxtnot.Location = new System.Drawing.Point(168, 108);
            this.rtxtnot.Name = "rtxtnot";
            this.rtxtnot.Size = new System.Drawing.Size(281, 280);
            this.rtxtnot.TabIndex = 24;
            this.rtxtnot.Text = "";
            // 
            // StajyerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1292, 741);
            this.Controls.Add(this.tcMudur);
            this.Name = "StajyerForm";
            this.Text = "StajyerForm";
            this.tcMudur.ResumeLayout(false);
            this.tpStaj.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.notlar.ResumeLayout(false);
            this.notlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlarim)).EndInit();
            this.notlar2.ResumeLayout(false);
            this.notlar2.PerformLayout();
            this.tpDestek.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDestekTaleplerim)).EndInit();
            this.s.ResumeLayout(false);
            this.s.PerformLayout();
            this.tpDestekTalepleri.ResumeLayout(false);
            this.tpDestekTalepleri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVarlik)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tcMudur;
        private System.Windows.Forms.TabPage tpStaj;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel notlar;
        private System.Windows.Forms.DataGridView dgvNotlarim;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.Panel notlar2;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.TabPage tpDestek;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvDestekTaleplerim;
        private System.Windows.Forms.Label lblDestekTaleplerim;
        private System.Windows.Forms.Panel s;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtKonu;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnDestekTalepleri;
        private System.Windows.Forms.Label lblKonu;
        private System.Windows.Forms.TabPage tpDestekTalepleri;
        private System.Windows.Forms.DataGridView dgvVarlik;
        private System.Windows.Forms.Label lblVarlikBilgileri;
        private System.Windows.Forms.RichTextBox rtxtnot;
    }
}