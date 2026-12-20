using System;

namespace YMH219_Chatbot
{
    /// <summary>Hatanın türü: arayüz buna göre başlık ve renk seçer.</summary>
    public enum HataTuru
    {
        /// <summary>Kullanıcının girdisi hatalı (boş mesaj, model seçilmemiş).</summary>
        Girdi,
        /// <summary>Ollama çalışmıyor veya adrese bağlanılamadı.</summary>
        Baglanti,
        /// <summary>Model belirlenen sürede cevap vermedi.</summary>
        ZamanAsimi,
        /// <summary>Seçilen model bilgisayarda yüklü değil.</summary>
        ModelYok,
        /// <summary>Servis HTTP hata kodu veya hata mesajı döndürdü.</summary>
        Servis,
        /// <summary>Servisin cevabı beklenen JSON biçiminde değil.</summary>
        Cevap
    }

    /// <summary>
    /// Sohbet sırasında oluşan tüm hatalar bu sınıfa çevrilir. Böylece form HttpRequestException,
    /// JsonException gibi teknik hataları tek tek bilmek zorunda kalmaz; Message her zaman
    /// kullanıcıya gösterilebilecek Türkçe bir açıklamadır. Asıl teknik hata InnerException'da saklanır.
    /// </summary>
    public class ChatHatasi : Exception
    {
        public HataTuru Tur { get; }

        public ChatHatasi(HataTuru tur, string mesaj, Exception icHata = null)
            : base(mesaj, icHata)
        {
            Tur = tur;
        }

        /// <summary>Mesaj kutusunun başlığı.</summary>
        public string Baslik
        {
            get
            {
                switch (Tur)
                {
                    case HataTuru.Girdi: return "Eksik giriş";
                    case HataTuru.Baglanti: return "Bağlantı hatası";
                    case HataTuru.ZamanAsimi: return "Zaman aşımı";
                    case HataTuru.ModelYok: return "Model bulunamadı";
                    case HataTuru.Servis: return "Servis hatası";
                    default: return "Beklenmeyen cevap";
                }
            }
        }
    }
}
