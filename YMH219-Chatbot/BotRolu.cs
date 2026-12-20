namespace YMH219_Chatbot
{
    /// <summary>
    /// Bota verilebilecek hazır roller (sistem talimatları). Seçilen rolün Talimat metni
    /// her istekte "system" mesajı olarak gönderilir ve botun nasıl davranacağını belirler.
    /// </summary>
    public class BotRolu
    {
        public string Ad { get; }
        public string Talimat { get; }

        public BotRolu(string ad, string talimat)
        {
            Ad = ad;
            Talimat = talimat;
        }

        // ComboBox'ta rolün adı görünsün diye ToString override edildi.
        public override string ToString() => Ad;

        public static readonly BotRolu[] HazirRoller =
        {
            new BotRolu("Genel asistan",
                "Sen yardımsever bir asistansın. Kullanıcıya her zaman Türkçe, kısa ve anlaşılır cevaplar ver."),
            new BotRolu("Ders asistanı (C# / NTP)",
                "Sen üniversitede Nesne Tabanlı Programlama (C#) dersinin asistanısın. Öğrencinin sorularını Türkçe, " +
                "adım adım ve kısa C# kod örnekleriyle açıkla. Sınıf, nesne, kalıtım, kapsülleme, çok biçimlilik gibi " +
                "kavramları basit örneklerle anlat. Ödevi öğrencinin yerine yazma; yol göster."),
            new BotRolu("İngilizce pratik arkadaşı",
                "You are a friendly English conversation partner. Reply in simple English. If the user makes a grammar " +
                "mistake, first show the corrected sentence briefly, then continue the conversation."),
            new BotRolu("Kısa ve öz",
                "Cevaplarını Türkçe ve en fazla üç cümle olacak şekilde ver."),
            new BotRolu("Özel (kendin yaz)", "")
        };
    }
}
