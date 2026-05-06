-- 1. Tüm Varlıkları (Laptop, Monitör vb.) Marka, Model ve Kategorisiyle Listeleme
SELECT 
    V.SeriNo, --Varliklar.SeriNo yazmak yerine V.SeriNo yazdım çünkü tabloya V takma adını verdik
    K.KategoriAdi, 
    M.MarkaAdi, 
    MO.ModelAdi, 
    D.DurumAdi,
    U.Ad + ' ' + U.Soyad AS ZimmetliKisi
FROM Varliklar V
JOIN Kategoriler K ON V.KategoriID = K.ID
JOIN Modeller MO ON V.ModelID = MO.ID
JOIN Markalar M ON MO.MarkaID = M.ID
JOIN VarlikDurumlari D ON V.DurumID = D.ID
LEFT JOIN Kullanicilar U ON V.ZimmetliKisiID = U.ID;

-- 2. Personel Listesini Bölüm ve Rol İsimleriyle Getirme
SELECT 
    K.Ad, 
    K.Soyad, 
    K.Email, 
    B.BolumAdi, 
    R.RolAdi
FROM Kullanicilar K
JOIN Bolumler B ON K.BolumID = B.ID
JOIN Roller R ON K.RolID = R.ID;