# Akademik Takip Sistemi

C# Windows Forms ve SQL Server (ADO.NET) kullanılarak geliştirilmiş masaüstü ders takip ve AGNO hesaplama uygulaması.

## Özellikler
- **Ders Ekleme ve Silme:** Ders adı, kredi, vize ve final notlarını SQL Server veritabanına kaydetme ve seçili dersi silme.
- **Otomatik Hesaplama:** Vize (%40) ve final (%60) notlarına göre ortalama, harf notu (`AA`, `BB`, `CC`, `FF`) ve güncel `AGNO` hesaplama.
- **Giriş Doğrulama:** `int.TryParse` ile boş alan, harf girişi ve 0–100 aralığı dışındaki notlara karşı hata önleme.
- **Modern Arayüz:** Özelleştirilmiş butonlar ve renkli `DataGridView` tablo görünümü.

## Kullanılan Teknolojiler
- C# (.NET Windows Forms)
- SQL Server (ADO.NET)
- Visual Studio
