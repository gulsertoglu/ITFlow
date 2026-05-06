-- 1. Ana Kategoriler
INSERT INTO Bolumler (BolumAdi) VALUES ('Yönetim'), ('BT Destek'), ('Yazılım'), ('İnsan Kaynakları');
INSERT INTO Roller (RolAdi) VALUES ('Müdür'), ('IT Personel'), ('Çalışan');
INSERT INTO Kategoriler (KategoriAdi) VALUES ('Laptop'), ('Masaüstü'), ('Monitör'), ('Yazılım Lisansı');
INSERT INTO Markalar (MarkaAdi) VALUES ('Casper'), ('Apple'), ('Dell'), ('HP');
INSERT INTO VarlikDurumlari (DurumAdi) VALUES ('Depoda'), ('Kullanımda'), ('Arızalı'), ('Hurda');
INSERT INTO TalepDurumlari (DurumAdi) VALUES ('Beklemede'), ('Onay Bekliyor'), ('İşlemde'), ('Çözüldü');

-- 2. Modeller
INSERT INTO Modeller (MarkaID, ModelAdi) VALUES 
(1, 'Nirvana S500'),  
(2, 'MacBook Pro'),   
(3, 'Latitude 7420'); 

-- 3. Personeller 
INSERT INTO Kullanicilar (Ad, Soyad, Email, Sifre, BolumID, RolID) VALUES 
('Ahmet', 'Yılmaz', 'ahmet@itflow.com', '1234', 1, 1), -- Müdür 
('Mehmet', 'Kaya', 'mehmet@itflow.com', '1234', 2, 2), -- IT Destek
('Ayşe', 'Demir', 'ayse@itflow.com', '1234', 3, 3),    -- Yazılım
('Fatma', 'Çelik', 'fatma@itflow.com', '1234', 4, 3);  -- İK

-- 4. Cihazlar
INSERT INTO Varliklar (ModelID, KategoriID, DurumID, ZimmetliKisiID, SeriNo) VALUES 
(1, 1, 2, 1, 'CSP-NRV-001'), -- Ahmet'in Cihazı
(2, 1, 2, 2, 'APP-MAC-001'), -- Mehmet'in Cihazı
(3, 1, 1, NULL, 'DEL-MON-001'), -- Depoda bekleyen cihaz
(1, 1, 3, 3, 'CSP-NRV-002'); -- Ayşe'nin arızalı cihazı

-- 5. Kurumsal Destek Talepleri
INSERT INTO DestekTalepleri (KullaniciID, VarlikID, TalepDurumID, Baslik, Aciklama) VALUES 
(3, 4, 1, 'Mavi Ekran Hatası', 'Bilgisayar açılırken sürekli kapanıyor.'),
(4, NULL, 2, 'Office Lisans Talebi', 'Yeni personeller için Office 365 lisansı onayı lazım.'),
(1, 1, 2, 'Klavye Değişimi', 'Klavye tuşları basmıyor, satın alma onayı bekliyor.'),
(2, 2, 3, 'Şarj Adaptörü', 'Kablo koptu, yenisi sipariş edildi ve bekleniyor.'),
(3, 4, 4, 'Fan Temizliği', 'Termal macun yenilendi, bilgisayar teslim edildi.'),
(4, NULL, 1, 'Muhasebe Programı', 'Yeni muhasebe yazılımının kurulumu gerekiyor.'),
(1, 1, 2, 'Tasarım Programı Lisansı', 'Proje için lisans lazım, bütçe onayı bekleniyor.'),
(2, 2, 1, 'Mouse Tıklamıyor', 'Sol tık bozuk, acil yedek mouse lazım.'),
(3, NULL, 2, 'İkinci Monitör Talebi', 'Çift ekran çalışmak için ekstra monitör talebi.'),
(4, NULL, 4, 'Parola Sıfırlama', 'Sisteme giriş yapılamadı, parola sıfırlandı.');

-- Sisteme biraz çeşitlilik katalım!
INSERT INTO Varliklar (ModelID, KategoriID, DurumID, ZimmetliKisiID, SeriNo) VALUES 
(3, 2, 1, NULL, 'MASA-001'), -- Depoda bir Masaüstü Bilgisayar
(3, 3, 2, 1, 'MON-001'),     -- Sende (ID:1) olan bir Monitör
(2, 4, 2, 2, 'YAZ-001');     -- Mehmet'te (ID:2) olan bir Yazılım Lisansı