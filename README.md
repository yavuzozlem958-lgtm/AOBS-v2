# Akademik Öğrenci Bilgi Sistemi (AÖBS)

C# Windows Forms (.NET Framework 4.8) ve Microsoft SQL Server (ADO.NET) kullanılarak geliştirilmiş katmanlı Akademik Öğrenci Bilgi Sistemi.

## Özellikler
- Öğrenci kayıt, güncelleme, arama ve listeleme
- Ders ve akademik dönem yönetimi (yerel kredi, AKTS, vize/final oranları, Mutlak/Bağıl değerlendirme seçimi)
- AKTS ve GNO tabanlı dönemlik kredi sınırı kontrolü ile ders kaydı
- Vize, final ve bütünleme not girişi
- Ağırlıklı başarı notu hesaplama ve final baraj kontrolü
- T-Skoru tabanlı Bağıl Değerlendirme ve Mutlak Değerlendirme (Polymorphism)
- Dönem Not Ortalaması (DNO), Genel Not Ortalaması (GNO) ve Transkript oluşturma (`.txt` dışa aktarma)
- Mezuniyet şartları denetimi (AKTS, GNO, başarısız/zorunlu ders kontrolleri)
- Veritabanından düzenlenebilir Yönetmelik ve Harf Notu Skalası ekranı

## Klasör Yapısı
- `Models/`: OOP varlık sınıfları (`Kisi`, `Ogrenci`, `Ders`, `NotKaydi` vb.)
- `Veritabani/`: SQL kurulum betikleri (`01_VeritabaniOlustur.sql`, `02_YonetmelikVerileri.sql`) ve parametreli ADO.NET sınıfları
- `Services/`: Değerlendirme, kredi kontrolü, transkript ve mezuniyet denetimi iş kuralları
- `Forms/`: Lacivert-beyaz-açık gri temalı, Visual Studio Designer uyumlu Windows Forms ekranları

## Kurulum
1. `Veritabani/01_VeritabaniOlustur.sql` ve `Veritabani/02_YonetmelikVerileri.sql` betiklerini SQL Server (`.\SQLEXPRESS`) üzerinde çalıştırın.
2. `App.config` dosyasındaki `AOBS_Baglanti` bağlantı cümlesini kendi sunucunuza göre doğrulayın.
3. `AOBS.sln` dosyasını Visual Studio ile açıp `F5` ile çalıştırın.
