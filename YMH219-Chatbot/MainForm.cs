using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class MainForm : Form
    {
        private static readonly Color RenkKullanici = Color.FromArgb(25, 95, 170);
        private static readonly Color RenkBot = Color.FromArgb(20, 120, 70);
        private static readonly Color RenkSistem = Color.Gray;
        private static readonly Color RenkHata = Color.Firebrick;

        private ChatServisi _servis;

        // Mesaj gönderilirken dolu olur; Durdur butonu bunu kullanır.
        private CancellationTokenSource _iptalKaynagi;

        public MainForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // Açılış / kapanış
        // ------------------------------------------------------------------

        private async void MainForm_Load(object sender, EventArgs e)
        {
            Ayarlar ayarlar = Ayarlar.Yukle(Application.StartupPath);
            _servis = new ChatServisi(ayarlar.OllamaAdresi, ayarlar.Model);

            // Hazır bot rolleri (sistem talimatları). Varsayılan: ders asistanı.
            cmbRol.Items.AddRange(BotRolu.HazirRoller.Cast<object>().ToArray());
            cmbRol.SelectedIndex = 1;

            numSicaklik.Value = (decimal)_servis.Sicaklik;
            lblAdres.Text = "Sunucu: " + _servis.Adres;

            SohbetiYenidenCiz();
            ArayuzuGuncelle(false);
            txtMesaj.Select();

            if (ayarlar.UyariMesaji != null)
                DurumGoster(ayarlar.UyariMesaji, Color.DarkOrange);

            await ModelleriYenileAsync(ayarlar.Model);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _iptalKaynagi?.Cancel();
            _servis?.Dispose();
        }

        // ------------------------------------------------------------------
        // Model listesi
        // ------------------------------------------------------------------

        /// <summary>
        /// Ollama'dan yüklü modelleri alıp listeyi doldurur. Ollama kapalıysa uygulama kapanmaz,
        /// yalnızca durum şeridinde uyarı gösterilir.
        /// </summary>
        private async System.Threading.Tasks.Task ModelleriYenileAsync(string secilecekModel)
        {
            btnModelYenile.Enabled = false;
            DurumGoster("Ollama'ya bağlanılıyor, modeller alınıyor...", Color.SteelBlue);
            try
            {
                List<string> modeller = await _servis.ModelleriGetirAsync();

                cmbModel.Items.Clear();
                cmbModel.Items.AddRange(modeller.Cast<object>().ToArray());

                if (modeller.Count == 0)
                {
                    cmbModel.Text = secilecekModel;
                    DurumGoster($"Ollama çalışıyor ama hiç model yüklü değil. Komut satırında: ollama pull {ChatServisi.VarsayilanModel}",
                                Color.DarkOrange);
                    return;
                }

                // İstenen model varsa onu, yoksa listedeki ilk modeli seç.
                string secilen = modeller.FirstOrDefault(m => m == secilecekModel)
                                 ?? modeller.FirstOrDefault(m => m.StartsWith(secilecekModel + ":"))
                                 ?? modeller[0];
                cmbModel.SelectedItem = secilen;
                DurumGoster($"Hazır — Ollama bağlı, {modeller.Count} model yüklü. Mesajını yazıp Enter'a bas.", Color.SeaGreen);
            }
            catch (ChatHatasi ex)
            {
                if (cmbModel.Items.Count == 0)
                    cmbModel.Text = secilecekModel;
                DurumGoster(ex.Tur == HataTuru.Baglanti
                    ? "Ollama'ya ulaşılamadı. Ollama'yı başlatıp ↻ butonuna basın."
                    : ex.Baslik + ": " + ex.Message, RenkHata);
            }
            finally
            {
                btnModelYenile.Enabled = _iptalKaynagi == null;
            }
        }

        private async void btnModelYenile_Click(object sender, EventArgs e)
        {
            await ModelleriYenileAsync(cmbModel.Text.Trim());
        }

        // ------------------------------------------------------------------
        // Mesaj gönderme
        // ------------------------------------------------------------------

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter: gönder, Shift+Enter: yeni satır.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (btnGonder.Enabled)
                    btnGonder.PerformClick();
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();
            if (mesaj.Length == 0)
            {
                DurumGoster("Önce bir mesaj yazın.", Color.DarkOrange);
                txtMesaj.Select();
                return;
            }

            // "/" ile başlayan mesajlar bota gitmez, uygulamanın komutudur.
            if (mesaj.StartsWith("/") && KomutuIsle(mesaj))
            {
                txtMesaj.Clear();
                return;
            }

            // Arayüzdeki seçimler servise aktarılır.
            _servis.Model = cmbModel.Text.Trim();
            _servis.SistemTalimati = txtSistemTalimati.Text;
            _servis.Sicaklik = (double)numSicaklik.Value;

            txtMesaj.Clear();
            MesajiYaz(new ChatMesaji(ChatMesaji.RolKullanici, mesaj));
            BotBasligiYaz();

            // Progress<T> arayüz iş parçacığında oluşturulduğu için, servis her parça bildirdiğinde
            // bu metot yine arayüz iş parçacığında çalışır; Invoke gerekmez.
            var parcaGeldi = new Progress<string>(parca => Yaz(parca, RenkBot, false));

            _iptalKaynagi = new CancellationTokenSource();
            ArayuzuGuncelle(true);
            DurumGoster($"{_servis.Model} düşünüyor... (ilk mesajda model belleğe yüklendiği için biraz sürebilir)", Color.SteelBlue);

            try
            {
                await _servis.GonderAsync(mesaj, parcaGeldi, _iptalKaynagi.Token);

                Yaz(Environment.NewLine + Environment.NewLine, RenkBot, false);
                string sure = _servis.SonCevapSuresi.TotalSeconds.ToString("0.0");
                DurumGoster($"Cevap geldi — {sure} sn, {_servis.SonTokenSayisi} token.", Color.SeaGreen);
            }
            catch (OperationCanceledException)
            {
                // Yarım cevap gösterilmez; mesaj kutuya geri konur, istenirse tekrar gönderilir.
                SohbetiYenidenCiz();
                txtMesaj.Text = mesaj;
                DurumGoster("Durduruldu. Mesajın kutuya geri kondu.", Color.DarkOrange);
            }
            catch (ChatHatasi ex)
            {
                // Servis başarısız mesajı geçmişten çıkardı; ekran da geçmişe göre yeniden çizilir.
                SohbetiYenidenCiz();
                Yaz("⚠ Mesaj gönderilemedi — " + ex.Baslik + Environment.NewLine + Environment.NewLine, RenkHata, true);
                txtMesaj.Text = mesaj;
                DurumGoster(ex.Baslik + ": " + IlkSatir(ex.Message), RenkHata);
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK,
                    ex.Tur == HataTuru.Girdi ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            finally
            {
                _iptalKaynagi.Dispose();
                _iptalKaynagi = null;
                ArayuzuGuncelle(false);
                txtMesaj.Select();
                txtMesaj.SelectionStart = txtMesaj.TextLength;
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            _iptalKaynagi?.Cancel();
        }

        /// <summary>"/temizle", "/yardim" gibi komutları işler. Komut tanınmazsa false döner.</summary>
        private bool KomutuIsle(string komut)
        {
            switch (komut.ToLowerInvariant())
            {
                case "/temizle":
                case "/yeni":
                    GecmisiTemizle(false);
                    return true;
                case "/kaydet":
                    btnKaydet.PerformClick();
                    return true;
                case "/yardim":
                case "/yardım":
                    Yaz("Komutlar: /temizle (geçmişi siler), /kaydet (sohbeti kaydeder), /yardim (bu liste)" +
                        Environment.NewLine + Environment.NewLine, RenkSistem, false);
                    return true;
                default:
                    return false; // Tanınmayan komut normal mesaj olarak bota gider.
            }
        }

        // ------------------------------------------------------------------
        // Geçmiş: temizleme, kaydetme, açma
        // ------------------------------------------------------------------

        private void btnTemizle_Click(object sender, EventArgs e) => GecmisiTemizle(true);

        private void GecmisiTemizle(bool sor)
        {
            if (_servis.Gecmis.Count == 0)
            {
                DurumGoster("Geçmiş zaten boş.", Color.Gray);
                return;
            }
            if (sor && MessageBox.Show(this, "Konuşma geçmişi silinsin mi? Bot önceki mesajları unutacak.",
                    "Yeni sohbet", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _servis.GecmisiTemizle();
            SohbetiYenidenCiz();
            DurumGoster("Geçmiş temizlendi. Bot önceki mesajları artık hatırlamıyor.", Color.Gray);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (_servis.Gecmis.Count == 0)
            {
                DurumGoster("Kaydedilecek mesaj yok.", Color.DarkOrange);
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Sohbeti kaydet";
                dlg.Filter = "Sohbet dosyası (*.json)|*.json|Metin dosyası (*.txt)|*.txt";
                dlg.FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    SohbetKaydi kayit = KayitOlustur();
                    if (Path.GetExtension(dlg.FileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                        SohbetDosyasi.MetinOlarakKaydet(dlg.FileName, kayit);
                    else
                        SohbetDosyasi.JsonKaydet(dlg.FileName, kayit);
                    DurumGoster("Kaydedildi: " + dlg.FileName, Color.SeaGreen);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya kaydedilemedi:\n\n" + ex.Message, "Kayıt hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAc_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Kayıtlı sohbeti aç";
                dlg.Filter = "Sohbet dosyası (*.json)|*.json";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    SohbetKaydi kayit = SohbetDosyasi.JsonOku(dlg.FileName);
                    _servis.GecmisiYukle(kayit.Mesajlar);
                    if (!string.IsNullOrWhiteSpace(kayit.SistemTalimati))
                    {
                        BotRolu rol = BotRolu.HazirRoller.FirstOrDefault(r => r.Talimat == kayit.SistemTalimati);
                        cmbRol.SelectedItem = rol ?? BotRolu.HazirRoller.Last();
                        txtSistemTalimati.Text = kayit.SistemTalimati;
                    }
                    if (!string.IsNullOrWhiteSpace(kayit.Model) && cmbModel.Items.Contains(kayit.Model))
                        cmbModel.SelectedItem = kayit.Model;

                    SohbetiYenidenCiz();
                    DurumGoster($"Sohbet açıldı ({_servis.Gecmis.Count} mesaj). Bot kaldığı yerden devam edebilir.", Color.SeaGreen);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya açılamadı:\n\n" + ex.Message, "Dosya hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private SohbetKaydi KayitOlustur() => new SohbetKaydi
        {
            Model = cmbModel.Text.Trim(),
            SistemTalimati = txtSistemTalimati.Text.Trim(),
            Mesajlar = _servis.Gecmis.ToList()
        };

        // ------------------------------------------------------------------
        // Bot rolü
        // ------------------------------------------------------------------

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRol.SelectedItem is BotRolu rol)
            {
                // "Özel" seçilince kutudaki metin korunur, kullanıcı kendisi yazar.
                if (rol.Talimat.Length > 0)
                    txtSistemTalimati.Text = rol.Talimat;
                txtSistemTalimati.ReadOnly = false;
            }
        }

        private void txtSistemTalimati_TextChanged(object sender, EventArgs e)
        {
            // Kullanıcı hazır talimatı değiştirirse rol "Özel" olarak görünsün.
            if (cmbRol.SelectedItem is BotRolu rol && rol.Talimat.Length > 0 && rol.Talimat != txtSistemTalimati.Text)
            {
                cmbRol.SelectedIndexChanged -= cmbRol_SelectedIndexChanged;
                cmbRol.SelectedItem = BotRolu.HazirRoller.Last();
                cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            }
        }

        // ------------------------------------------------------------------
        // Ekrana yazma yardımcıları
        // ------------------------------------------------------------------

        /// <summary>Sohbet kutusunu servisteki geçmişe göre baştan çizer.</summary>
        private void SohbetiYenidenCiz()
        {
            rtbSohbet.Clear();
            if (_servis == null || _servis.Gecmis.Count == 0)
            {
                Yaz("Merhaba! Bir mesaj yazıp Enter'a basarak sohbete başlayabilirsin." + Environment.NewLine +
                    "Bot önceki mesajlarını hatırlar. Komutlar için /yardim yaz." +
                    Environment.NewLine + Environment.NewLine, RenkSistem, false);
            }
            else
            {
                foreach (ChatMesaji m in _servis.Gecmis)
                    MesajiYaz(m);
            }
            BaglamBilgisiniGuncelle();
        }

        private void MesajiYaz(ChatMesaji m)
        {
            bool kullanici = m.Rol == ChatMesaji.RolKullanici;
            Color renk = kullanici ? RenkKullanici : RenkBot;
            Yaz(m.KonusmaciAdi + "  ", renk, true);
            Yaz(m.Zaman == default ? "" : m.Zaman.ToString("HH:mm"), RenkSistem, false);
            Yaz(Environment.NewLine + m.Icerik + Environment.NewLine + Environment.NewLine, kullanici ? Color.Black : renk, false);
        }

        private void BotBasligiYaz()
        {
            Yaz("Bot  ", RenkBot, true);
            Yaz(DateTime.Now.ToString("HH:mm") + Environment.NewLine, RenkSistem, false);
        }

        private void Yaz(string metin, Color renk, bool kalin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, kalin ? FontStyle.Bold : FontStyle.Regular);
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret();
        }

        private void BaglamBilgisiniGuncelle()
        {
            int adet = _servis?.Gecmis.Count ?? 0;
            int gonderilen = Math.Min(adet, ChatServisi.AzamiBaglamMesaji);
            lblBaglam.Text = adet == 0
                ? "Geçmiş boş"
                : $"Geçmişte {adet} mesaj (bota son {gonderilen} tanesi gönderilir)";
        }

        private void ArayuzuGuncelle(bool gonderiliyor)
        {
            btnGonder.Enabled = !gonderiliyor;
            btnDurdur.Enabled = gonderiliyor;
            btnTemizle.Enabled = !gonderiliyor;
            btnKaydet.Enabled = !gonderiliyor;
            btnAc.Enabled = !gonderiliyor;
            btnModelYenile.Enabled = !gonderiliyor;
            cmbModel.Enabled = !gonderiliyor;
            cmbRol.Enabled = !gonderiliyor;
            txtSistemTalimati.Enabled = !gonderiliyor;
            numSicaklik.Enabled = !gonderiliyor;
            prgBekleme.Visible = gonderiliyor;
            if (!gonderiliyor)
                BaglamBilgisiniGuncelle();
        }

        private void DurumGoster(string metin, Color renk)
        {
            lblDurum.Text = "  " + metin;
            lblDurum.BackColor = renk;
        }

        private static string IlkSatir(string metin)
        {
            int i = metin.IndexOf('\n');
            return i < 0 ? metin : metin.Substring(0, i).Trim();
        }
    }
}
