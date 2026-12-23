# 🧮 Hesaplayıcı ve Araçlar Uygulaması (.NET MAUI)

**.NET MAUI** (.NET 9) ile geliştirilmiş, profil ekranı ile birlikte kredi hesaplama, vücut kitle indeksi ve renk seçici modüllerini `AppShell` üzerinden sunan çapraz platform mobil uygulama[cite: 11, 13, 16, 18, 20].

> Not: Proje kaynak kodları `MauiApp1_odev2` ad alanı (namespace) ile oluşturulmuştur[cite: 11, 12, 13, 14, 15, 16, 18, 19, 20].

## ✨ Özellikler

- **Ana Sayfa (`MainPage`):** Profil görseli (`profil.jpg`) ve kullanıcı/öğrenci bilgilerinin görüntülendiği giriş ekranı[cite: 13, 18, 19].
- **Kredi Hesaplama (`kredi_hesaplama`):**
  - **İhtiyaç**, **Konut**, **Taşıt** ve **Ticari** kredi türlerine göre **KKDF** ve **BSMV** oranlarının uygulanması[cite: 16, 17].
  - Tutar, aylık faiz oranı ve `Slider` ile `1–120` ay arası vade seçimi[cite: 16, 17].
  - Girdi doğrulamaları (`DisplayAlert`) ile **aylık taksit**, **toplam ödeme** ve **toplam faiz** hesaplama.
- **Vücut Kitle İndeksi (`vucut_indeksi`):** Shell menüsünde tanımlı VKİ ekranı[cite: 13, 20].
- **Renk Seçici (`renkSecici`):** Shell menüsünde tanımlı renk seçici ekranı[cite: 13, 20].

## 🛠️ Kullanılan Teknolojiler

- **.NET 9 / .NET MAUI** (`Microsoft.Maui.Controls`)
- **C#** & **XAML** (`GlobalXmlns.cs` ile global XML ad alanı tanımları)[cite: 15, 16, 17, 18]
- **AppShell Navigation** (`CreateWindow` üzerinden başlatılan kabuk yapısı)[cite: 12, 13]
- **Hedef Platformlar:** Android, iOS, MacCatalyst ve Windows (`net9.0-windows10.0.19041.0`)

## 📂 Proje Yapısı

```text
├── App.xaml / App.xaml.cs              # Kaynak sözlükleri ve CreateWindow başlangıcı
├── AppShell.xaml / AppShell.xaml.cs    # Shell sekmeleri ve sayfa rotaları
├── GlobalXmlns.cs                      # Global XAML ad alanı tanımları
├── MainPage.xaml / MainPage.xaml.cs    # Profil ve ana sayfa ekranı
├── kredi_hesaplama.xaml / .cs          # KKDF/BSMV destekli kredi hesaplayıcı
├── vucut_indeksi.xaml                  # Vücut kitle indeksi sayfası
├── renkSecici.xaml                     # Renk seçici sayfası
├── MauiApp1_odev2.csproj               # .NET 9 MAUI proje ve bağımlılık ayarları
└── Resources/                          # İkon, splash, görsel ve stil kaynakları
