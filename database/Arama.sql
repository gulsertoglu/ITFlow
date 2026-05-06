
-- 1. Seri Numarasına Göre Cihaz Arama (Tam Eşleşme)
-- Not: Seri numarası tek olduğu için '=' kullanıyoruz.
SELECT * FROM Varliklar 
WHERE SeriNo = 'SN123456';

-- 2. Personel Adına Göre Arama (Esnek Arama)
-- Not: Kullanıcı ismin tamamını yazmasa da bulabilmek için 'LIKE' kullanıyoruz.
SELECT 
    K.Ad, K.Soyad, B.BolumAdi 
FROM Kullanicilar K
JOIN Bolumler B ON K.BolumID = B.ID
WHERE K.Ad LIKE '%Gül%'; -- İçinde 'Gül' geçen herkesi getirir.

-- 3. Belirli Bir Bölüme Ait Tüm Personeli Listeleme
-- Not: ComboBox'tan bölüm seçildiğinde arka planda bu çalışır.
SELECT * FROM Kullanicilar 
WHERE BolumID = 1; -- 1: Bilgi İşlem gibi

-- 4. Kategoriye Göre Cihaz Filtreleme (Laptoplar, Yazıcılar vb.)
-- Not: JOIN kullanarak cihazın adıyla beraber kategorisini filtreliyoruz.
SELECT 
    V.SeriNo, M.MarkaAdi, MO.ModelAdi, K.KategoriAdi
FROM Varliklar V
JOIN Kategoriler K ON V.KategoriID = K.ID
JOIN Modeller MO ON V.ModelID = MO.ID
JOIN Markalar M ON MO.MarkaID = M.ID
WHERE K.KategoriAdi = 'Laptop';

-- 5. Çoklu Kriterli Arama (Hem Bölüm Hem Rol)
-- Not: İki şartın da aynı anda sağlanması için 'AND' kullanıyoruz.
SELECT * FROM Kullanicilar 
WHERE BolumID = 1 AND RolID = 1;