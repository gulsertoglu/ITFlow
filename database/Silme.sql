
-- 1. Bir Kullanıcıyı Silme
-- Not: Bu kullanıcıya zimmetli cihaz varsa hata alabilirsin (FK Kısıtlaması).
DELETE FROM Kullanicilar 
WHERE ID = 15;

-- 2. Hatalı Girilen Bir Modeli Silme
DELETE FROM Modeller 
WHERE ID = 4;

-- 3. Kapatılan Bir Bölümü Silme
DELETE FROM Bolumler 
WHERE ID = 2;