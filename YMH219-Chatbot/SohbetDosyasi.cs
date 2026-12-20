using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    /// <summary>Diske kaydedilen bir sohbetin içeriği (JSON olarak).</summary>
    public class SohbetKaydi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("sistemTalimati")]
        public string SistemTalimati { get; set; }

        [JsonPropertyName("kayitZamani")]
        public DateTime KayitZamani { get; set; }

        [JsonPropertyName("mesajlar")]
        public List<ChatMesaji> Mesajlar { get; set; } = new List<ChatMesaji>();
    }

    /// <summary>
    /// Sohbet geçmişini dosyaya kaydeder ve dosyadan okur (isteğe bağlı geliştirme).
    /// .json: uygulamada tekrar açılabilir, bot kaldığı yerden devam eder.
    /// .txt : yalnızca okumak için düz metin.
    /// </summary>
    public static class SohbetDosyasi
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Türkçe harfler \u00FC gibi kaçış kodu yerine olduğu gibi yazılsın.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static void JsonKaydet(string yol, SohbetKaydi kayit)
        {
            kayit.KayitZamani = DateTime.Now;
            File.WriteAllText(yol, JsonSerializer.Serialize(kayit, JsonAyarlari), new UTF8Encoding(false));
        }

        /// <exception cref="InvalidDataException">Dosya bir sohbet kaydı değilse.</exception>
        public static SohbetKaydi JsonOku(string yol)
        {
            SohbetKaydi kayit;
            try
            {
                kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(yol, Encoding.UTF8));
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil (JSON okunamadı).", ex);
            }

            if (kayit?.Mesajlar == null)
                throw new InvalidDataException("Dosyada sohbet mesajı bulunamadı.");
            return kayit;
        }

        public static void MetinOlarakKaydet(string yol, SohbetKaydi kayit)
        {
            var sb = new StringBuilder();
            sb.AppendLine("YMH219-Chatbot sohbet kaydı");
            sb.AppendLine("Tarih : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine("Model : " + kayit.Model);
            if (!string.IsNullOrWhiteSpace(kayit.SistemTalimati))
                sb.AppendLine("Rol   : " + kayit.SistemTalimati);
            sb.AppendLine(new string('-', 60));

            foreach (ChatMesaji m in kayit.Mesajlar)
            {
                string zaman = m.Zaman == default ? "" : $" ({m.Zaman:HH:mm})";
                sb.AppendLine($"{m.KonusmaciAdi}{zaman}:");
                sb.AppendLine(m.Icerik);
                sb.AppendLine();
            }
            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
