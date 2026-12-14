using System;
using System.Data.SqlClient;
using System.Configuration;


namespace OgrenciBilgiSistemi
{


    public partial class KullaniciGuncelle : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Admin")
            {
                Response.Redirect("AdminPanel.aspx");
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["UserID"] != null)
                {
                    int kullaniciID = Convert.ToInt32(Request.QueryString["UserID"]);
                    KullaniciBilgileriniGetir(kullaniciID);
                }
                else
                {
                    Response.Redirect("AdminPanel.aspx");
                }
            }
        }

        private void KullaniciBilgileriniGetir(int kullaniciID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT KullaniciAdi, Rol FROM Users WHERE UserID = @UserID", con);
                cmd.Parameters.AddWithValue("@UserID", kullaniciID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtKullaniciAdi.Text = reader["KullaniciAdi"].ToString();
                    ddlRol.SelectedValue = reader["Rol"].ToString();
                }
                else
                {
                    Mesaj.Hata(lblMessage, "Kullanıcı bilgileri bulunamadı.");
                }
                con.Close();
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            int kullaniciID = Convert.ToInt32(Request.QueryString["UserID"]);

            if (kullaniciID == Convert.ToInt32(Session["UserID"]) && ddlRol.SelectedValue != "Admin")
            {
                Mesaj.Hata(lblMessage, "Kendi admin rolünüzü kaldıramazsınız.");
                return;
            }

            string yeniSifre = string.IsNullOrWhiteSpace(txtSifre.Text) ? "" : SifreHash.Olustur(txtSifre.Text);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    // Şifre kutusu boş bırakılırsa mevcut şifre korunur.
                    // Rol değiştiyse yeni rolün tablosunda kullanıcı için kayıt açılır.
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE Users
                        SET KullaniciAdi = @KullaniciAdi, Sifre = COALESCE(NULLIF(@YeniSifre, ''), Sifre), Rol = @Rol
                        WHERE UserID = @UserID;

                        UPDATE Ogrenciler SET OgrenciAdi = @KullaniciAdi WHERE OgrenciID = @UserID;
                        UPDATE Ogretmenler SET OgretmenAdi = @KullaniciAdi WHERE OgretmenID = @UserID;

                        IF @Rol = 'Ogrenci' AND NOT EXISTS (SELECT 1 FROM Ogrenciler WHERE OgrenciID = @UserID)
                            INSERT INTO Ogrenciler (OgrenciID, OgrenciAdi) VALUES (@UserID, @KullaniciAdi);

                        IF @Rol = 'Ogretmen' AND NOT EXISTS (SELECT 1 FROM Ogretmenler WHERE OgretmenID = @UserID)
                            INSERT INTO Ogretmenler (OgretmenID, OgretmenAdi) VALUES (@UserID, @KullaniciAdi);", con, tran);

                    cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text);
                    cmd.Parameters.AddWithValue("@YeniSifre", yeniSifre);
                    cmd.Parameters.AddWithValue("@Rol", ddlRol.SelectedValue);
                    cmd.Parameters.AddWithValue("@UserID", kullaniciID);
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }

                Session["Mesaj"] = "Kullanıcı bilgileri başarıyla güncellendi.";
                Response.Redirect("AdminPanel.aspx");
            }
        }
    }
}
