# 💬 Chat Uygulaması

> YMH219 — Nesne Tabanlı Programlama Uygulama Ödevi

## 📖 Proje Açıklaması

C# ve Windows Forms kullanılarak geliştirilen TCP/IP tabanlı istemci-sunucu sohbet uygulamasıdır. Aynı bilgisayarda birden fazla kullanıcının eş zamanlı mesajlaşmasını sağlar.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Programlama dili |
| .NET | Uygulama altyapısı |
| Windows Forms | Kullanıcı arayüzü |
| TcpListener | Sunucu işlemleri |
| TcpClient | İstemci bağlantıları |
| StreamReader | Mesaj okuma |
| StreamWriter | Mesaj yazma |
| async/await | Asenkron işlemler |
| ConcurrentDictionary | İstemci yönetimi |
| Visual Studio | Geliştirme ortamı |
| Git / GitHub | Sürüm kontrolü |

## ✨ Uygulamanın Özellikleri

- Sunucu başlatma
- Kullanıcı adı ile bağlanma
- Birden fazla istemci desteği
- Karşılıklı mesaj gönderme ve alma
- Tarih ve saat bilgisiyle mesaj gösterimi
- Bağlı istemcilerin listelenmesi
- Bağlantıyı kesme
- Port numarası kontrolü
- Boş kullanıcı adı kontrolü
- Bağlantı hatalarının yönetilmesi

## 🚀 Kurulum ve Çalıştırma

1. GitHub üzerinden projeyi indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. F5 tuşuna basarak uygulamayı çalıştırın.
4. Port numarasını 5000 olarak belirleyin.
5. Sunucuyu Başlat butonuna basın.
6. Uygulamanın ikinci bir örneğini açın.
7. Her iki pencerede farklı kullanıcı adları girin.
8. Bağlan butonuna basın.
9. Mesajınızı yazıp Mesaj Gönder butonuna basın.
10. Bağlantıyı Kes butonu ile bağlantıyı sonlandırın.

## 📸 Ekran Görüntüleri

### Karşılıklı Mesajlaşma

![Mesajlaşma](YMH219-ChatApp/screenshots/mesajlasma.png)

### Bağlantının Kesilmesi

![Bağlantı Kesildi](YMH219-ChatApp/screenshots/baglanti-kesildi.png)

## 📌 Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama Windows ortamında çalışmaktadır.
- İstemci bağlantıları localhost (127.0.0.1) üzerinden gerçekleştirilir.
- Mesajlar kalıcı olarak saklanmaz.
- İletişim şifrelenmemektedir.
- Yeniden bağlanma ve sunucu durum göstergesi geliştirilebilir.
- Gelecekte özel mesajlaşma ve mesaj geçmişi özellikleri eklenebilir.

## 👩‍💻 Öğrenci Bilgileri

| Bilgi | Açıklama |
|---|---|
| Ad Soyad | CEMİLE AKAY |
| Öğrenci No | 250541099 |
| Ders | YMH219 - Nesne Tabanlı Programlama |

---

Eğitim amacıyla geliştirilmiştir.
