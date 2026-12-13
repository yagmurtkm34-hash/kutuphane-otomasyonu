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

namespace kütüphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Server=localhost;Database=KutuphaneDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void KitaplariListele()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_KitapListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKitaplar.DataSource = dt;
            }
        }

        private void OduncListele()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_OduncListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOdunc.DataSource = dt;
            }
        }

        private void btnKitapListele_Click(object sender, EventArgs e)
        {
            try
            {
                KitaplariListele();
                OduncListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL listeleme hatası: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) ||
                    string.IsNullOrWhiteSpace(txtYazar.Text))
                {
                    MessageBox.Show("Lütfen kitap adı ve yazar alanlarını doldurun.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_KitapEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@KitapAdi", txtKitapAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Yazar", txtYazar.Text.Trim());
                    cmd.Parameters.AddWithValue("@SayfaSayisi", int.Parse(txtSayfaSayisi.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Stok", int.Parse(txtStok.Text.Trim()));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap başarıyla eklendi!");

                txtKitapAdi.Clear();
                txtYazar.Clear();
                txtSayfaSayisi.Clear();
                txtStok.Clear();

                KitaplariListele();
            }
            catch (FormatException)
            {
                MessageBox.Show("Sayfa sayısı ve stok alanlarına geçerli tam sayı girin.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL hatası: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKitapGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                int kitapId = int.Parse(txtKitapID.Text.Trim());
                string kitapAdi = txtKitapAdi.Text.Trim();
                string yazar = txtYazar.Text.Trim();
                int sayfaSayisi = int.Parse(txtSayfaSayisi.Text.Trim());
                int stok = int.Parse(txtStok.Text.Trim());

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_KitapGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@KitapID", kitapId);
                    cmd.Parameters.AddWithValue("@KitapAdi", kitapAdi);
                    cmd.Parameters.AddWithValue("@Yazar", yazar);
                    cmd.Parameters.AddWithValue("@SayfaSayisi", sayfaSayisi);
                    cmd.Parameters.AddWithValue("@Stok", stok);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap bilgileri güncellendi!");
                KitaplariListele();
            }
            catch (FormatException)
            {
                MessageBox.Show("Kitap ID, Sayfa Sayısı ve Stok alanlarına geçerli tam sayı girin.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL hatası: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            try
            {
                int kitapId = int.Parse(txtKitapID.Text.Trim());

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_KitapSil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KitapID", kitapId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap silindi!");
                txtKitapID.Clear();
                KitaplariListele();
            }
            catch (FormatException)
            {
                MessageBox.Show("Silmek için geçerli bir Kitap ID (tam sayı) girin.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL uyarısı: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            try
            {
                int uyeId = int.Parse(txtUyeID.Text.Trim());
                int kitapId = int.Parse(txtOduncKitapID.Text.Trim());

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_OduncVer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UyeID", uyeId);
                    cmd.Parameters.AddWithValue("@KitapID", kitapId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ödünç işlemi tamamlandı! Stok tetikleyici ile otomatik düştü.");

                txtUyeID.Clear();
                txtOduncKitapID.Clear();

                KitaplariListele();
                OduncListele();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir Üye ID ve Kitap ID (tam sayı) girin.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL uyarısı: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKitapIade_Click(object sender, EventArgs e)
        {
            try
            {
                int islemId = int.Parse(txtIslemID.Text.Trim());

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_KitapIade", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IslemID", islemId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap iadesi alındı! Stok tetikleyici ile otomatik arttı.");

                txtIslemID.Clear();

                KitaplariListele();
                OduncListele();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir İşlem ID (tam sayı) girin.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL uyarısı: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnEnCokOkuyan_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_EnCokOkuyanUye", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string adSoyad = reader["AdSoyad"].ToString();
                            string toplamKitap = reader["ToplamKitap"].ToString();
                            lblEnCokOkuyan.Text = $"En Çok Okuyan: {adSoyad} ({toplamKitap} kitap)";
                        }
                        else
                        {
                            lblEnCokOkuyan.Text = "En Çok Okuyan: Henüz ödünç kaydı yok.";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL hatası: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKitapGüncelle_Click(object sender, EventArgs e)
        {

        }
    }
}
