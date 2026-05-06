USE ITFlow;
--Veri ekleme işlemleri
INSERT INTO Bolumler (BolumAdi) VALUES ('Bilgi İşlem'), ('İnsan Kaynakları'), ('Muhasebe');
INSERT INTO Roller (RolAdi) VALUES ('Yönetici'), ('Tekniker'), ('Kullanıcı');
INSERT INTO Kategoriler (KategoriAdi) VALUES ('Laptop'), ('Monitör'), ('Yazılım');
INSERT INTO Markalar (MarkaAdi) VALUES ('Apple'), ('Dell'), ('HP');
INSERT INTO VarlikDurumlari (DurumAdi) VALUES ('Stokta'), ('Kullanımda'), ('Arızalı');

INSERT INTO Modeller (MarkaID, ModelAdi) VALUES (1, 'MacBook Pro M3');
INSERT INTO Kullanicilar (Ad, Soyad, Email, Sifre, BolumID, RolID) VALUES ('Gülsüm', 'Sertoğlu', 'gulsum@itflow.com', '123456', 1, 1);