using ITFlow.Forms;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace ITFlow
{
    public partial class Form1 : Form
    {
        public static int AktifKullaniciID = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void pcGoz_Click(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !txtSifre.UseSystemPasswordChar;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CASPER\Documents\IT-Flow-App\database\ITFlow.mdf;Integrated Security=True;";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    string sorgu = @"SELECT ID, Ad, Soyad, Email, RolID FROM Kullanicilar WHERE Email = @email AND Sifre = @sifre";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                        using (SqlDataReader oku = komut.ExecuteReader())
                        {
                            if (oku.Read())
                            {
                                AktifKullaniciID = Convert.ToInt32(oku["ID"]);

                                string ad = oku["Ad"].ToString();
                                string soyad = oku["Soyad"].ToString();
                                int rolId = Convert.ToInt32(oku["RolID"]);

                                MessageBox.Show($"Hoş geldin {ad} {soyad}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                if (rolId == 1) // Müdür
                                {
                                    MudurForm mudurForm = new MudurForm();
                                    mudurForm.Show();
                                }
                                else if (rolId == 2) // Çalışan 
                                {
                                    CalisanForm calisanForm = new CalisanForm();
                                    calisanForm.Show();
                                }
                                else if (rolId == 3) // Stajyer
                                {
                                    StajyerForm stajyerForm = new StajyerForm();
                                    stajyerForm.Show();
                                }

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Email veya şifre hatalı bebeğim!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}