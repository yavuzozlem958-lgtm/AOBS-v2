USE AOBS_DB;
GO

IF OBJECT_ID(N'dbo.BagilTSkoruTablosu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BagilTSkoruTablosu
    (
        EsikId        INT IDENTITY(1,1) PRIMARY KEY,
        SinifDuzeyi   NVARCHAR(30) NOT NULL UNIQUE,
        OrtMin        DECIMAL(5,2) NOT NULL,
        OrtMax        DECIMAL(5,2) NOT NULL,
        TSkoruAA      DECIMAL(5,2) NOT NULL,
        TSkoruBA      DECIMAL(5,2) NOT NULL,
        TSkoruBB      DECIMAL(5,2) NOT NULL,
        TSkoruCB      DECIMAL(5,2) NOT NULL,
        TSkoruCC      DECIMAL(5,2) NOT NULL,
        TSkoruDC      DECIMAL(5,2) NOT NULL,
        TSkoruDD      DECIMAL(5,2) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HarfNotuSkalasi)
BEGIN
    INSERT INTO dbo.HarfNotuSkalasi (HarfNotu, Katsayi, MinPuan, MaxPuan, BasariliMi, SartliMi) VALUES
    (N'AA', 4.00, 90.00, 100.00, 1, 0),
    (N'BA', 3.50, 85.00,  89.99, 1, 0),
    (N'BB', 3.00, 75.00,  84.99, 1, 0),
    (N'CB', 2.50, 70.00,  74.99, 1, 0),
    (N'CC', 2.00, 60.00,  69.99, 1, 0),
    (N'DC', 1.50, 40.00,  59.99, 0, 0),
    (N'DD', 1.00, 20.00,  39.99, 0, 0),
    (N'FF', 0.00,  0.00,  19.99, 0, 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.BagilTSkoruTablosu)
BEGIN
    INSERT INTO dbo.BagilTSkoruTablosu
        (SinifDuzeyi, OrtMin, OrtMax, TSkoruAA, TSkoruBA, TSkoruBB, TSkoruCB, TSkoruCC, TSkoruDC, TSkoruDD)
    VALUES
    (N'Pekiyi',       70.01, 79.99, 59.00, 54.00, 49.00, 44.00, 39.00, 34.00, 29.00),
    (N'Çok İyi',      62.51, 70.00, 61.00, 56.00, 51.00, 46.00, 41.00, 36.00, 31.00),
    (N'İyi',          57.51, 62.50, 63.00, 58.00, 53.00, 48.00, 43.00, 38.00, 33.00),
    (N'Ortanın Üstü', 52.51, 57.50, 65.00, 60.00, 55.00, 50.00, 45.00, 40.00, 35.00),
    (N'Orta',         47.51, 52.50, 67.00, 62.00, 57.00, 52.00, 47.00, 42.00, 37.00),
    (N'Zayıf',        42.51, 47.50, 69.00, 64.00, 59.00, 54.00, 49.00, 44.00, 39.00),
    (N'Kötü',          0.00, 42.50, 71.00, 66.00, 61.00, 56.00, 51.00, 46.00, 41.00);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.YonetmelikKurallari)
BEGIN
    INSERT INTO dbo.YonetmelikKurallari (KuralAdi, Deger, Aciklama) VALUES
    (N'FinalBarajNotu',            N'50',   N'Yarıyıl sonu (final) veya bütünleme sınavı minimum geçme barajı'),
    (N'BagilMinOgrenciSayisi',     N'11',   N'Bağıl değerlendirme uygulanması için minimum öğrenci sayısı (10 ve altı mutlak)'),
    (N'BagilMutlakGecisOrtalamasi',N'80',   N'Sınıf ortalaması bu değeri aşarsa mutlak değerlendirmeye geçilir'),
    (N'DonemNormalAKTS',           N'30',   N'Bir yarıyılda alınabilecek standart AKTS yükü'),
    (N'DonemAzamiAKTS',            N'45',   N'Bir yarıyılda alınabilecek maksimum AKTS sınırı'),
    (N'GanoEkAktsEsik1',           N'1.80', N'Bu GANO ve üzeri +6 AKTS alabilir (36 AKTS)'),
    (N'GanoEkAktsEsik2',           N'2.50', N'Bu GANO ve üzeri +10 AKTS alabilir (40 AKTS)'),
    (N'GanoEkAktsEsik3',           N'3.00', N'Bu GANO ve üzeri +12 AKTS alabilir (42 AKTS)'),
    (N'GanoEkAktsEsik4',           N'3.50', N'Bu GANO ve üzeri +15 AKTS alabilir (45 AKTS)'),
    (N'MezuniyetMinGNO',           N'2.00', N'Mezuniyet için gereken minimum Genel Not Ortalaması'),
    (N'MezuniyetLisansAKTS',       N'240',  N'Lisans programı mezuniyet toplam AKTS şartı'),
    (N'MezuniyetOnlisansAKTS',     N'120',  N'Önlisans programı mezuniyet toplam AKTS şartı'),
    (N'VarsayilanVizeOrani',       N'40',   N'Yeni derslerde varsayılan vize katkı yüzdesi'),
    (N'VarsayilanFinalOrani',      N'60',   N'Yeni derslerde varsayılan final katkı yüzdesi');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Donemler)
BEGIN
    INSERT INTO dbo.Donemler (AkademikYil, DonemAdi, AktifMi) VALUES
    (N'2025-2026', N'Güz',   1),
    (N'2025-2026', N'Bahar', 1),
    (N'2025-2026', N'Yaz',   0);
END
GO
