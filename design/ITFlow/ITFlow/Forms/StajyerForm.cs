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
    public partial class StajyerForm : Form
    {
        string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CASPER\Documents\IT-Flow-App\database\ITFlow.mdf;Integrated Security=True;";
        int aktifKullaniciID = Form1.AktifKullaniciID;

        public StajyerForm()
        {
            InitializeComponent();
            VarliklarimiGetir();
            NotlarimiListele();
            TaleplerimiListele();
        }

        private void VarliklarimiGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    // LEFT JOIN kullanarak tablolar boş olsa bile sütun başlıklarının gelmesini sağlıyoruz
                    string sorgu = @"
                SELECT 
                    V.SeriNo AS [Seri No], 
                    ISNULL(K.KategoriAdi, 'Belirsiz') AS [Kategori], 
                    ISNULL(M.ModelAdi, 'Belirsiz') AS [Model], 
                    ISNULL(VD.DurumAdi, 'Belirsiz') AS [Durum]
                FROM Varliklar V
                LEFT JOIN Kategoriler K ON V.KategoriID = K.ID
                LEFT JOIN Modeller M ON V.ModelID = M.ID
                LEFT JOIN VarlikDurumlari VD ON V.DurumID = VD.ID
                WHERE V.ZimmetliKisiID = @kisiID";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@kisiID", aktifKullaniciID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvVarlik.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata şu: " + ex.Message);
                }
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtxtnot.Text))
            {
                MessageBox.Show("Not kısmı boş bırakılamaz.", "Uyarı");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO StajyerNotlari (KullaniciID, NotIcerigi, Tarih) VALUES (@user, @not, @tarih)";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);

                    cmd.Parameters.AddWithValue("@user", aktifKullaniciID);
                    cmd.Parameters.AddWithValue("@not", rtxtnot.Text);
                    cmd.Parameters.AddWithValue("@tarih", DateTime.Now);

                    cmd.ExecuteNonQuery();
                    cmd.ExecuteNonQuery();
                    NotlarimiListele(); 
                    rtxtnot.Clear(); 

                    MessageBox.Show("Notun başarıyla kaydedildi", "Başarılı");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Not kaydedilirken bir aksilik çıktı: " + ex.Message);
                }
            }
        }

        private void NotlarimiListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // En yeni not en üstte görünecek şekilde sıralıyoruz
                string sorgu = @"
            SELECT 
                NotIcerigi AS [Notum], 
                Tarih AS [Kaydedilme Tarihi]
            FROM StajyerNotlari 
            WHERE KullaniciID = @kisiID
            ORDER BY Tarih DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@kisiID", aktifKullaniciID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNotlarim.DataSource = dt;
            }
        }

        private void TaleplerimiListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // DISTINCT kullanarak tekrarları engelliyoruz, sadece stajyerin kendi talepleri
                string sorgu = @"
            SELECT DISTINCT
                D.Baslik AS [Konu], 
                D.Aciklama AS [Açıklama], 
                TD.DurumAdi AS [Durum]
            FROM DestekTalepleri D
            INNER JOIN TalepDurumlari TD ON D.TalepDurumID = TD.ID
            WHERE D.KullaniciID = @kullaniciID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@kullaniciID", aktifKullaniciID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDestekTaleplerim.DataSource = dt;
            }
        }

        private void btnDestekTalepleri_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKonu.Text) || string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Konu ve açıklama boş bırakılamaz.", "Uyarı");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO DestekTalepleri (KullaniciID, Baslik, Aciklama, TalepDurumID) VALUES (@user, @baslik, @aciklama, 1)";
                    SqlCommand cmd = new SqlCommand(sorgu, baglanti);

                    cmd.Parameters.AddWithValue("@user", aktifKullaniciID);
                    cmd.Parameters.AddWithValue("@baslik", txtKonu.Text);
                    cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Destek talebin başarıyla iletildi.");

                    TaleplerimiListele(); // Listeyi anında tazele
                    txtKonu.Clear();
                    txtAciklama.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Talep gönderilirken hata oluştu: " + ex.Message);
                }
            }
        }
    }
}
