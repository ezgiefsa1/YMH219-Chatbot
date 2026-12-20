using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    /// <summary>
    /// İsteğe bağlı ayar dosyası (ayarlar.json). Dosya yoksa varsayılanlar kullanılır.
    /// Ollama başka bir bilgisayarda/portta çalışıyorsa adresi buradan değiştirilir.
    /// ayarlar.json .gitignore'dadır; ileride bulut API'ye geçilirse anahtar da buraya yazılır, depoya yüklenmez.
    /// </summary>
    public class Ayarlar
    {
        public const string DosyaAdi = "ayarlar.json";

        [JsonPropertyName("ollamaAdresi")]
        public string OllamaAdresi { get; set; } = ChatServisi.VarsayilanAdres;

        [JsonPropertyName("model")]
        public string Model { get; set; } = ChatServisi.VarsayilanModel;

        /// <summary>Dosya okunamadıysa kullanıcıya gösterilecek uyarı; sorun yoksa null.</summary>
        [JsonIgnore]
        public string UyariMesaji { get; private set; }

        public static Ayarlar Yukle(string klasor)
        {
            string yol = Path.Combine(klasor, DosyaAdi);
            if (!File.Exists(yol))
                return new Ayarlar();

            try
            {
                Ayarlar a = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol)) ?? new Ayarlar();
                if (string.IsNullOrWhiteSpace(a.OllamaAdresi)) a.OllamaAdresi = ChatServisi.VarsayilanAdres;
                if (string.IsNullOrWhiteSpace(a.Model)) a.Model = ChatServisi.VarsayilanModel;
                return a;
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
            {
                return new Ayarlar { UyariMesaji = "ayarlar.json okunamadı, varsayılan ayarlar kullanılıyor: " + ex.Message };
            }
        }
    }
}
