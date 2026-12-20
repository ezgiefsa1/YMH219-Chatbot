# YMH219-Chatbot — LLM ile Sohbet Botu (Ollama)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Kullanıcı mesajını yazar, uygulama mesajı bilgisayarda **yerel olarak çalışan bir büyük dil modeline (LLM)** gönderir ve botun cevabını ekranda gösterir. Model, ücretsiz ve açık kaynak **[Ollama](https://ollama.com)** aracı üzerinden çalışır. İstek `HttpClient` ile **JSON gövdeli POST** olarak atılır, cevap `System.Text.Json` ile çözülür. **Konuşma geçmişi** bir `List<ChatMesaji>` koleksiyonunda tutulup her istekte tekrar gönderildiği için bot önceki mesajları hatırlar. Tüm sohbet mantığı **`ChatServisi`** sınıfında kapsüllenmiştir. Ollama kapalıysa veya model yüklü değilse uygulama çökmez, anlaşılır bir Türkçe mesaj gösterir.

## Model tercihi: Yerel model (Ollama)

| Bilgi | Değer |
|---|---|
| Çalıştırma aracı | [Ollama](https://ollama.com) (Windows / macOS / Linux, ücretsiz) |
| Varsayılan model | `gemma3:1b` (Google Gemma 3, ~815 MB). Daha iyi Türkçe için `gemma3:4b` önerilir |
| Adres | `http://localhost:11434` (Ollama'nın varsayılan adresi) |
| Kullanılan uç noktalar | `POST /api/chat` (sohbet), `GET /api/tags` (yüklü modellerin listesi) |
| API anahtarı | **Gerekmez.** Model bilgisayarın kendisinde çalışır, internet gerekmez, veriler dışarı gitmez |

**Neden yerel model?** Ücretsizdir, kayıt veya API anahtarı gerektirmez; bu yüzden repoya yanlışlıkla gizli anahtar yükleme riski yoktur. İnternet bağlantısı olmadan da çalışır.

**Gönderilen istek (örnek):**

```json
{
  "model": "gemma3:1b",
  "messages": [
    { "role": "system",    "content": "Sen Nesne Tabanlı Programlama dersinin asistanısın..." },
    { "role": "user",      "content": "Benim adım Ezgi. Kalıtım nedir?" },
    { "role": "assistant", "content": "Merhaba Ezgi! Kalıtım, bir sınıfın..." },
    { "role": "user",      "content": "Adımı hatırlıyor musun?" }
  ],
  "stream": true,
  "options": { "temperature": 0.7 }
}
```

Cevap **akış (stream)** olarak satır satır gelir; her satır ayrı bir JSON nesnesidir ve cevap ekranda yazılıyormuş gibi görünür:

```json
{"message":{"role":"assistant","content":"Evet"},"done":false}
{"message":{"role":"assistant","content":", adın Ezgi."},"done":false}
{"message":{"role":"assistant","content":""},"done":true,"eval_count":12,"total_duration":1500000000}
```

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Net.Http.HttpClient` — JSON gövdeli POST isteği (.NET'in içinde, ayrı paket gerekmez)
- `System.Text.Json` — istek gövdesini hazırlama (serileştirme) ve cevabı çözümleme (.NET'in içinde)
- `async` / `await`, `Task`, `CancellationToken`, `IProgress<T>` — arayüzü dondurmadan istek atma, cevabı parça parça gösterme, isteği durdurma
- **Ek NuGet paketi kullanılmadı.** Model tarafı için bilgisayarda [Ollama](https://ollama.com/download) kurulu olmalıdır

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `ChatServisi` | **Sohbet mantığının kapsüllendiği servis sınıfı.** Konuşma geçmişini tutar, sistem talimatını ekler, JSON gövdeyi hazırlar, `HttpClient` ile `/api/chat`'e POST atar, akışlı cevabı okur, teknik hataları `ChatHatasi`'na çevirir. Yüklü modelleri `/api/tags` ile listeler |
| `ChatMesaji` | Tek bir mesaj: rol (`system` / `user` / `assistant`), içerik, zaman |
| `OllamaChatIstegi`, `OllamaChatParcasi`, `OllamaModelListesi`… | Ollama'nın JSON istek/cevap biçimlerinin C# karşılıkları (`[JsonPropertyName]` ile eşlenir) |
| `ChatHatasi` + `HataTuru` | Kullanıcıya gösterilecek Türkçe mesajı ve hatanın türünü (Girdi, Bağlantı, Zaman aşımı, Model yok, Servis, Cevap) taşıyan özel istisna sınıfı |
| `BotRolu` | Hazır bot rolleri (sistem talimatları): genel asistan, ders asistanı, İngilizce pratik, kısa ve öz, özel |
| `SohbetDosyasi` / `SohbetKaydi` | Sohbeti `.json` (tekrar açılabilir) veya `.txt` (okunabilir) olarak kaydeder, `.json`'dan geri yükler |
| `Ayarlar` | İsteğe bağlı `ayarlar.json` dosyasını okur (Ollama adresi, varsayılan model) |
| `MainForm` | Arayüz. Butonları servis sınıfına bağlar, cevabı `await` ile bekler, hataları yakalayıp kullanıcıya gösterir |

## Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** <https://ollama.com/download> adresinden indirip kurun (veya komut satırında `winget install Ollama.Ollama`). Kurulumdan sonra Ollama arka planda çalışır (sağ altta lama simgesi).
2. **Modeli indirin** (bir kere, ~815 MB). Komut satırında:
   ```
   ollama pull gemma3:1b
   ```
3. Depoyu klonlayın veya ZIP olarak indirin.
4. `YMH219-Chatbot.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK gerekir; Visual Studio 2026 ile birlikte gelir).
5. **F5** ile çalıştırın. Uygulama açılınca Ollama'ya bağlanır ve yüklü modelleri sağdaki listeye doldurur.
6. (İsteğe bağlı) Ollama başka bir adreste çalışıyorsa veya farklı bir varsayılan model isteniyorsa `ayarlar.ornek.json` → `ayarlar.json` kopyalanıp düzenlenir. `ayarlar.json` **`.gitignore` ile depoya yüklenmez.**

## Kullanım

1. Alttaki kutuya mesaj yazıp **Enter** (veya **Gönder**). **Shift+Enter** yeni satır açar.
2. Cevap ekranda kelime kelime belirir. Beklerken pencere donmaz; **Durdur** ile cevap yarıda kesilebilir.
3. Sağ üstten **model** seçilir; **↻** butonu Ollama'ya yeniden bağlanıp listeyi yeniler. **Yaratıcılık** (temperature) 0–1 arası ayarlanır.
4. **Bot rolü** listesinden hazır bir rol seçilir (varsayılan: *Ders asistanı*). Alttaki kutudaki talimat değiştirilebilir; her istekte bota `system` mesajı olarak gönderilir.
5. **Yeni Sohbet** konuşma geçmişini siler; bot önceki mesajları unutur. Aynı iş mesaj kutusuna **`/temizle`** yazılarak da yapılır (`/yardim` tüm komutları gösterir).
6. **Sohbeti Kaydet** sohbeti `.json` veya `.txt` olarak kaydeder. **Kayıtlı Sohbeti Aç** bir `.json` sohbeti geri yükler; bot kaldığı yerden devam eder.

## Temel Özellikler

- `HttpClient` ile **JSON gövdeli POST** isteği ve `System.Text.Json` ile serileştirme / çözümleme
- `async/await` ile **donmayan arayüz**; cevabın **akış (stream)** olarak parça parça gösterilmesi, **Durdur** butonu (`CancellationToken`), cevap süresi ve token sayısının gösterilmesi
- **Konuşma geçmişi (bağlam yönetimi):** `List<ChatMesaji>` koleksiyonu; her istekte geçmiş gönderilir, böylece bot önceki mesajları hatırlar. Çok uzun sohbetlerde yalnızca son 30 mesaj gönderilir
- Sohbet mantığının **ayrı servis sınıfında** (`ChatServisi`) kapsüllenmesi
- **Hata yönetimi:** Ollama kapalı / kurulu değil, model yüklü değil (HTTP 404), zaman aşımı (3 dk), cevap sırasında bağlantının kopması, modelin hata vermesi, bozuk JSON, boş mesaj. Hepsinde anlaşılır Türkçe mesaj gösterilir, uygulama kapanmaz; gönderilemeyen mesaj kutuya geri konur
- Üstteki renkli **durum şeridi** (mavi: bekleniyor, yeşil: başarılı, turuncu: uyarı, kırmızı: hata)
- **Bota sistem talimatı / rol verme** — 4 hazır rol + özel talimat (isteğe bağlı geliştirme)
- **Kullanılacak modeli seçme** — Ollama'daki yüklü modeller listelenir (isteğe bağlı geliştirme)
- **Geçmişi temizleme** — buton ve `/temizle` komutu (isteğe bağlı geliştirme)
- **Sohbet geçmişini dosyaya kaydetme / dosyadan okuma** — `.json` ve `.txt` (isteğe bağlı geliştirme)

## Ekran Görüntüleri

### Sohbet: bot önceki mesajdaki adı hatırlıyor (bağlam korunuyor)
![Sohbet](screenshots/sohbet.png)

### Ollama kapalı: uygulama çökmüyor, anlaşılır hata mesajı gösteriyor
![Bağlantı hatası](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model bilgisayarın kendi işlemcisi/ekran kartı üzerinde çalışır. Ekran kartı yoksa cevaplar yavaş gelebilir; **ilk mesajda** model belleğe yüklendiği için birkaç saniye ek bekleme olur.
- Küçük modeller (`gemma3:1b`) hızlıdır ama Türkçe cevapları zaman zaman hatalı veya yüzeysel olabilir. Bilgisayar yeterliyse `ollama pull gemma3:4b` ile daha büyük model indirilip listeden seçilebilir.
- Model, eğitim verisinden sonraki güncel bilgileri bilmez ve yanlış bilgi üretebilir ("halüsinasyon"); cevaplar kontrol edilmelidir.
- Bağlam olarak son 30 mesaj gönderilir; daha eski mesajlar bot tarafından hatırlanmaz.
- Durdur'a basılınca yarım kalan cevap geçmişe eklenmez.
- Bulut tabanlı bir API'ye (ör. OpenAI uyumlu servisler) geçilmek istenirse API anahtarı `ayarlar.json` dosyasına yazılmalıdır; bu dosya `.gitignore`'dadır ve depoya yüklenmez.
- Uygulama yalnızca yasal ve eğitsel amaçla kullanılmalıdır.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
