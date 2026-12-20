namespace YMH219_Chatbot
{
    partial class MainForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizler.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblDurum = new System.Windows.Forms.Label();
            rtbSohbet = new System.Windows.Forms.RichTextBox();
            pnlAlt = new System.Windows.Forms.Panel();
            txtMesaj = new System.Windows.Forms.TextBox();
            btnGonder = new System.Windows.Forms.Button();
            btnDurdur = new System.Windows.Forms.Button();
            prgBekleme = new System.Windows.Forms.ProgressBar();
            pnlSag = new System.Windows.Forms.Panel();
            grpModel = new System.Windows.Forms.GroupBox();
            cmbModel = new System.Windows.Forms.ComboBox();
            btnModelYenile = new System.Windows.Forms.Button();
            lblAdres = new System.Windows.Forms.Label();
            lblSicaklik = new System.Windows.Forms.Label();
            numSicaklik = new System.Windows.Forms.NumericUpDown();
            grpRol = new System.Windows.Forms.GroupBox();
            cmbRol = new System.Windows.Forms.ComboBox();
            txtSistemTalimati = new System.Windows.Forms.TextBox();
            grpSohbet = new System.Windows.Forms.GroupBox();
            btnTemizle = new System.Windows.Forms.Button();
            btnKaydet = new System.Windows.Forms.Button();
            btnAc = new System.Windows.Forms.Button();
            lblBaglam = new System.Windows.Forms.Label();
            toolTip = new System.Windows.Forms.ToolTip(components);
            pnlAlt.SuspendLayout();
            pnlSag.SuspendLayout();
            grpModel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSicaklik).BeginInit();
            grpRol.SuspendLayout();
            grpSohbet.SuspendLayout();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.BackColor = System.Drawing.Color.Gray;
            lblDurum.Dock = System.Windows.Forms.DockStyle.Top;
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblDurum.ForeColor = System.Drawing.Color.White;
            lblDurum.Location = new System.Drawing.Point(0, 0);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new System.Drawing.Size(1040, 30);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "  Hazır";
            lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rtbSohbet
            // 
            rtbSohbet.BackColor = System.Drawing.Color.White;
            rtbSohbet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbSohbet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new System.Drawing.Point(0, 30);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new System.Drawing.Size(740, 570);
            rtbSohbet.TabIndex = 3;
            rtbSohbet.TabStop = false;
            rtbSohbet.Text = "";
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Controls.Add(btnDurdur);
            pnlAlt.Controls.Add(prgBekleme);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(0, 600);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(740, 100);
            pnlAlt.TabIndex = 1;
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMesaj.Location = new System.Drawing.Point(10, 10);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajını yaz... (Enter: gönder, Shift+Enter: yeni satır, /yardim: komutlar)";
            txtMesaj.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtMesaj.Size = new System.Drawing.Size(590, 80);
            txtMesaj.TabIndex = 0;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnGonder.BackColor = System.Drawing.Color.FromArgb(25, 95, 170);
            btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGonder.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnGonder.ForeColor = System.Drawing.Color.White;
            btnGonder.Location = new System.Drawing.Point(610, 10);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new System.Drawing.Size(120, 40);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder ➤";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDurdur.Location = new System.Drawing.Point(610, 54);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new System.Drawing.Size(120, 26);
            btnDurdur.TabIndex = 2;
            btnDurdur.Text = "■ Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // prgBekleme
            // 
            prgBekleme.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            prgBekleme.Location = new System.Drawing.Point(610, 84);
            prgBekleme.MarqueeAnimationSpeed = 30;
            prgBekleme.Name = "prgBekleme";
            prgBekleme.Size = new System.Drawing.Size(120, 8);
            prgBekleme.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            prgBekleme.TabIndex = 3;
            prgBekleme.Visible = false;
            // 
            // pnlSag
            // 
            pnlSag.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            pnlSag.Controls.Add(grpModel);
            pnlSag.Controls.Add(grpRol);
            pnlSag.Controls.Add(grpSohbet);
            pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            pnlSag.Location = new System.Drawing.Point(740, 30);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new System.Drawing.Size(300, 670);
            pnlSag.TabIndex = 2;
            // 
            // grpModel
            // 
            grpModel.Controls.Add(cmbModel);
            grpModel.Controls.Add(btnModelYenile);
            grpModel.Controls.Add(lblAdres);
            grpModel.Controls.Add(lblSicaklik);
            grpModel.Controls.Add(numSicaklik);
            grpModel.Location = new System.Drawing.Point(10, 8);
            grpModel.Name = "grpModel";
            grpModel.Size = new System.Drawing.Size(280, 118);
            grpModel.TabIndex = 0;
            grpModel.TabStop = false;
            grpModel.Text = "Model (Ollama)";
            // 
            // cmbModel
            // 
            cmbModel.Location = new System.Drawing.Point(12, 26);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new System.Drawing.Size(214, 23);
            cmbModel.TabIndex = 0;
            toolTip.SetToolTip(cmbModel, "Bilgisayarda yüklü modeller. Yeni model: komut satırında  ollama pull <ad>");
            // 
            // btnModelYenile
            // 
            btnModelYenile.Location = new System.Drawing.Point(232, 25);
            btnModelYenile.Name = "btnModelYenile";
            btnModelYenile.Size = new System.Drawing.Size(36, 25);
            btnModelYenile.TabIndex = 1;
            btnModelYenile.Text = "↻";
            toolTip.SetToolTip(btnModelYenile, "Ollama'ya yeniden bağlan ve model listesini yenile");
            btnModelYenile.UseVisualStyleBackColor = true;
            btnModelYenile.Click += btnModelYenile_Click;
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.ForeColor = System.Drawing.Color.DimGray;
            lblAdres.Location = new System.Drawing.Point(12, 56);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new System.Drawing.Size(50, 15);
            lblAdres.TabIndex = 2;
            lblAdres.Text = "Sunucu:";
            // 
            // lblSicaklik
            // 
            lblSicaklik.AutoSize = true;
            lblSicaklik.Location = new System.Drawing.Point(12, 85);
            lblSicaklik.Name = "lblSicaklik";
            lblSicaklik.Size = new System.Drawing.Size(150, 15);
            lblSicaklik.TabIndex = 3;
            lblSicaklik.Text = "Yaratıcılık (temperature):";
            // 
            // numSicaklik
            // 
            numSicaklik.DecimalPlaces = 1;
            numSicaklik.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numSicaklik.Location = new System.Drawing.Point(198, 82);
            numSicaklik.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numSicaklik.Name = "numSicaklik";
            numSicaklik.Size = new System.Drawing.Size(70, 23);
            numSicaklik.TabIndex = 4;
            toolTip.SetToolTip(numSicaklik, "0: daha tutarlı cevaplar, 1: daha yaratıcı cevaplar");
            // 
            // grpRol
            // 
            grpRol.Controls.Add(cmbRol);
            grpRol.Controls.Add(txtSistemTalimati);
            grpRol.Location = new System.Drawing.Point(10, 134);
            grpRol.Name = "grpRol";
            grpRol.Size = new System.Drawing.Size(280, 250);
            grpRol.TabIndex = 1;
            grpRol.TabStop = false;
            grpRol.Text = "Bot rolü (sistem talimatı)";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRol.Location = new System.Drawing.Point(12, 26);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new System.Drawing.Size(256, 23);
            cmbRol.TabIndex = 0;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            // 
            // txtSistemTalimati
            // 
            txtSistemTalimati.Location = new System.Drawing.Point(12, 58);
            txtSistemTalimati.Multiline = true;
            txtSistemTalimati.Name = "txtSistemTalimati";
            txtSistemTalimati.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSistemTalimati.Size = new System.Drawing.Size(256, 180);
            txtSistemTalimati.TabIndex = 1;
            toolTip.SetToolTip(txtSistemTalimati, "Her mesajda bota 'system' rolüyle gönderilir. Değiştirebilirsin.");
            txtSistemTalimati.TextChanged += txtSistemTalimati_TextChanged;
            // 
            // grpSohbet
            // 
            grpSohbet.Controls.Add(btnTemizle);
            grpSohbet.Controls.Add(btnKaydet);
            grpSohbet.Controls.Add(btnAc);
            grpSohbet.Controls.Add(lblBaglam);
            grpSohbet.Location = new System.Drawing.Point(10, 392);
            grpSohbet.Name = "grpSohbet";
            grpSohbet.Size = new System.Drawing.Size(280, 170);
            grpSohbet.TabIndex = 2;
            grpSohbet.TabStop = false;
            grpSohbet.Text = "Sohbet geçmişi";
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new System.Drawing.Point(12, 24);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new System.Drawing.Size(256, 32);
            btnTemizle.TabIndex = 0;
            btnTemizle.Text = "Yeni Sohbet (Geçmişi Temizle)";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new System.Drawing.Point(12, 62);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(256, 32);
            btnKaydet.TabIndex = 1;
            btnKaydet.Text = "Sohbeti Kaydet (.json / .txt)";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnAc
            // 
            btnAc.Location = new System.Drawing.Point(12, 100);
            btnAc.Name = "btnAc";
            btnAc.Size = new System.Drawing.Size(256, 32);
            btnAc.TabIndex = 2;
            btnAc.Text = "Kayıtlı Sohbeti Aç";
            btnAc.UseVisualStyleBackColor = true;
            btnAc.Click += btnAc_Click;
            // 
            // lblBaglam
            // 
            lblBaglam.ForeColor = System.Drawing.Color.DimGray;
            lblBaglam.Location = new System.Drawing.Point(12, 138);
            lblBaglam.Name = "lblBaglam";
            lblBaglam.Size = new System.Drawing.Size(256, 24);
            lblBaglam.TabIndex = 3;
            lblBaglam.Text = "Geçmiş boş";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1040, 700);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(pnlSag);
            Controls.Add(lblDurum);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(900, 640);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot — LLM ile Sohbet (Ollama)";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            pnlSag.ResumeLayout(false);
            grpModel.ResumeLayout(false);
            grpModel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSicaklik).EndInit();
            grpRol.ResumeLayout(false);
            grpRol.PerformLayout();
            grpSohbet.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.ProgressBar prgBekleme;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Button btnModelYenile;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.Label lblSicaklik;
        private System.Windows.Forms.NumericUpDown numSicaklik;
        private System.Windows.Forms.GroupBox grpRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.TextBox txtSistemTalimati;
        private System.Windows.Forms.GroupBox grpSohbet;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnAc;
        private System.Windows.Forms.Label lblBaglam;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
