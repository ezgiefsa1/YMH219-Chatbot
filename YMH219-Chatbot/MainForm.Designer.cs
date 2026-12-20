namespace YMH219_Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            rtbSohbet = new System.Windows.Forms.RichTextBox();
            txtMesaj = new System.Windows.Forms.TextBox();
            btnGonder = new System.Windows.Forms.Button();
            lblDurum = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                             | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbSohbet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new System.Drawing.Point(12, 12);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new System.Drawing.Size(660, 380);
            rtbSohbet.TabIndex = 2;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left
                            | System.Windows.Forms.AnchorStyles.Right;
            txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMesaj.Location = new System.Drawing.Point(12, 402);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new System.Drawing.Size(560, 26);
            txtMesaj.TabIndex = 0;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnGonder.Location = new System.Drawing.Point(582, 400);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new System.Drawing.Size(90, 30);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new System.Drawing.Point(12, 436);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new System.Drawing.Size(40, 15);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Hazır";
            // 
            // MainForm
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(684, 461);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(lblDurum);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            FormClosing += MainForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Label lblDurum;
    }
}
