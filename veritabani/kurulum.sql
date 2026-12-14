-- Öğrenci Bilgi Sistemi: EOkul veritabanını tablolar ve örnek verilerle kurar.
-- EOkul adında bir veritabanı zaten varsa hiçbir şey yapmadan durur.
--
-- Örnek hesaplar (kullanıcı adı / şifre):
--   admin          / admin-123
--   ayse.ogretmen  / ogretmen-123
--   can.ogretmen   / ogretmen-123
--   elif.ogrenci, mert.ogrenci, zeynep.ogrenci / ogrenci-123
-- Bu şifreler herkese açıktır. Gerçek kullanımdan önce admin panelinden değiştirin.

IF DB_ID(N'EOkul') IS NOT NULL
BEGIN
    RAISERROR(N'EOkul veritabanı zaten var, kurulum yapılmadı.', 16, 1);
    SET NOEXEC ON;
END
GO

CREATE DATABASE EOkul COLLATE Turkish_CI_AS;
GO

USE EOkul;
GO

SET NOCOUNT ON;

-- Giriş hesapları. Sifre sütununda SifreHash sınıfının ürettiği hash tutulur.
CREATE TABLE Users (
    UserID       int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    KullaniciAdi nvarchar(50)  NOT NULL CONSTRAINT UQ_Users_KullaniciAdi UNIQUE,
    Sifre        nvarchar(200) NOT NULL,
    Rol          nvarchar(20)  NOT NULL CONSTRAINT CK_Users_Rol CHECK (Rol IN (N'Admin', N'Ogretmen', N'Ogrenci'))
);

-- OgrenciID ve OgretmenID, Users tablosundaki UserID ile aynıdır.
CREATE TABLE Ogrenciler (
    OgrenciID   int NOT NULL CONSTRAINT PK_Ogrenciler PRIMARY KEY
                             CONSTRAINT FK_Ogrenciler_Users REFERENCES Users (UserID),
    KayitTarihi datetime NULL CONSTRAINT DF_Ogrenciler_KayitTarihi DEFAULT GETDATE(),
    OgrenciAdi  nvarchar(50) NULL
);

CREATE TABLE Ogretmenler (
    OgretmenID  int NOT NULL CONSTRAINT PK_Ogretmenler PRIMARY KEY
                             CONSTRAINT FK_Ogretmenler_Users REFERENCES Users (UserID),
    Brans       nvarchar(50)  NULL,
    OgretmenAdi nvarchar(100) NOT NULL,
    DersID      int NULL
);

CREATE TABLE Dersler (
    DersID     int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Dersler PRIMARY KEY,
    DersAdi    nvarchar(50) NOT NULL,
    OgretmenID int NULL CONSTRAINT FK_Dersler_Ogretmenler REFERENCES Ogretmenler (OgretmenID)
);

ALTER TABLE Ogretmenler ADD CONSTRAINT FK_Ogretmenler_Dersler FOREIGN KEY (DersID) REFERENCES Dersler (DersID);

CREATE TABLE OgretmenOgrenci (
    OgretmenOgrenciID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OgretmenOgrenci PRIMARY KEY,
    OgretmenID        int NULL CONSTRAINT FK_OgretmenOgrenci_Ogretmenler REFERENCES Ogretmenler (OgretmenID),
    OgrenciID         int NULL CONSTRAINT FK_OgretmenOgrenci_Ogrenciler REFERENCES Ogrenciler (OgrenciID)
);

CREATE TABLE Notlar (
    NotID      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notlar PRIMARY KEY,
    OgrenciID  int NULL CONSTRAINT FK_Notlar_Ogrenciler REFERENCES Ogrenciler (OgrenciID),
    DersID     int NULL CONSTRAINT FK_Notlar_Dersler REFERENCES Dersler (DersID),
    OgrenciNot int NOT NULL CONSTRAINT CK_Notlar_OgrenciNot CHECK (OgrenciNot BETWEEN 0 AND 100),
    OgretmenID int NULL
);
GO

-- Örnek veriler. Kişiler hayalîdir.
INSERT INTO Users (KullaniciAdi, Sifre, Rol) VALUES
    (N'admin',          N'PBKDF2-SHA512$210000$OEL4I/pkFY6k61Vu8y/LjA==$hhCZGYNdZjQv3sZVT4nv35iqgyIeCWJpMytB4/J2B5U=', N'Admin'),
    (N'ayse.ogretmen',  N'PBKDF2-SHA512$210000$eDN/6JhikZ0hxVXmxoa9aA==$gm9U/S77CdGcZFUVVuxcwAQ6GmbXJGv2qlaWB3hmTrw=', N'Ogretmen'),
    (N'can.ogretmen',   N'PBKDF2-SHA512$210000$8pTOVoaEpzS8EB/CcH/jcA==$lxjmAVLQLwthw001VLVI3v+SmXb1s7OOnhQWWdczstQ=', N'Ogretmen'),
    (N'elif.ogrenci',   N'PBKDF2-SHA512$210000$wmMWhI64pP2lMWO5DUokJw==$9qToGVACg6uQU8elYMoW+FeuY5XEH3jkoyMBeELDhiI=', N'Ogrenci'),
    (N'mert.ogrenci',   N'PBKDF2-SHA512$210000$0iBXeXptM2ZCeKXtwbE2bg==$EhP7xhnAk5SFqzySQj6v7AjLqRfdz0YuQrESv36tSG0=', N'Ogrenci'),
    (N'zeynep.ogrenci', N'PBKDF2-SHA512$210000$TH27MdPdUKTFPHgRLHQiig==$5OfJtg5jvHFK2hZ/1l12So5mUVGYW6Oc2+fERcBTPBQ=', N'Ogrenci');

INSERT INTO Ogretmenler (OgretmenID, Brans, OgretmenAdi) VALUES
    (2, N'Matematik', N'ayse.ogretmen'),
    (3, N'Fizik',     N'can.ogretmen');

INSERT INTO Ogrenciler (OgrenciID, OgrenciAdi) VALUES
    (4, N'elif.ogrenci'),
    (5, N'mert.ogrenci'),
    (6, N'zeynep.ogrenci');

INSERT INTO Dersler (DersAdi, OgretmenID) VALUES
    (N'Matematik', 2),
    (N'Geometri',  2),
    (N'Fizik',     3);

UPDATE Ogretmenler SET DersID = 1 WHERE OgretmenID = 2;
UPDATE Ogretmenler SET DersID = 3 WHERE OgretmenID = 3;

INSERT INTO OgretmenOgrenci (OgretmenID, OgrenciID) VALUES
    (2, 4), (2, 5), (3, 5), (3, 6);

INSERT INTO Notlar (OgrenciID, DersID, OgrenciNot, OgretmenID) VALUES
    (4, 1, 85, 2),
    (4, 2, 92, 2),
    (5, 1, 70, 2),
    (5, 3, 78, 3),
    (6, 3, 95, 3);

PRINT N'EOkul veritabanı kuruldu.';
GO

SET NOEXEC OFF;
GO
