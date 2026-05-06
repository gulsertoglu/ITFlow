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
    public partial class CalisanForm : Form
    {
        public CalisanForm()
        {
            InitializeComponent();
            VerileriYenile();
        }

        string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CASPER\Documents\IT-Flow-App\database\ITFlow.mdf;Integrated Security=True;";
        int aktifKullaniciID = Form1.AktifKullaniciID;

        private void VerileriYenile()
        {
            VarliklarimiGetir();
            TaleplerimiListele();
        }

        private void VarliklarimiGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = @"
                    SELECT 
                        V.SeriNo AS [Seri No], 
                        K.KategoriAdi AS [Kategori], 
                        M.ModelAdi AS [Model], 
                        VD.DurumAdi AS [Durum]
                    FROM Varliklar V
                    INNER JOIN Kategoriler K ON V.KategoriID = K.ID
                    INNER JOIN Modeller M ON V.ModelID = M.ID
                    INNER JOIN VarlikDurumlari VD ON V.DurumID = VD.ID
                    WHERE V.ZimmetliKisiID = @kisiID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@kisiID", aktifKullaniciID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVarlik.DataSource = dt;
            }
        }

        private void TaleplerimiListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = @"
                    SELECT DISTINCT
                        D.Baslik AS [Konu], 
                        D.Aciklama AS [Açıklama], 
                        TD.DurumAdi AS [Talep Durumu]
                    FROM DestekTalepleri D
                    INNER JOIN TalepDurumlari TD ON D.TalepDurumID = TD.ID
                    WHERE D.KullaniciID = @kullaniciID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@kullaniciID", aktifKullaniciID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDestekTalep.DataSource = dt;
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKonu.Text) || string.IsNullOrEmpty(txtAciklama.Text))
            {
                MessageBox.Show("Lütfen konu ve açıklama kısımlarını boş bırakma bebeğim!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    MessageBox.Show("Talebin IT ekibine ulaştı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TaleplerimiListele();

                    txtKonu.Clear();
                    txtAciklama.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}