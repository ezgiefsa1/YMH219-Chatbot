using System;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    /// <summary>
    /// Sohbetteki tek bir mesaj. Ollama'nın beklediği biçimle aynıdır:
    /// { "role": "user", "content": "Merhaba" }
    /// role: "system" (bota verilen talimat), "user" (kullanıcı), "assistant" (bot).
    /// </summary>
    public class ChatMesaji
    {
        public const string RolSistem = "system";
        public const string RolKullanici = "user";
        public const string RolBot = "assistant";

        [JsonPropertyName("role")]
        public string Rol { get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }

        /// <summary>Mesajın yazıldığı zaman. Servise gönderilmez, yalnızca sohbet dosyasında saklanır.</summary>
        [JsonPropertyName("zaman")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime Zaman { get; set; }

        /// <summary>JSON'dan okurken (deserialize) gereken boş yapıcı.</summary>
        public ChatMesaji() { }

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }

        /// <summary>Ekranda ve .txt dosyasında görünen konuşmacı adı.</summary>
        [JsonIgnore]
        public string KonusmaciAdi
        {
            get
            {
                switch (Rol)
                {
                    case RolKullanici: return "Sen";
                    case RolBot: return "Bot";
                    default: return "Sistem";
                }
            }
        }

        public override string ToString() => $"{KonusmaciAdi}: {Icerik}";
    }
}
