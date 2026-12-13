IF DB_ID(N'AOBS_DB') IS NULL
BEGIN
    CREATE DATABASE AOBS_DB;
END
GO

USE AOBS_DB;
GO

IF OBJECT_ID(N'dbo.Ogrenciler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ogrenciler
    (
        OgrenciId   INT IDENTITY(1,1) PRIMARY KEY,
        OgrenciNo   NVARCHAR(20)  NOT NULL UNIQUE,
        TcKimlikNo  CHAR(11)      NOT NULL UNIQUE,
        Ad          NVARCHAR(50)  NOT NULL,
        Soyad       NVARCHAR(50)  NOT NULL,
        Eposta      NVARCHAR(100) NULL,
        Telefon     NVARCHAR(20)  NULL,
        Bolum       NVARCHAR(100) NOT NULL,
        ProgramTuru NVARCHAR(20)  NOT NULL
            CONSTRAINT CK_Ogrenciler_ProgramTuru CHECK (ProgramTuru IN (N'Önlisans', N'Lisans')),
        KayitTarihi DATETIME2     NOT NULL DEFAULT GETDATE(),
        AktifMi     BIT           NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.Donemler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Donemler
    (
        DonemId     INT IDENTITY(1,1) PRIMARY KEY,
        AkademikYil NVARCHAR(9)  NOT NULL,
        DonemAdi    NVARCHAR(20) NOT NULL
            CONSTRAINT CK_Donemler_DonemAdi CHECK (DonemAdi IN (N'Güz', N'Bahar', N'Yaz')),
        AktifMi     BIT          NOT NULL DEFAULT 1,
        CONSTRAINT UQ_Donemler_YilAd UNIQUE (AkademikYil, DonemAdi)
    );
END
GO

IF OBJECT_ID(N'dbo.Dersler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Dersler
    (
        DersId           INT IDENTITY(1,1) PRIMARY KEY,
        DersKodu         NVARCHAR(20)  NOT NULL UNIQUE,
        DersAdi          NVARCHAR(120) NOT NULL,
        YerelKredi       DECIMAL(4,2)  NOT NULL CONSTRAINT CK_Dersler_YerelKredi CHECK (YerelKredi >= 0),
        AKTS             INT           NOT NULL CONSTRAINT CK_Dersler_AKTS CHECK (AKTS > 0),
        DonemSeviyesi    TINYINT       NOT NULL CONSTRAINT CK_Dersler_DonemSeviyesi CHECK (DonemSeviyesi BETWEEN 1 AND 8),
        ZorunluMu        BIT           NOT NULL DEFAULT 1,
        VizeOrani        TINYINT       NOT NULL CONSTRAINT CK_Dersler_VizeOrani CHECK (VizeOrani BETWEEN 0 AND 100),
        FinalOrani       TINYINT       NOT NULL CONSTRAINT CK_Dersler_FinalOrani CHECK (FinalOrani BETWEEN 0 AND 100),
        DegerlendirmeTuru NVARCHAR(20) NOT NULL
            CONSTRAINT CK_Dersler_DegerlendirmeTuru CHECK (DegerlendirmeTuru IN (N'Mutlak', N'Bagil')),
        AktifMi          BIT           NOT NULL DEFAULT 1,
        CONSTRAINT CK_Dersler_OranToplami CHECK (VizeOrani + FinalOrani = 100)
    );
END
GO

IF OBJECT_ID(N'dbo.DersKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DersKayitlari
    (
        KayitId     INT IDENTITY(1,1) PRIMARY KEY,
        OgrenciId   INT       NOT NULL CONSTRAINT FK_DersKayitlari_Ogrenciler FOREIGN KEY REFERENCES dbo.Ogrenciler(OgrenciId),
        DersId      INT       NOT NULL CONSTRAINT FK_DersKayitlari_Dersler    FOREIGN KEY REFERENCES dbo.Dersler(DersId),
        DonemId     INT       NOT NULL CONSTRAINT FK_DersKayitlari_Donemler   FOREIGN KEY REFERENCES dbo.Donemler(DonemId),
        KayitTarihi DATETIME2 NOT NULL DEFAULT GETDATE(),
        TekrarMi    BIT       NOT NULL DEFAULT 0,
        CONSTRAINT UQ_DersKayitlari_Tekil UNIQUE (OgrenciId, DersId, DonemId)
    );
END
GO

IF OBJECT_ID(N'dbo.Notlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notlar
    (
        NotId               INT IDENTITY(1,1) PRIMARY KEY,
        KayitId             INT          NOT NULL UNIQUE
            CONSTRAINT FK_Notlar_DersKayitlari FOREIGN KEY REFERENCES dbo.DersKayitlari(KayitId),
        VizeNotu            DECIMAL(5,2) NULL CONSTRAINT CK_Notlar_Vize CHECK (VizeNotu BETWEEN 0 AND 100),
        FinalNotu           DECIMAL(5,2) NULL CONSTRAINT CK_Notlar_Final CHECK (FinalNotu BETWEEN 0 AND 100),
        ButunlemeNotu       DECIMAL(5,2) NULL CONSTRAINT CK_Notlar_Butunleme CHECK (ButunlemeNotu BETWEEN 0 AND 100),
        AgirlikliBasariNotu DECIMAL(5,2) NULL CONSTRAINT CK_Notlar_Agirlikli CHECK (AgirlikliBasariNotu BETWEEN 0 AND 100),
        TSkoru              DECIMAL(6,2) NULL,
        HarfNotu            NVARCHAR(5)  NULL,
        Katsayi             DECIMAL(4,2) NULL,
        Durum               NVARCHAR(30) NULL,
        GuncellemeTarihi    DATETIME2    NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID(N'dbo.HarfNotuSkalasi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HarfNotuSkalasi
    (
        SkalaId    INT IDENTITY(1,1) PRIMARY KEY,
        HarfNotu   NVARCHAR(5)  NOT NULL UNIQUE,
        Katsayi    DECIMAL(4,2) NOT NULL CONSTRAINT CK_Skala_Katsayi CHECK (Katsayi >= 0),
        MinPuan    DECIMAL(5,2) NOT NULL CONSTRAINT CK_Skala_MinPuan CHECK (MinPuan BETWEEN 0 AND 100),
        MaxPuan    DECIMAL(5,2) NOT NULL CONSTRAINT CK_Skala_MaxPuan CHECK (MaxPuan BETWEEN 0 AND 100),
        BasariliMi BIT          NOT NULL,
        SartliMi   BIT          NOT NULL DEFAULT 0,
        CONSTRAINT CK_Skala_Aralik CHECK (MinPuan <= MaxPuan)
    );
END
GO

IF OBJECT_ID(N'dbo.YonetmelikKurallari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.YonetmelikKurallari
    (
        KuralId  INT IDENTITY(1,1) PRIMARY KEY,
        KuralAdi NVARCHAR(60)  NOT NULL UNIQUE,
        Deger    NVARCHAR(50)  NOT NULL,
        Aciklama NVARCHAR(250) NULL
    );
END
GO
