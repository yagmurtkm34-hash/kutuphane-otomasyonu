CREATE DATABASE KutuphaneDB;
GO
USE KutuphaneDB;
GO

CREATE TABLE Uyeler (
  UyeID INT PRIMARY KEY IDENTITY(1,1),
  AdSoyad NVARCHAR(100) NOT NULL,
  Telefon NVARCHAR(15),
  KayitTarihi DATE DEFAULT GETDATE()
  );

CREATE TABLE Kitaplar (
  KitapID INT PRIMARY KEY IDENTITY(1,1),
  KitapAdi NVARCHAR(150) NOT NULL,
  Yazar NVARCHAR(100)NOT NULL,
  SayfaSayisi INT,
  Stok INT NOT NULL DEFAULT 1 
  );

CREATE TABLE OduncIslemler (
  IslemID INT PRIMARY KEY IDENTITY(1,1),
  UyeID INT FOREIGN KEY REFERENCES Uyeler(UyeID),
  KitapID INT FOREIGN KEY REFERENCES Kitaplar(KitapID),
  AlisTarihi DATE DEFAULT GETDATE(),
  TeslimEdildiMi BIT DEFAULT 0 
  );

  /* sık aranan kitapadı sütununa index ekleyerek aramayı hızlandırıyorum*/

  CREATE INDEX IX_KitapAdi ON Kitaplar(KitapAdi);
  GO

  /* sık aranan üyeadsoyad sütununa index ekleyerek aramayı hızlandırıyorum*/
  CREATE INDEX IX_UyeAdSoyad ON Uyeler(AdSoyad);
  GO

/*TRİGGER: bir kitap ödünç alındığında Kitaplar tablosudaki stoğu otomatik 1 azaltır.*/
CREATE OR ALTER TRIGGER trg_StokDusur
ON OduncIslemler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Kitaplar k
        INNER JOIN (
            SELECT KitapID, COUNT(*) AS Adet
            FROM inserted
            GROUP BY KitapID
        ) i ON k.KitapID = i.KitapID
        WHERE k.Stok < i.Adet
    )
    BEGIN
        THROW 50001, 'Yeterli kitap stogu yok!', 1;
    END;

    UPDATE k
    SET k.Stok = k.Stok - i.Adet
    FROM Kitaplar k
    INNER JOIN (
        SELECT KitapID, COUNT(*) AS Adet
        FROM inserted
        GROUP BY KitapID
    ) i ON k.KitapID = i.KitapID;
END;
GO

CREATE OR ALTER TRIGGER trg_StokArtir
ON OduncIslemler
AFTER UPDATE 
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE k
    SET k.Stok = k.Stok + i.Adet
    FROM Kitaplar k
    INNER JOIN (
        SELECT yeni.KitapID, COUNT(*) AS Adet
        FROM inserted yeni
        INNER JOIN deleted eski
        ON yeni.IslemID = eski.IslemID
        WHERE eski.TeslimEdildiMi = 0
          AND yeni.TeslimEdildiMi = 1
        GROUP BY yeni.KitapID
    ) i ON k.KitapID = i.KitapID;
END;
GO

/*ÜYELER TABLOSUNUN CRUD İŞLEMLERİ*/
CREATE OR ALTER PROCEDURE sp_UyeListele
AS
BEGIN
    SELECT * FROM Uyeler;
END;
GO

CREATE OR ALTER PROCEDURE sp_UyeEkle
    @AdSoyad NVARCHAR(100),
    @Telefon NVARCHAR(15)
AS
BEGIN
    INSERT INTO Uyeler(AdSoyad, Telefon)
    VALUES(@AdSoyad, @Telefon);
END;
GO

CREATE OR ALTER PROCEDURE sp_UyeGuncelle
    @UyeID INT,
    @AdSoyad NVARCHAR(100),
    @Telefon NVARCHAR(15)
AS
BEGIN
    UPDATE Uyeler
    SET AdSoyad = @AdSoyad,
        Telefon = @Telefon
    WHERE UyeID = @UyeID;
END;
GO

