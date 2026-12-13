USE AOBS_DB;
GO

IF OBJECT_ID(N'dbo.Kullanicilar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kullanicilar
    (
        KullaniciId     INT IDENTITY(1,1) PRIMARY KEY,
        KullaniciAdi    NVARCHAR(50)  NOT NULL UNIQUE,
        SifreHash       NVARCHAR(128) NOT NULL,
        SifreSalt       NVARCHAR(64)  NOT NULL,
        Rol             NVARCHAR(20)  NOT NULL
            CONSTRAINT CK_Kullanicilar_Rol CHECK (Rol IN (N'Yonetici', N'Ogrenci')),
        OgrenciId       INT NULL
            CONSTRAINT FK_Kullanicilar_Ogrenciler FOREIGN KEY REFERENCES dbo.Ogrenciler(OgrenciId),
        AktifMi         BIT           NOT NULL DEFAULT 1,
        OlusturmaTarihi DATETIME2     NOT NULL DEFAULT GETDATE()
    );
END
GO
