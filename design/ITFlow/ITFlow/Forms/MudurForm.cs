using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITFlow.Forms
{
    public partial class MudurForm : Form
    {

        public void PersonelGetir()
        {
            string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CASPER\Documents\IT-Flow-App\database\ITFlow.mdf;Initial Catalog=ITFlowFinal;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    // JOIN kullanarak hem kullanıcı bilgilerini hem de bölüm adını çekiyoruz
                    //Bolumler tablosunda sütun adı 'ID'
                    string sorgu = @"SELECT K.Ad, K.Soyad, K.Email, B.BolumAdi 
                             FROM Kullanicilar K 
                             INNER JOIN Bolumler B ON K.BolumID = B.ID";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSonTalepler.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Personel listesi yüklenirken hata oluştu: " + ex.Message);
                }
            }
        }
        public MudurForm()
        {
            InitializeComponent();
            TalepleriGetir();
            VarliklariGetir();
            BekleyenOnaylariGetir();
            GrafikleriGetir();
            PersonelListele();
            ComboBoxlariDoldur();
            VarlikListele();
            VarlikComboBoxlariDoldur();
            TalepleriListele();
            DestekComboBoxDoldur();
        }
        string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CASPER\Documents\IT-Flow-App\database\ITFlow.mdf;Integrated Security=True;";

        private void TalepleriGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    string sorgu = @"
                    SELECT TOP 10
                    D.ID AS [Talep No],
                    K.Ad + ' ' + K.Soyad AS [Personel],
                    D.Baslik AS [Konu],
                    T.DurumAdi AS [Durum],
                    D.OlusturmaTarihi AS [Tarih]
                    FROM DestekTalepleri D
                    INNER JOIN Kullanicilar K ON D.KullaniciID = K.ID
                    INNER JOIN TalepDurumlari T ON D.TalepDurumID = T.ID
                    ORDER BY D.OlusturmaTarihi DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSonTalepler.DataSource = dt;

                    dgvSonTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvSonTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvSonTalepler.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Talepleri çekerken bir sorun oldu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void VarliklariGetir()
        {

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    string sorgu = @"
                SELECT TOP 10 
                    V.ID AS [Cihaz No],
                    Kat.KategoriAdi AS [Kategori],
                    Mar.MarkaAdi + ' ' + Mod.ModelAdi AS [Cihaz],
                    Dur.DurumAdi AS [Durum],
                    ISNULL(Kul.Ad + ' ' + Kul.Soyad, 'Depoda/Boşta') AS [Zimmetli Kişi]
                FROM Varliklar V
                INNER JOIN Kategoriler Kat ON V.KategoriID = Kat.ID
                INNER JOIN Modeller Mod ON V.ModelID = Mod.ID
                INNER JOIN Markalar Mar ON Mod.MarkaID = Mar.ID
                INNER JOIN VarlikDurumlari Dur ON V.DurumID = Dur.ID
                LEFT JOIN Kullanicilar Kul ON V.ZimmetliKisiID = Kul.ID
                ORDER BY V.ID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPersonel.DataSource = dt;
                    dgvPersonel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvPersonel.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Varlıkları çekerken hata: " + ex.Message);
                }
            }

        }

        private void BekleyenOnaylariGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    // Sadece içinde 'Bekleme' veya 'Onay' geçen durumları filtreleyip getiriyoruz
                    string sorgu = @"
                SELECT TOP 10 
                    D.ID AS [Talep No],
                    K.Ad + ' ' + K.Soyad AS [Talep Eden],
                    D.Baslik AS [Konu],
                    T.DurumAdi AS [Durum],
                    D.OlusturmaTarihi AS [Tarih]
                FROM DestekTalepleri D
                INNER JOIN Kullanicilar K ON D.KullaniciID = K.ID
                INNER JOIN TalepDurumlari T ON D.TalepDurumID = T.ID
                WHERE T.DurumAdi LIKE '%Bekleme%' OR T.DurumAdi LIKE '%Onay%'
                ORDER BY D.OlusturmaTarihi ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // DİKKAT: Tasarımdaki 3. DataGridView'inin adını buraya yaz! (Örn: dgvBekleyenOnaylar)
                    dgvOnay.DataSource = dt;

                    // Grid'in tasarımıyla ilgili ufak dokunuşlar
                    dgvOnay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvOnay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvOnay.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bekleyen onayları çekerken bir sorun oldu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GrafikleriGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    // --- GRAFİK TEMİZLİĞİ VE TİP AYARLARI ---
                    // 1. Grafik (Pasta)
                    chart1.Series.Clear(); // Tasarımdaki tüm fazlalıkları sil
                    chart1.Series.Add("Seri1"); // Tertemiz tek bir seri ekle
                    chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                    chart1.Series[0]["PieLabelStyle"] = "Outside";
                    chart1.Legends[0].Enabled = false;

                    // 2. Grafik (Sütun)
                    chart2.Series.Clear();
                    chart2.Series.Add("Seri1");
                    chart2.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    chart2.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
                    chart2.Legends[0].Enabled = false;

                    // 3. Grafik (Halka / Doughnut)
                    chart3.Series.Clear();
                    chart3.Series.Add("Seri1");
                    chart3.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
                    chart3.Series[0].IsValueShownAsLabel = true;

                    // 1. GRAFİK: Varlık (Cihaz) Durumları (Depoda, Kullanımda vs.)
                    string sorguCihazlar = @"
                SELECT VD.DurumAdi, COUNT(V.ID) AS Sayi 
                FROM Varliklar V 
                INNER JOIN VarlikDurumlari VD ON V.DurumID = VD.ID 
                GROUP BY VD.DurumAdi";

                    using (SqlCommand cmd1 = new SqlCommand(sorguCihazlar, baglanti))
                    using (SqlDataReader oku1 = cmd1.ExecuteReader())
                    {
                        while (oku1.Read())
                        {
                            chart1.Series[0].Points.AddXY(oku1["DurumAdi"].ToString(), oku1["Sayi"]);
                        }
                    }

                    // 2. GRAFİK: Destek Talepleri Dağılımı (Bekliyor, Çözüldü vs.)
                    string sorguTalepler = @"
                SELECT T.DurumAdi, COUNT(D.ID) AS Sayi 
                FROM DestekTalepleri D 
                INNER JOIN TalepDurumlari T ON D.TalepDurumID = T.ID 
                GROUP BY T.DurumAdi";

                    using (SqlCommand cmd2 = new SqlCommand(sorguTalepler, baglanti))
                    using (SqlDataReader oku2 = cmd2.ExecuteReader())
                    {
                        while (oku2.Read())
                        {
                            chart2.Series[0].Points.AddXY(oku2["DurumAdi"].ToString(), oku2["Sayi"]);
                        }
                    }

                    // 3. GRAFİK: Cihaz Kategorileri (Kaç Laptop, Kaç Monitör var?)
                    string sorguKategori = @"
                SELECT K.KategoriAdi, COUNT(V.ID) AS Sayi
                FROM Varliklar V
                INNER JOIN Kategoriler K ON V.KategoriID = K.ID
                GROUP BY K.KategoriAdi";

                    using (SqlCommand cmd3 = new SqlCommand(sorguKategori, baglanti))
                    using (SqlDataReader oku3 = cmd3.ExecuteReader())
                    {
                        while (oku3.Read())
                        {
                            chart3.Series[0].Points.AddXY(oku3["KategoriAdi"].ToString(), oku3["Sayi"]);
                        }
                    }
                    // 1. Grafik: Cihaz Durumları (PASTA GRAFİĞİ)
                    chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                    chart1.Series[0]["PieLabelStyle"] = "Outside"; // Yazılar dışarıda görünsün

                    // 2. Grafik: Destek Talepleri (SÜTUN GRAFİĞİ)
                    chart2.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    chart2.Series[0].Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;

                    // 3. Grafik: Kategoriler (HALKA GRAFİĞİ)
                    chart3.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
                    chart3.Series[0].IsValueShownAsLabel = true; // Üstünde rakamlar yazsın
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Grafikleri doldururken bir hata oldu kanka: " + ex.Message);
                }
            }
        }


        private void PersonelListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = @"
            SELECT 
                K.ID, 
                K.Ad, 
                K.Soyad, 
                K.Email, 
                K.Sifre,
                B.BolumAdi AS [Bölüm], 
                R.RolAdi AS [Rol]
            FROM Kullanicilar K
            INNER JOIN Bolumler B ON K.BolumID = B.ID
            INNER JOIN Roller R ON K.RolID = R.ID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPersonelYonetimi.DataSource = dt;

                // Şifre sütununu DataGrid'de gizleyelim, güvenlik önemli! 😎
                dgvPersonelYonetimi.Columns["Sifre"].Visible = false;
                dgvPersonelYonetimi.Columns["ID"].Visible = false; // ID'yi de gizleyebiliriz
            }
        }

        private void ComboBoxlariDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // Bölümleri Doldur (Boş olanları ve tekrarları filtreliyoruz)
                string sorguBolum = "SELECT MIN(ID) AS ID, BolumAdi FROM Bolumler WHERE BolumAdi IS NOT NULL AND BolumAdi != '' GROUP BY BolumAdi";
                SqlDataAdapter daBolum = new SqlDataAdapter(sorguBolum, baglanti);
                DataTable dtBolum = new DataTable();
                daBolum.Fill(dtBolum);
                cmbBolum.DataSource = dtBolum;
                cmbBolum.DisplayMember = "BolumAdi";
                cmbBolum.ValueMember = "ID";
                cmbBolum.SelectedIndex = -1; // İŞTE BU: Başlangıçta boş getirir

                // Rolleri Doldur (Aynı temizlik burada da geçerli)
                string sorguRol = "SELECT MIN(ID) AS ID, RolAdi FROM Roller WHERE RolAdi IS NOT NULL AND RolAdi != '' GROUP BY RolAdi";
                SqlDataAdapter daRol = new SqlDataAdapter(sorguRol, baglanti);
                DataTable dtRol = new DataTable();
                daRol.Fill(dtRol);
                cmbRol.DataSource = dtRol;
                cmbRol.DisplayMember = "RolAdi";
                cmbRol.ValueMember = "ID";
                cmbRol.SelectedIndex = -1; // Bu da boş getirir
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Kullanicilar (Ad, Soyad, Email, Sifre, BolumID, RolID) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)";
                    using (SqlCommand cmd = new SqlCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                        cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                        cmd.Parameters.AddWithValue("@p3", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@p4", txtSifre.Text);
                        cmd.Parameters.AddWithValue("@p5", cmbBolum.SelectedValue);
                        cmd.Parameters.AddWithValue("@p6", cmbRol.SelectedValue);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Yeni personel eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        PersonelListele(); // Listeyi yenile
                        btnTemizle.PerformClick(); // Kutuları temizle
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtEmail.Clear();
            txtSifre.Clear();
            cmbBolum.SelectedIndex = -1;
            cmbRol.SelectedIndex = -1;
            txtAd.Focus();
        }

        private void dgvPersonelYonetimi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvPersonelYonetimi.Rows[e.RowIndex];
                txtAd.Text = satir.Cells["Ad"].Value.ToString();
                txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
                txtEmail.Text = satir.Cells["Email"].Value.ToString();
                txtSifre.Text = satir.Cells["Sifre"].Value.ToString();
                cmbBolum.Text = satir.Cells["Bölüm"].Value.ToString();
                cmbRol.Text = satir.Cells["Rol"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    // DataGrid'de seçili olan satırın ID'sini alıyoruz
                    int seciliID = Convert.ToInt32(dgvPersonelYonetimi.CurrentRow.Cells["ID"].Value);

                    string sorgu = "UPDATE Kullanicilar SET Ad=@p1, Soyad=@p2, Email=@p3, Sifre=@p4, BolumID=@p5, RolID=@p6 WHERE ID=@p7";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p4", txtSifre.Text);
                    cmd.Parameters.AddWithValue("@p5", cmbBolum.SelectedValue);
                    cmd.Parameters.AddWithValue("@p6", cmbRol.SelectedValue);
                    cmd.Parameters.AddWithValue("@p7", seciliID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Personel bilgileri güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    PersonelListele();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Bu personeli silmek istediğine emin misin?", "Dikkat", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    try
                    {
                        baglanti.Open();
                        int seciliID = Convert.ToInt32(dgvPersonelYonetimi.CurrentRow.Cells["ID"].Value);
                        SqlCommand cmd = new SqlCommand("DELETE FROM Kullanicilar WHERE ID=@p1", baglanti);
                        cmd.Parameters.AddWithValue("@p1", seciliID);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Personel başarıyla silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        PersonelListele();
                        btnTemizle.PerformClick();
                    }
                    catch (Exception ex) { MessageBox.Show("Silerken bir sorun çıktı: " + ex.Message); }
                }
            }
        }

        private void txtAraPersonel_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    // Ad, Soyad veya Email içinde arama yapıyoruz (LIKE komutu ile)
                    string sorgu = @"
                SELECT 
                    K.ID, K.Ad, K.Soyad, K.Email, K.Sifre,
                    B.BolumAdi AS [Bölüm], R.RolAdi AS [Rol]
                FROM Kullanicilar K
                INNER JOIN Bolumler B ON K.BolumID = B.ID
                INNER JOIN Roller R ON K.RolID = R.ID
                WHERE K.Ad LIKE @arama OR K.Soyad LIKE @arama OR K.Email LIKE @arama";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    // % işaretleri sayesinde kelimenin başında, sonunda veya ortasında olsa bile bulur
                    da.SelectCommand.Parameters.AddWithValue("@arama", "%" + txtAraPersonel.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPersonelYonetimi.DataSource = dt;

                    // Gizlemeleri tekrar yapalım ki çirkin durmasın
                    dgvPersonelYonetimi.Columns["Sifre"].Visible = false;
                    dgvPersonelYonetimi.Columns["ID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Arama yaparken bir hata oldu bebeğim: " + ex.Message);
                }
            }
        }

        private void VarlikListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // Cihaz kimsede değilse LEFT JOIN sayesinde kaybolmaz, ISNULL ile 'Depoda' yazar
                string sorgu = @"
            SELECT 
                V.ID, 
                V.SeriNo AS [Seri No], 
                K.KategoriAdi AS [Kategori], 
                M.ModelAdi AS [Model], 
                VD.DurumAdi AS [Durum], 
                ISNULL(Kul.Ad + ' ' + Kul.Soyad, 'Depoda/Boşta') AS [Zimmetli Kişi]
            FROM Varliklar V
            INNER JOIN Kategoriler K ON V.KategoriID = K.ID
            INNER JOIN Modeller M ON V.ModelID = M.ID
            INNER JOIN VarlikDurumlari VD ON V.DurumID = VD.ID
            LEFT JOIN Kullanicilar Kul ON V.ZimmetliKisiID = Kul.ID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVarlik.DataSource = dt;

                dgvVarlik.Columns["ID"].Visible = false;
            }
        }

        private void VarlikComboBoxlariDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // 1. Kategoriler
                cbKategori.DataSource = null;
                cbKategori.Items.Clear();
                string sorguKategori = "SELECT MIN(ID) AS ID, LTRIM(RTRIM(KategoriAdi)) AS KategoriAdi FROM Kategoriler WHERE KategoriAdi IS NOT NULL AND LTRIM(RTRIM(KategoriAdi)) != '' GROUP BY LTRIM(RTRIM(KategoriAdi))";
                SqlDataAdapter daKategori = new SqlDataAdapter(sorguKategori, baglanti);
                DataTable dtKategori = new DataTable();
                daKategori.Fill(dtKategori);
                cbKategori.DataSource = dtKategori;
                cbKategori.DisplayMember = "KategoriAdi";
                cbKategori.ValueMember = "ID";
                cbKategori.SelectedIndex = -1;

                // 2. Modeller
                cbModel.DataSource = null;
                cbModel.Items.Clear();
                string sorguModel = "SELECT MIN(ID) AS ID, LTRIM(RTRIM(ModelAdi)) AS ModelAdi FROM Modeller WHERE ModelAdi IS NOT NULL AND LTRIM(RTRIM(ModelAdi)) != '' GROUP BY LTRIM(RTRIM(ModelAdi))";
                SqlDataAdapter daModel = new SqlDataAdapter(sorguModel, baglanti);
                DataTable dtModel = new DataTable();
                daModel.Fill(dtModel);
                cbModel.DataSource = dtModel;
                cbModel.DisplayMember = "ModelAdi";
                cbModel.ValueMember = "ID";
                cbModel.SelectedIndex = -1;

                // 3. Durumlar
                cbDurum.DataSource = null;
                cbDurum.Items.Clear();
                string sorguDurum = "SELECT MIN(ID) AS ID, LTRIM(RTRIM(DurumAdi)) AS DurumAdi FROM VarlikDurumlari WHERE DurumAdi IS NOT NULL AND LTRIM(RTRIM(DurumAdi)) != '' GROUP BY LTRIM(RTRIM(DurumAdi))";
                SqlDataAdapter daDurum = new SqlDataAdapter(sorguDurum, baglanti);
                DataTable dtDurum = new DataTable();
                daDurum.Fill(dtDurum);
                cbDurum.DataSource = dtDurum;
                cbDurum.DisplayMember = "DurumAdi";
                cbDurum.ValueMember = "ID";
                cbDurum.SelectedIndex = -1;

                // 4. Personeller / Zimmetli Kişi
                cbZimmetliPersonel.DataSource = null;
                cbZimmetliPersonel.Items.Clear();
                string sorguKisi = "SELECT MIN(ID) AS ID, LTRIM(RTRIM(Ad)) + ' ' + LTRIM(RTRIM(Soyad)) AS AdSoyad FROM Kullanicilar WHERE Ad IS NOT NULL AND LTRIM(RTRIM(Ad)) != '' GROUP BY LTRIM(RTRIM(Ad)), LTRIM(RTRIM(Soyad))";
                SqlDataAdapter daKisi = new SqlDataAdapter(sorguKisi, baglanti);
                DataTable dtKisi = new DataTable();
                daKisi.Fill(dtKisi);
                cbZimmetliPersonel.DataSource = dtKisi;
                cbZimmetliPersonel.DisplayMember = "AdSoyad";
                cbZimmetliPersonel.ValueMember = "ID";
                cbZimmetliPersonel.SelectedIndex = -1;
            }
        }

        private void btnVarlikTemizle_Click(object sender, EventArgs e)
        {
            txtSeriNo.Clear();
            cbKategori.SelectedIndex = -1;
            cbModel.SelectedIndex = -1;
            cbDurum.SelectedIndex = -1;
            cbZimmetliPersonel.SelectedIndex = -1;
            txtSeriNo.Focus();
        }

        private void btnVarlikEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Varliklar (SeriNo, KategoriID, ModelID, DurumID, ZimmetliKisiID) VALUES (@p1, @p2, @p3, @p4, @p5)";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);

                    cmd.Parameters.AddWithValue("@p1", txtSeriNo.Text);
                    cmd.Parameters.AddWithValue("@p2", cbKategori.SelectedValue);
                    cmd.Parameters.AddWithValue("@p3", cbModel.SelectedValue);
                    cmd.Parameters.AddWithValue("@p4", cbDurum.SelectedValue);
                    
                    // Eğer bir personel seçilmediyse, zimmetli kişi kısmını NULL olarak kaydet!
                    if (cbZimmetliPersonel.SelectedIndex == -1)
                        cmd.Parameters.AddWithValue("@p5", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@p5", cbZimmetliPersonel.SelectedValue);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Yeni varlık depoya eklendi", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    VarlikListele();
                    btnTemizle.PerformClick();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Varlık eklerken hata: " + ex.Message);
                }
            }
        }

        private void dgvVarlik_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvVarlik.Rows[e.RowIndex];

                txtSeriNo.Text = satir.Cells["Seri No"].Value.ToString();
                cbKategori.Text = satir.Cells["Kategori"].Value.ToString();
                cbModel.Text = satir.Cells["Model"].Value.ToString();
                cbDurum.Text = satir.Cells["Durum"].Value.ToString();

                // En havalı kısım: Eğer cihaz kimsede değilse (Depoda/Boşta yazıyorsa), ComboBox'ı boş yap!
                string zimmetliKisi = satir.Cells["Zimmetli Kişi"].Value.ToString();
                if (zimmetliKisi == "Depoda/Boşta")
                {
                    cbZimmetliPersonel.SelectedIndex = -1;
                }
                else
                {
                    cbZimmetliPersonel.Text = zimmetliKisi;
                }
            }
        }

        private void btnVarlikGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    // Listeden seçilen cihazın gizli ID'sini alıyoruz
                    int seciliID = Convert.ToInt32(dgvVarlik.CurrentRow.Cells["ID"].Value);

                    string sorgu = "UPDATE Varliklar SET SeriNo=@p1, KategoriID=@p2, ModelID=@p3, DurumID=@p4, ZimmetliKisiID=@p5 WHERE ID=@p6";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);

                    cmd.Parameters.AddWithValue("@p1", txtSeriNo.Text);
                    cmd.Parameters.AddWithValue("@p2", cbKategori.SelectedValue);
                    cmd.Parameters.AddWithValue("@p3", cbModel.SelectedValue);
                    cmd.Parameters.AddWithValue("@p4", cbDurum.SelectedValue);

                    // Kişi seçiliyse ID'sini, seçili değilse veritabanına NULL gönderiyoruz
                    if (cbZimmetliPersonel.SelectedIndex == -1)
                        cmd.Parameters.AddWithValue("@p5", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@p5", cbZimmetliPersonel.SelectedValue);

                    cmd.Parameters.AddWithValue("@p6", seciliID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cihaz bilgileri güncellendi", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    VarlikListele(); // Güncel hali görmek için listeyi yeniliyoruz
                }
                catch (Exception ex) { MessageBox.Show("Hata : " + ex.Message); }
            }
        }

        private void btnVarlikSil_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Bu cihazı varlık listesinden tamamen silmek istediğine emin misin?", "Dikkat", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    try
                    {
                        baglanti.Open();
                        int seciliID = Convert.ToInt32(dgvVarlik.CurrentRow.Cells["ID"].Value);

                        SqlCommand cmd = new SqlCommand("DELETE FROM Varliklar WHERE ID=@p1", baglanti);
                        cmd.Parameters.AddWithValue("@p1", seciliID);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Cihaz sistemden başarıyla silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        VarlikListele();
                        btnTemizle.PerformClick(); // Kutuları da tertemiz yapalım
                    }
                    catch (Exception ex) { MessageBox.Show("Silerken bir sorun çıktı: " + ex.Message); }
                }
            }
        }

        private void txtVarlikArama_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    // Seri No, Kategori, Model veya Zimmetli Kişiye göre anlık arama yapıyoruz
                    string sorgu = @"
                SELECT 
                    V.ID, 
                    V.SeriNo AS [Seri No], 
                    K.KategoriAdi AS [Kategori], 
                    M.ModelAdi AS [Model], 
                    VD.DurumAdi AS [Durum], 
                    ISNULL(Kul.Ad + ' ' + Kul.Soyad, 'Depoda/Boşta') AS [Zimmetli Kişi]
                FROM Varliklar V
                INNER JOIN Kategoriler K ON V.KategoriID = K.ID
                INNER JOIN Modeller M ON V.ModelID = M.ID
                INNER JOIN VarlikDurumlari VD ON V.DurumID = VD.ID
                LEFT JOIN Kullanicilar Kul ON V.ZimmetliKisiID = Kul.ID
                WHERE V.SeriNo LIKE @arama 
                   OR K.KategoriAdi LIKE @arama 
                   OR M.ModelAdi LIKE @arama 
                   OR ISNULL(Kul.Ad + ' ' + Kul.Soyad, 'Depoda/Boşta') LIKE @arama";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@arama", "%" + txtVarlikArama.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvVarlik.DataSource = dt;

                    dgvVarlik.Columns["ID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Arama yaparken bir hata oldu: " + ex.Message);
                }
            }
        }

        private void TalepleriListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // MAX(D.ID) ve GROUP BY kullanarak, içeriği birebir aynı olan test kayıtlarını teke düşürüyoruz!
                string sorgu = @"
            SELECT 
                MAX(D.ID) AS ID, 
                LTRIM(RTRIM(Kul.Ad)) + ' ' + LTRIM(RTRIM(Kul.Soyad)) AS [Talep Eden], 
                ISNULL(V.SeriNo, 'Genel/Cihaz Yok') AS [İlgili Cihaz], 
                D.Baslik AS [Konu], 
                D.Aciklama AS [Açıklama], 
                TD.DurumAdi AS [Durum]
            FROM DestekTalepleri D
            INNER JOIN Kullanicilar Kul ON D.KullaniciID = Kul.ID
            LEFT JOIN Varliklar V ON D.VarlikID = V.ID
            INNER JOIN TalepDurumlari TD ON D.TalepDurumID = TD.ID
            GROUP BY 
                LTRIM(RTRIM(Kul.Ad)) + ' ' + LTRIM(RTRIM(Kul.Soyad)), 
                ISNULL(V.SeriNo, 'Genel/Cihaz Yok'), 
                D.Baslik, 
                D.Aciklama, 
                TD.DurumAdi";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDestekTalep.DataSource = dt;

                dgvDestekTalep.Columns["ID"].Visible = false; // ID'yi gizliyoruz
            }
        }

        private void DestekComboBoxDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // Sadece Talep Durumlarını dolduruyoruz (Beklemede, Çözüldü vs.) ve tekrarları siliyoruz
                string sorguDurum = "SELECT MIN(ID) AS ID, LTRIM(RTRIM(DurumAdi)) AS DurumAdi FROM TalepDurumlari WHERE DurumAdi IS NOT NULL AND LTRIM(RTRIM(DurumAdi)) != '' GROUP BY LTRIM(RTRIM(DurumAdi))";

                cbTalepDurumu.DataSource = null;
                cbTalepDurumu.Items.Clear(); SqlDataAdapter daDurum = new SqlDataAdapter(sorguDurum, baglanti);
                DataTable dtDurum = new DataTable();
                daDurum.Fill(dtDurum);
                cbTalepDurumu.DataSource = dtDurum;
                cbTalepDurumu.DisplayMember = "DurumAdi";
                cbTalepDurumu.ValueMember = "ID";
                cbTalepDurumu.SelectedIndex = -1;
            }
        }

        private void btnDestekTemizle_Click(object sender, EventArgs e)
        {
            txtTalepNo.Clear();
            txtTalepEden.Clear();
            txtIlgiliCihaz.Clear();
            txtKonu.Clear();
            txtAciklama.Clear();
            cbTalepDurumu.SelectedIndex = -1;
        }

        private void btnDestekGuncelle_Click(object sender, EventArgs e)
        {
            if (txtTalepNo.Text == "")
            {
                MessageBox.Show("Önce listeden güncellenecek bir talep seçmelisin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    // Sadece TalepDurumID'yi güncelliyoruz
                    string sorgu = "UPDATE DestekTalepleri SET TalepDurumID=@p1 WHERE ID=@p2";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);

                    cmd.Parameters.AddWithValue("@p1", cbTalepDurumu.SelectedValue);
                    cmd.Parameters.AddWithValue("@p2", Convert.ToInt32(txtTalepNo.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Talebin durumu güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TalepleriListele(); // Listeyi yenile
                    btnTemizle.PerformClick(); // Kutuları boşalt
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncellerken hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnDestekSil_Click(object sender, EventArgs e)
        {
            if (txtTalepNo.Text == "")
            {
                MessageBox.Show("Silinecek bir şey yok, önce listeden talep seç", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Bu talebi sistemden tamamen silmek istediğine emin misin?", "Dikkat", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    try
                    {
                        baglanti.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM DestekTalepleri WHERE ID=@p1", baglanti);
                        cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtTalepNo.Text));
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Talep başarıyla silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        TalepleriListele(); // Silindikten sonra listeyi güncelle
                        btnTemizle.PerformClick(); // Ekrandaki yazıları temizle
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silerken hata çıktı: " + ex.Message);
                    }
                }
            }
        }

        private void txtDestekArama_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    string sorgu = @"
                SELECT 
                    MAX(D.ID) AS ID, 
                    LTRIM(RTRIM(Kul.Ad)) + ' ' + LTRIM(RTRIM(Kul.Soyad)) AS [Talep Eden], 
                    ISNULL(V.SeriNo, 'Genel/Cihaz Yok') AS [İlgili Cihaz], 
                    D.Baslik AS [Konu], 
                    D.Aciklama AS [Açıklama], 
                    TD.DurumAdi AS [Durum]
                FROM DestekTalepleri D
                INNER JOIN Kullanicilar Kul ON D.KullaniciID = Kul.ID
                LEFT JOIN Varliklar V ON D.VarlikID = V.ID
                INNER JOIN TalepDurumlari TD ON D.TalepDurumID = TD.ID
                WHERE Kul.Ad LIKE @arama 
                   OR Kul.Soyad LIKE @arama 
                   OR D.Baslik LIKE @arama 
                   OR V.SeriNo LIKE @arama
                GROUP BY 
                    LTRIM(RTRIM(Kul.Ad)) + ' ' + LTRIM(RTRIM(Kul.Soyad)), 
                    ISNULL(V.SeriNo, 'Genel/Cihaz Yok'), 
                    D.Baslik, 
                    D.Aciklama, 
                    TD.DurumAdi";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    // % işaretleri sayesinde kelimenin neresinde geçerse geçsin şıp diye bulur
                    da.SelectCommand.Parameters.AddWithValue("@arama", "%" + txtDestekArama.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDestekTalep.DataSource = dt;

                    dgvDestekTalep.Columns["ID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Arama yaparken bir hata oldu: " + ex.Message);
                }
            }
        }

        private void dgvDestekTalep_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvDestekTalep.Rows[e.RowIndex];

                txtTalepNo.Text = satir.Cells["ID"].Value.ToString(); 
                txtTalepEden.Text = satir.Cells["Talep Eden"].Value.ToString();
                txtIlgiliCihaz.Text = satir.Cells["İlgili Cihaz"].Value.ToString();
                txtKonu.Text = satir.Cells["Konu"].Value.ToString();
                txtAciklama.Text = satir.Cells["Açıklama"].Value.ToString();

                cbTalepDurumu.Text = satir.Cells["Durum"].Value.ToString();
            }
        }

        private void lblVeri_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tcMudur.SelectedTab = tpPersonelYonetimi;
        }

        private void lblTalep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tcMudur.SelectedTab = tpDestekTalepleri;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tcMudur.SelectedTab = tpVarlikYonetimi;
        }
  
        
    
    }
}
