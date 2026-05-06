------------------------------------------------------------------------------------------------------
--- Kullanıcı Ve Yetki Yapısı İçin Veritabanları ---
-- Sistemdeki departmanları (BT, İK, Muhasebe vb.) tutan tablo
CREATE TABLE Bolumler (
    ID INT PRIMARY KEY IDENTITY(1,1),
    BolumAdi NVARCHAR(50) NOT NULL
);

-- Kullanıcıların yetki seviyelerini (Admin, Tekniker, Personel) belirleyen tablo
CREATE TABLE Roller (
    ID INT PRIMARY KEY IDENTITY(1,1),
    RolAdi NVARCHAR(50) NOT NULL
);

-- Sisteme giriş yapacak ve varlıkların zimmetleneceği tüm personeli tutan ana tablo
CREATE TABLE Kullanicilar (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL, -- Benzersiz e-posta kontrolü
    Sifre NVARCHAR(100) NOT NULL,
    BolumID INT NOT NULL, -- Personelin hangi departmanda olduğu bilgisi
    RolID INT NOT NULL,   -- Personelin sistemdeki yetki rolü
    
    -- İlişkiler: BolumID ve RolID kolonlarını ilgili tablolara bağlar
    CONSTRAINT FK_Kullanici_Bolum FOREIGN KEY (BolumID) REFERENCES Bolumler(ID),
    CONSTRAINT FK_Kullanici_Rol FOREIGN KEY (RolID) REFERENCES Roller(ID)
);

--------------------------------------------------------------------------------------------
--- Cihaz Envanteri İçin Veritabanları ---
-- Cihazların türlerini belirler (Örn: Laptop, Masaüstü, Monitör, Yazıcı, Yazılım Lisansı)
CREATE TABLE Kategoriler (
    ID INT PRIMARY KEY IDENTITY(1,1),
    KategoriAdi NVARCHAR(50) NOT NULL
);

-- Cihaz üreticilerini tutar (Örn: HP, Dell, Apple, Lenovo, Microsoft)
CREATE TABLE Markalar (
    ID INT PRIMARY KEY IDENTITY(1,1),
    MarkaAdi NVARCHAR(50) NOT NULL
);

-- Markalara bağlı spesifik modelleri tutar (Örn: Apple markasına bağlı 'MacBook Air M2')
CREATE TABLE Modeller (
    ID INT PRIMARY KEY IDENTITY(1,1),
    MarkaID INT NOT NULL, -- Hangi markaya ait olduğu (Markalar tablosundan)
    ModelAdi NVARCHAR(100) NOT NULL,
    
    -- İlişki: Model silinirken veya güncellenirken marka kontrolü yapar
    CONSTRAINT FK_Model_Marka FOREIGN KEY (MarkaID) REFERENCES Markalar(ID)
);

-- Varlığın o anki fiziksel durumunu tutar (Örn: Stokta, Kullanımda, Arızalı, Hurda, Kayıp)
CREATE TABLE VarlikDurumlari (
    ID INT PRIMARY KEY IDENTITY(1,1),
    DurumAdi NVARCHAR(50) NOT NULL
);

-- Şirketin tüm IT envanterinin tutulduğu ana depo tablosu
CREATE TABLE Varliklar (
    ID INT PRIMARY KEY IDENTITY(1,1),
    ModelID INT NOT NULL,      -- Cihazın modeli (Modeller tablosundan)
    KategoriID INT NOT NULL,   -- Cihazın kategorisi (Kategoriler tablosundan)
    DurumID INT NOT NULL,      -- Cihazın durumu (VarlikDurumlari tablosundan)
    ZimmetliKisiID INT NULL,   -- Cihaz kime verildi? (Kullanicilar tablosundan, boş olabilir)
    SeriNo NVARCHAR(100) UNIQUE, -- Her cihazın dünyada tek olan seri numarası
    
    -- İlişkiler: Tüm ID'leri ilgili ana tablolara bağlayarak veri bütünlüğü sağlar
    CONSTRAINT FK_Varlik_Model FOREIGN KEY (ModelID) REFERENCES Modeller(ID),
    CONSTRAINT FK_Varlik_Kategori FOREIGN KEY (KategoriID) REFERENCES Kategoriler(ID),
    CONSTRAINT FK_Varlik_Durum FOREIGN KEY (DurumID) REFERENCES VarlikDurumlari(ID),
    CONSTRAINT FK_Varlik_Kullanici FOREIGN KEY (ZimmetliKisiID) REFERENCES Kullanicilar(ID)
);


--------------------------------------------------------------------------------------------
---Destek Talepleri İçin Veritabanları ---
-- Destek taleplerinin güncel aşamasını tutar (Örn: Beklemede, Tekniker Atandı, Parça Bekliyor, Çözüldü)
CREATE TABLE TalepDurumlari (
    ID INT PRIMARY KEY IDENTITY(1,1),
    DurumAdi NVARCHAR(50) NOT NULL
);

-- Personelin cihaz arızaları veya istekleri için açtığı kayıtlar
CREATE TABLE DestekTalepleri (
    ID INT PRIMARY KEY IDENTITY(1,1),
    KullaniciID INT NOT NULL,  -- Talebi hangi personel açtı?
    VarlikID INT NULL,         -- Sorun hangi cihazla ilgili? (Bazen genel bir yazılım sorunu olabilir, o yüzden NULL)
    TalepDurumID INT NOT NULL, -- Talebin şu anki durumu (TalepDurumlari tablosundan)
    Baslik NVARCHAR(200) NOT NULL,
    Aciklama NVARCHAR(MAX),    -- Sorunun uzun ve detaylı anlatımı
    OlusturmaTarihi DATETIME DEFAULT GETDATE(), -- Kaydın açıldığı anki sistem saati
    
    -- İlişkiler: Talebi açan kişiye ve ilgili cihaza bağlar
    CONSTRAINT FK_Talep_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(ID),
    CONSTRAINT FK_Talep_Varlik FOREIGN KEY (VarlikID) REFERENCES Varliklar(ID),
    CONSTRAINT FK_Talep_Durum FOREIGN KEY (TalepDurumID) REFERENCES TalepDurumlari(ID)
);

-- Bir cihazın tüm ömrü boyunca kimlerden kimlere geçtiğinin log kaydı (Cihazın yolculuğu)
CREATE TABLE VarlikGecmisi (
    ID INT PRIMARY KEY IDENTITY(1,1),
    VarlikID INT NOT NULL,        -- Geçmişi tutulan cihaz
    EskiKullaniciID INT NULL,     -- Cihazı teslim eden kişi (Yeni alındıysa boştur)
    YeniKullaniciID INT NOT NULL, -- Cihazı yeni teslim alan kişi
    IslemTarihi DATETIME DEFAULT GETDATE(), -- Transferin gerçekleştiği tarih
    IslemNotu NVARCHAR(250),      -- "Ekranı çizik teslim alındı" gibi kısa notlar
    
    -- İlişkiler: Cihaz ve personel arasındaki bağı geçmişe yönelik korur
    CONSTRAINT FK_Gecmis_Varlik FOREIGN KEY (VarlikID) REFERENCES Varliklar(ID),
    CONSTRAINT FK_Gecmis_EskiKullanici FOREIGN KEY (EskiKullaniciID) REFERENCES Kullanicilar(ID),
    CONSTRAINT FK_Gecmis_YeniKullanici FOREIGN KEY (YeniKullaniciID) REFERENCES Kullanicilar(ID)
);

