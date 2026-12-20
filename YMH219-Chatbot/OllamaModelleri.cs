using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    // Ollama'nın JSON istek/cevap biçimlerinin C# karşılıkları.
    // Belge: https://github.com/ollama/ollama/blob/main/docs/api.md

    /// <summary>POST /api/chat isteğinin gövdesi.</summary>
    public class OllamaChatIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        /// <summary>Konuşma geçmişinin tamamı. Bot bağlamı bu liste sayesinde hatırlar.</summary>
        [JsonPropertyName("messages")]
        public List<OllamaMesaj> Mesajlar { get; set; } = new List<OllamaMesaj>();

        /// <summary>true: cevap kelime kelime (parça parça) gelir, ekranda yazılıyormuş gibi görünür.</summary>
        [JsonPropertyName("stream")]
        public bool AkisVar { get; set; } = true;

        [JsonPropertyName("options")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public OllamaSecenekleri Secenekler { get; set; }
    }

    /// <summary>Servise giden/gelen tek mesaj (yalnızca role ve content).</summary>
    public class OllamaMesaj
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }
    }

    public class OllamaSecenekleri
    {
        /// <summary>0'a yakın: daha tutarlı, 1'e yakın: daha yaratıcı cevaplar.</summary>
        [JsonPropertyName("temperature")]
        public double Sicaklik { get; set; }
    }

    /// <summary>
    /// /api/chat cevabının bir satırı. Akış açıkken her satır ayrı bir JSON nesnesidir:
    /// {"message":{"role":"assistant","content":"Mer"},"done":false}
    /// Son satırda done=true olur ve süre/token bilgileri gelir. Hata olursa "error" alanı dolar.
    /// </summary>
    public class OllamaChatParcasi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("message")]
        public OllamaMesaj Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Bitti { get; set; }

        [JsonPropertyName("error")]
        public string Hata { get; set; }

        /// <summary>Botun ürettiği token sayısı (yalnızca son satırda).</summary>
        [JsonPropertyName("eval_count")]
        public int? UretilenToken { get; set; }

        /// <summary>Toplam süre, nanosaniye (yalnızca son satırda).</summary>
        [JsonPropertyName("total_duration")]
        public long? ToplamSureNs { get; set; }
    }

    /// <summary>GET /api/tags cevabı: bilgisayarda yüklü modeller.</summary>
    public class OllamaModelListesi
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi> Modeller { get; set; } = new List<OllamaModelBilgisi>();
    }

    public class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string Ad { get; set; }

        [JsonPropertyName("size")]
        public long Boyut { get; set; }
    }

    /// <summary>Hata cevaplarının gövdesi: {"error":"model 'x' not found"}</summary>
    public class OllamaHataCevabi
    {
        [JsonPropertyName("error")]
        public string Hata { get; set; }
    }
}
