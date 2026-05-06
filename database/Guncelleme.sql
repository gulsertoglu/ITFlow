
-- 1. Kullanıcı Bilgilerini Güncelleme
-- (Profil düzenleme sayfasında kullanılır)
UPDATE Kullanicilar 
SET Sifre = 'yeni_sifre_123' 
WHERE ID = 1;

-- 2. Varlık Durumu Güncelleme
-- (Cihaz bozulduğunda veya tamir edildiğinde kullanılır)
UPDATE Varliklar 
SET DurumID = 2 
WHERE ID = 5;

-- 3. Zimmet Güncelleme
-- (Cihaz başka bir personele devredildiğinde kullanılır)
UPDATE Varliklar 
SET ZimmetliKisiID = 3 
WHERE ID = 10;