CREATE OR ALTER PROCEDURE sp_UyeSil
    @UyeID INT
AS
BEGIN
    DELETE FROM Uyeler
    WHERE UyeID = @UyeID;
END;
GO

/* KİTAPLAR TABLOSUNUN CRUD İŞLEMLERİ*/
CREATE OR ALTER PROCEDURE sp_KitapListele
AS
BEGIN
    SELECT * FROM Kitaplar;
END;
GO

CREATE OR ALTER PROCEDURE sp_KitapEkle
    @KitapAdi NVARCHAR(150),
    @Yazar NVARCHAR(100),
    @SayfaSayisi INT,
    @Stok INT
AS
BEGIN
    INSERT INTO Kitaplar
    (KitapAdi, Yazar, SayfaSayisi, Stok)
    VALUES
    (@KitapAdi, @Yazar, @SayfaSayisi, @Stok);
END;
GO

CREATE OR ALTER PROCEDURE sp_KitapGuncelle
    @KitapID INT,
    @KitapAdi NVARCHAR(150),
    @Yazar NVARCHAR(100),
    @SayfaSayisi INT,
    @Stok INT
AS
BEGIN
    UPDATE Kitaplar
    SET KitapAdi = @KitapAdi,
        Yazar = @Yazar,
        SayfaSayisi = @SayfaSayisi,
        Stok = @Stok
    WHERE KitapID = @KitapID;
END;
GO

CREATE OR ALTER PROCEDURE sp_KitapSil
    @KitapID INT
AS
BEGIN
    DELETE FROM Kitaplar
    WHERE KitapID = @KitapID;
END;
GO

/*ÖDÜNÇ İŞLEMLERİ TABLOSUNUN CRUD İŞLEMLERİ*/
CREATE OR ALTER PROCEDURE sp_OduncListele
AS
BEGIN
    SELECT
        o.IslemID,
        u.AdSoyad,
        k.KitapAdi,
        o.AlisTarihi,
        o.TeslimEdildiMi
    FROM OduncIslemler o
    INNER JOIN Uyeler u
        ON o.UyeID = u.UyeID
    INNER JOIN Kitaplar k
        ON o.KitapID = k.KitapID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OduncVer
    @UyeID INT,
    @KitapID INT
AS
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM Uyeler
        WHERE UyeID = @UyeID
    )
    BEGIN
        THROW 50002, 'Uye bulunamadi!', 1;
    END;

    INSERT INTO OduncIslemler
    (UyeID, KitapID)
    VALUES
    (@UyeID, @KitapID);
END;
GO

CREATE OR ALTER PROCEDURE sp_KitapIade
    @IslemID INT
AS
BEGIN
    UPDATE OduncIslemler
    SET TeslimEdildiMi = 1
    WHERE IslemID = @IslemID
      AND TeslimEdildiMi = 0;
END;
GO

CREATE OR ALTER PROCEDURE sp_OduncSil
    @IslemID INT
AS
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM OduncIslemler
        WHERE IslemID = @IslemID
    )
    BEGIN
        THROW 50003, 'Islem bulunamadi!', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM OduncIslemler
        WHERE IslemID = @IslemID
          AND TeslimEdildiMi = 0
    )
    BEGIN
        UPDATE Kitaplar
        SET Stok = Stok + 1
        WHERE KitapID = (
            SELECT KitapID
            FROM OduncIslemler
            WHERE IslemID = @IslemID
        );
    END;

    DELETE FROM OduncIslemler
    WHERE IslemID = @IslemID;
END;
GO

/* Özel sorgu: en çok kitap ödünç alan kişiyi getirme*/
CREATE OR ALTER PROCEDURE sp_EnCokOkuyanUye
AS
BEGIN
   SELECT TOP 1 u.AdSoyad, COUNT(o.IslemID) AS ToplamKitap
   FROM OduncIslemler o
   INNER JOIN Uyeler u ON o.UyeID=u.UyeID
   GROUP BY u.AdSoyad
   ORDER BY ToplamKitap DESC;
END;
GO
