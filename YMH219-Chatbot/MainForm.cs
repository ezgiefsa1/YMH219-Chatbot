using System;
using System.Threading;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class MainForm : Form
    {
        private readonly ChatServisi _servis = new ChatServisi();

        public MainForm()
        {
            InitializeComponent();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();
            if (mesaj.Length == 0)
                return;

            btnGonder.Enabled = false;
            txtMesaj.Clear();
            rtbSohbet.AppendText("Sen: " + mesaj + Environment.NewLine);
            lblDurum.Text = "Bot düşünüyor...";

            try
            {
                string cevap = await _servis.GonderAsync(mesaj, null, CancellationToken.None);
                rtbSohbet.AppendText("Bot: " + cevap + Environment.NewLine + Environment.NewLine);
                lblDurum.Text = "Hazır";
            }
            catch (ChatHatasi ex)
            {
                rtbSohbet.AppendText("(mesaj gönderilemedi)" + Environment.NewLine + Environment.NewLine);
                lblDurum.Text = ex.Baslik;
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Select();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _servis.Dispose();
        }
    }
}
