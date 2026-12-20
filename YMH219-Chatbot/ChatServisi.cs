using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    /// <summary>
    /// Sohbet mantığının kapsüllendiği servis sınıfı. Form yalnızca GonderAsync, GecmisiTemizle ve
    /// ModelleriGetirAsync'i çağırır; HTTP isteği, JSON hazırlama/çözümleme ve konuşma geçmişi bu sınıfın
    /// içinde saklıdır (kapsülleme).
    /// Model bilgisayarda yerel çalışan Ollama üzerinden hizmet verir (ücretsiz, API anahtarı gerekmez).
    /// </summary>
    public class ChatServisi : IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const string VarsayilanModel = "gemma3:1b";

        /// <summary>
        /// Modelin cevabı bu süre içinde bitmezse istek iptal edilir. İlk mesajda model belleğe
        /// yüklendiği için cevap gecikebilir; bu yüzden süre uzun tutuldu.
        /// </summary>
        public static readonly TimeSpan ZamanAsimi = TimeSpan.FromMinutes(3);

        /// <summary>
        /// Servise gönderilen en fazla mesaj sayısı (sistem talimatı hariç). Geçmiş uzadıkça en eski
        /// mesajlar gönderilmez; çok uzun geçmiş hem yavaşlatır hem de modelin bağlam sınırını aşar.
        /// </summary>
        public const int AzamiBaglamMesaji = 30;

        // HttpClient her istekte yeniden oluşturulmaz; tek bir nesne uygulama boyunca kullanılır.
        private readonly HttpClient _http;

        // Konuşma geçmişi (bağlam). Dışarıya yalnızca okunur olarak verilir.
        private readonly List<ChatMesaji> _gecmis = new List<ChatMesaji>();

        public ChatServisi(string adres = VarsayilanAdres, string model = VarsayilanModel)
        {
            Adres = (string.IsNullOrWhiteSpace(adres) ? VarsayilanAdres : adres.Trim()).TrimEnd('/');
            Model = model;
            // Süreyi kendimiz (CancellationToken ile) yönettiğimiz için HttpClient'ın kendi süresi kapatıldı.
            _http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Chatbot/1.0");
        }

        /// <summary>Ollama'nın adresi (ör. http://localhost:11434).</summary>
        public string Adres { get; }

        /// <summary>Kullanılacak model (ör. gemma3:1b). Arayüzdeki listeden değiştirilebilir.</summary>
        public string Model { get; set; }

        /// <summary>Bota verilen rol/talimat. Her istekte geçmişin en başına "system" mesajı olarak eklenir.</summary>
        public string SistemTalimati { get; set; } = "";

        /// <summary>0 ile 1 arası. Düşük değer daha tutarlı, yüksek değer daha yaratıcı cevap verir.</summary>
        public double Sicaklik { get; set; } = 0.7;

        /// <summary>Konuşma geçmişi (sistem talimatı hariç, kullanıcı ve bot mesajları sırayla).</summary>
        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis;

        /// <summary>Son cevabın üretim süresi ve token sayısı (bilgi amaçlı).</summary>
        public TimeSpan SonCevapSuresi { get; private set; }
        public int SonTokenSayisi { get; private set; }

        public void GecmisiTemizle() => _gecmis.Clear();

        /// <summary>Kayıtlı bir sohbeti geri yüklerken kullanılır.</summary>
        public void GecmisiYukle(IEnumerable<ChatMesaji> mesajlar)
        {
            _gecmis.Clear();
            _gecmis.AddRange(mesajlar.Where(m => m != null && !string.IsNullOrEmpty(m.Icerik) &&
                                                 (m.Rol == ChatMesaji.RolKullanici || m.Rol == ChatMesaji.RolBot)));
        }

        /// <summary>
        /// Kullanıcının mesajını geçmişe ekler, geçmişin tamamını Ollama'ya gönderir ve cevabı döndürür.
        /// Cevap parça parça geldikçe "parcaGeldi" ile forma bildirilir (ekranda yazılıyormuş gibi görünür).
        /// "await" beklerken arayüz iş parçacığı serbest kalır, bu yüzden pencere donmaz.
        /// </summary>
        /// <exception cref="ChatHatasi">Girdi, bağlantı, model, servis veya JSON hatası olduğunda.</exception>
        /// <exception cref="OperationCanceledException">Kullanıcı Durdur'a bastığında.</exception>
        public async Task<string> GonderAsync(string mesaj, IProgress<string> parcaGeldi, CancellationToken iptal)
        {
            if (string.IsNullOrWhiteSpace(mesaj))
                throw new ChatHatasi(HataTuru.Girdi, "Göndermek için bir mesaj yazın.");
            if (string.IsNullOrWhiteSpace(Model))
                throw new ChatHatasi(HataTuru.Girdi, "Sağdaki listeden bir model seçin.");

            var kullaniciMesaji = new ChatMesaji(ChatMesaji.RolKullanici, mesaj.Trim());
            _gecmis.Add(kullaniciMesaji);

            var cevap = new StringBuilder();
            try
            {
                await IstegiGonderAsync(IstekOlustur(), cevap, parcaGeldi, iptal);
            }
            catch
            {
                // İstek başarısız olduysa (veya iptal edildiyse) kullanıcının mesajı geçmişten çıkarılır;
                // böylece geçmişte cevapsız bir soru kalmaz ve kullanıcı aynı mesajı tekrar gönderebilir.
                _gecmis.Remove(kullaniciMesaji);
                throw;
            }

            string metin = cevap.ToString().Trim();
            if (metin.Length == 0)
            {
                _gecmis.Remove(kullaniciMesaji);
                throw new ChatHatasi(HataTuru.Cevap, "Model boş bir cevap döndürdü. Tekrar deneyin veya başka bir model seçin.");
            }

            _gecmis.Add(new ChatMesaji(ChatMesaji.RolBot, metin));
            return metin;
        }

        /// <summary>
        /// Servise gidecek JSON gövdesini hazırlar: [sistem talimatı] + son AzamiBaglamMesaji mesaj.
        /// </summary>
        internal OllamaChatIstegi IstekOlustur()
        {
            var istek = new OllamaChatIstegi
            {
                Model = Model,
                AkisVar = true,
                Secenekler = new OllamaSecenekleri { Sicaklik = Sicaklik }
            };

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                istek.Mesajlar.Add(new OllamaMesaj { Rol = ChatMesaji.RolSistem, Icerik = SistemTalimati.Trim() });

            foreach (ChatMesaji m in _gecmis.Skip(Math.Max(0, _gecmis.Count - AzamiBaglamMesaji)))
                istek.Mesajlar.Add(new OllamaMesaj { Rol = m.Rol, Icerik = m.Icerik });

            return istek;
        }

        private async Task IstegiGonderAsync(OllamaChatIstegi istek, StringBuilder cevap,
                                            IProgress<string> parcaGeldi, CancellationToken kullaniciIptali)
        {
            // Kullanıcının Durdur butonu ile zaman aşımı tek bir token'da birleştirilir.
            using (var sureli = CancellationTokenSource.CreateLinkedTokenSource(kullaniciIptali))
            {
                sureli.CancelAfter(ZamanAsimi);
                CancellationToken iptal = sureli.Token;

                string json = JsonSerializer.Serialize(istek);
                var baslangic = DateTime.Now;

                try
                {
                    using (var icerik = new StringContent(json, Encoding.UTF8, "application/json"))
                    using (var talep = new HttpRequestMessage(HttpMethod.Post, Adres + "/api/chat") { Content = icerik })
                    // ResponseHeadersRead: cevabın tamamını beklemeden, ilk satır gelir gelmez okumaya başla.
                    using (HttpResponseMessage yanit = await _http.SendAsync(talep, HttpCompletionOption.ResponseHeadersRead, iptal))
                    {
                        if (!yanit.IsSuccessStatusCode)
                        {
                            string govde = await yanit.Content.ReadAsStringAsync(iptal);
                            throw HttpHatasiniCevir(yanit.StatusCode, govde);
                        }

                        using (Stream akis = await yanit.Content.ReadAsStreamAsync(iptal))
                        using (var okuyucu = new StreamReader(akis, Encoding.UTF8))
                        {
                            string satir;
                            while ((satir = await okuyucu.ReadLineAsync(iptal)) != null)
                            {
                                if (string.IsNullOrWhiteSpace(satir))
                                    continue;

                                OllamaChatParcasi parca = ParcayiCoz(satir);
                                string yeniMetin = parca.Mesaj?.Icerik;
                                if (!string.IsNullOrEmpty(yeniMetin))
                                {
                                    cevap.Append(yeniMetin);
                                    parcaGeldi?.Report(yeniMetin);
                                }

                                if (parca.Bitti)
                                {
                                    SonTokenSayisi = parca.UretilenToken ?? 0;
                                    SonCevapSuresi = parca.ToplamSureNs.HasValue
                                        ? TimeSpan.FromTicks(parca.ToplamSureNs.Value / 100)
                                        : DateTime.Now - baslangic;
                                    return;
                                }
                            }
                        }
                    }
                }
                catch (OperationCanceledException) when (kullaniciIptali.IsCancellationRequested)
                {
                    throw; // Kullanıcı Durdur'a bastı: form bunu ayrıca yakalar.
                }
                catch (OperationCanceledException ex)
                {
                    throw new ChatHatasi(HataTuru.ZamanAsimi,
                        $"Model {ZamanAsimi.TotalMinutes:0} dakika içinde cevabı bitiremedi.\n\n" +
                        "Bilgisayar yavaş olabilir; daha küçük bir model seçin veya daha kısa bir soru sorun.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new ChatHatasi(HataTuru.Baglanti, BaglantiMesaji(ex), ex);
                }
                catch (IOException ex)
                {
                    // Cevap gelirken Ollama kapatılırsa bağlantı yarıda kopar.
                    throw new ChatHatasi(HataTuru.Baglanti, "Cevap gelirken Ollama ile bağlantı koptu.\n\nAyrıntı: " + ex.Message, ex);
                }

                // Akış "done": true satırı gelmeden bitti.
                if (cevap.Length == 0)
                    throw new ChatHatasi(HataTuru.Cevap, "Servisten cevap gelmedi (bağlantı erken kapandı).");
            }
        }

        /// <summary>Akıştaki tek bir JSON satırını çözer. Satırda "error" varsa ChatHatasi fırlatır.</summary>
        internal OllamaChatParcasi ParcayiCoz(string satir)
        {
            OllamaChatParcasi parca;
            try
            {
                parca = JsonSerializer.Deserialize<OllamaChatParcasi>(satir);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi(HataTuru.Cevap, "Servisten gelen cevap okunamadı (JSON biçimi beklenenden farklı).", ex);
            }

            if (parca == null)
                throw new ChatHatasi(HataTuru.Cevap, "Servisten boş bir cevap satırı geldi.");
            if (!string.IsNullOrEmpty(parca.Hata))
                throw new ChatHatasi(HataTuru.Servis, "Model cevap üretirken hata verdi:\n\n" + parca.Hata);
            return parca;
        }

        /// <summary>HTTP hata kodunu ve Ollama'nın {"error": "..."} mesajını anlaşılır bir hataya çevirir.</summary>
        private ChatHatasi HttpHatasiniCevir(HttpStatusCode kod, string govde)
        {
            string ayrinti = govde;
            try
            {
                ayrinti = JsonSerializer.Deserialize<OllamaHataCevabi>(govde)?.Hata ?? govde;
            }
            catch (JsonException) { /* Gövde JSON değilse olduğu gibi gösterilir. */ }

            if (kod == HttpStatusCode.NotFound)
                return new ChatHatasi(HataTuru.ModelYok,
                    $"\"{Model}\" modeli bu bilgisayarda yüklü değil.\n\n" +
                    $"Yüklemek için komut satırında şunu çalıştırın:\n    ollama pull {Model}\n\n" +
                    "veya sağdaki listeden yüklü bir model seçin.");

            return new ChatHatasi(HataTuru.Servis, $"Servis hata kodu döndürdü: HTTP {(int)kod} ({kod}).\n\nAyrıntı: {ayrinti}");
        }

        private string BaglantiMesaji(HttpRequestException ex) =>
            $"Ollama'ya ulaşılamadı ({Adres}).\n\n" +
            "Ollama kurulu ve açık olmalı: Başlat menüsünden \"Ollama\"yı çalıştırın " +
            "(sağ alttaki simge alanında lama simgesi görünür), sonra tekrar deneyin.\n\nAyrıntı: " + ex.Message;

        /// <summary>
        /// Ollama'da yüklü modellerin adlarını getirir (GET /api/tags). Arayüzdeki model listesi bununla dolar.
        /// Ollama'nın çalışıp çalışmadığını kontrol etmek için de kullanılır.
        /// </summary>
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default)
        {
            using (var sureli = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            {
                sureli.CancelAfter(TimeSpan.FromSeconds(5));
                string json;
                try
                {
                    using (HttpResponseMessage yanit = await _http.GetAsync(Adres + "/api/tags", sureli.Token))
                    {
                        json = await yanit.Content.ReadAsStringAsync(sureli.Token);
                        if (!yanit.IsSuccessStatusCode)
                            throw new ChatHatasi(HataTuru.Servis, $"Model listesi alınamadı: HTTP {(int)yanit.StatusCode}.");
                    }
                }
                catch (OperationCanceledException) when (iptal.IsCancellationRequested)
                {
                    throw;
                }
                catch (OperationCanceledException ex)
                {
                    throw new ChatHatasi(HataTuru.ZamanAsimi, $"Ollama ({Adres}) 5 saniye içinde cevap vermedi.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new ChatHatasi(HataTuru.Baglanti, BaglantiMesaji(ex), ex);
                }

                try
                {
                    OllamaModelListesi liste = JsonSerializer.Deserialize<OllamaModelListesi>(json);
                    return (liste?.Modeller ?? new List<OllamaModelBilgisi>())
                        .Where(m => !string.IsNullOrWhiteSpace(m.Ad))
                        .Select(m => m.Ad)
                        .OrderBy(ad => ad)
                        .ToList();
                }
                catch (JsonException ex)
                {
                    throw new ChatHatasi(HataTuru.Cevap, "Model listesi okunamadı (JSON biçimi beklenenden farklı).", ex);
                }
            }
        }

        public void Dispose() => _http.Dispose();
    }
}
