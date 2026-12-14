using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

namespace OgrenciBilgiSistemi
{
    public partial class AdminPanel : System.Web.UI.Page
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Admin")
            {
                Response.Redirect("Giris.aspx");
            }

            if (!IsPostBack)
            {
                BindGrid();
                OgretmenleriGetir();
                KullaniciListesiGetir();
                DersListesiGetir();

                // KullaniciGuncelle sayfası kayıttan sonra buraya yönlendirir.
                if (Session["Mesaj"] != null)
                {
                    Mesaj.Basarili(lblMessage, Session["Mesaj"].ToString());
                    Session.Remove("Mesaj");
                }
            }
        }

        // Veritabanındaki rol değerinin ekranda görünen adı.
        protected static string RolAdi(string rol)
        {
            switch (rol)
            {
                case "Ogretmen": return "Öğretmen";
                case "Ogrenci": return "Öğrenci";
                default: return rol;
            }
        }

        

        private void OgretmenleriGetir()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT UserID, KullaniciAdi FROM Users WHERE Rol = 'Ogretmen'", con);
            ddlOgretmenler.DataSource = cmd.ExecuteReader();
            ddlOgretmenler.DataTextField = "KullaniciAdi";
            ddlOgretmenler.DataValueField = "UserID";
            ddlOgretmenler.DataBind();
            con.Close();
        }

        

        private void KullaniciListesiGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT UserID, KullaniciAdi, Rol FROM Users", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvKullanicilar.DataSource = dt;
            gvKullanicilar.DataBind();
        }

        private void DersListesiGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT D.DersID, D.DersAdi, K.KullaniciAdi AS OgretmenAdi FROM Dersler D INNER JOIN Users K ON D.OgretmenID = K.UserID", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvDersler.DataSource = dt;
            gvDersler.DataBind();
        }

        

        protected void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                Mesaj.Hata(lblMessage, "Şifre boş olamaz.");
                return;
            }

            con.Open();

            
            SqlCommand cmdKullanici = new SqlCommand(
                "INSERT INTO Users (KullaniciAdi, Sifre, Rol) VALUES (@KullaniciAdi, @Sifre, @Rol); SELECT SCOPE_IDENTITY();", con);
            cmdKullanici.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text);
            cmdKullanici.Parameters.AddWithValue("@Sifre", SifreHash.Olustur(txtSifre.Text));
            cmdKullanici.Parameters.AddWithValue("@Rol", ddlRol.SelectedValue);

            int kullaniciID = Convert.ToInt32(cmdKullanici.ExecuteScalar());

            
            if (ddlRol.SelectedValue == "Ogretmen")
            {
                

                SqlCommand cmdOgretmen = new SqlCommand(
                     "INSERT INTO Ogretmenler (OgretmenID,Brans, OgretmenAdi) VALUES (@OgretmenID, @Brans, @OgretmenAdi)", con);
                cmdOgretmen.Parameters.AddWithValue("@OgretmenID", kullaniciID);
                cmdOgretmen.Parameters.AddWithValue("@Brans", txtBrans.Text);
                cmdOgretmen.Parameters.AddWithValue("@OgretmenAdi", txtKullaniciAdi.Text);
                cmdOgretmen.ExecuteNonQuery();

                

                SqlCommand cmdDers = new SqlCommand(
        "INSERT INTO Dersler (DersAdi, OgretmenID) VALUES (@DersAdi, @OgretmenID); SELECT SCOPE_IDENTITY();", con);
                cmdDers.Parameters.AddWithValue("@DersAdi", txtBrans.Text); 
                cmdDers.Parameters.AddWithValue("@OgretmenID", kullaniciID);

                int dersID = Convert.ToInt32(cmdDers.ExecuteScalar()); 

               
                SqlCommand cmdUpdateOgretmen = new SqlCommand(
                    "UPDATE Ogretmenler SET DersID = @DersID WHERE OgretmenID = @OgretmenID", con);
                cmdUpdateOgretmen.Parameters.AddWithValue("@OgretmenID", kullaniciID);
                cmdUpdateOgretmen.Parameters.AddWithValue("@DersID", dersID); 

                cmdUpdateOgretmen.ExecuteNonQuery();
            }

    
            else if (ddlRol.SelectedValue == "Ogrenci")
            {
                SqlCommand cmdOgrenci = new SqlCommand(
                     "INSERT INTO Ogrenciler (OgrenciID, OgrenciAdi) VALUES (@OgrenciID, @OgrenciAdi)", con);
                cmdOgrenci.Parameters.AddWithValue("@OgrenciID", kullaniciID);
                cmdOgrenci.Parameters.AddWithValue("@OgrenciAdi", txtKullaniciAdi.Text);
                cmdOgrenci.ExecuteNonQuery();

            }

            con.Close();
            KullaniciListesiGetir();
            OgretmenleriGetir();
            DersListesiGetir();
            Mesaj.Basarili(lblMessage, "Kullanıcı başarıyla eklendi.");
        }




        // "Sil" butonuna, silinecekleri söyleyen bir onay penceresi ekler.
        protected void gvKullanicilar_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            string kullaniciAdi = DataBinder.Eval(e.Row.DataItem, "KullaniciAdi").ToString();
            string rol = DataBinder.Eval(e.Row.DataItem, "Rol").ToString();

            string soru = $"\"{kullaniciAdi}\" kullanıcısı silinsin mi?\n\n";
            if (rol == "Ogretmen")
            {
                soru += "Öğretmenin dersleri, bu derslerin bütün notları ve öğrenci eşleştirmeleri de silinir.\n";
            }
            else if (rol == "Ogrenci")
            {
                soru += "Öğrencinin notları ve öğretmen eşleştirmeleri de silinir.\n";
            }
            soru += "Bu işlem geri alınamaz.";

            Button btnSil = e.Row.Cells.Cast<TableCell>()
                .SelectMany(hucre => hucre.Controls.OfType<Button>())
                .First(btn => btn.CommandName == "Sil");
            btnSil.OnClientClick = $"if (!confirm({HttpUtility.JavaScriptStringEncode(soru, true)})) return false;";
        }

        protected void gvKullanicilar_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Sayfa numaraları da bu olayı tetikler; onlarda CommandArgument satır numarası değildir.
            if (e.CommandName != "Sil" && e.CommandName != "Guncelle")
            {
                return;
            }

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            int kullaniciID = Convert.ToInt32(gvKullanicilar.DataKeys[rowIndex].Value);


            if (e.CommandName == "Sil")
            {
                // Panelden yeni admin eklenemediği için en az bir admin hesabı kalmalı.
                if (kullaniciID == Convert.ToInt32(Session["UserID"]))
                {
                    Mesaj.Hata(lblMessage, "Kendi hesabınızı silemezsiniz.");
                    return;
                }

                KullaniciSil(kullaniciID);

                Mesaj.Basarili(lblMessage, "Kullanıcı başarıyla silindi.");
                KullaniciListesiGetir();
                OgretmenleriGetir();
                DersListesiGetir();
            }
            else if (e.CommandName == "Guncelle")
            {
                Response.Redirect($"KullaniciGuncelle.aspx?UserID={kullaniciID}");
            }
        }

        // Kullanıcıyı ve ona bağlı kayıtları siler. Rolü sonradan değişmiş kullanıcıların
        // eski kayıtları da kalabildiği için role bakmadan bütün tablolar temizlenir.
        private void KullaniciSil(int kullaniciID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    SqlCommand cmd = new SqlCommand(@"
                        DELETE FROM Notlar
                        WHERE OgrenciID = @UserID OR OgretmenID = @UserID
                           OR DersID IN (SELECT DersID FROM Dersler WHERE OgretmenID = @UserID);

                        DELETE FROM OgretmenOgrenci WHERE OgrenciID = @UserID OR OgretmenID = @UserID;

                        UPDATE Ogretmenler SET DersID = NULL
                        WHERE DersID IN (SELECT DersID FROM Dersler WHERE OgretmenID = @UserID);

                        DELETE FROM Dersler WHERE OgretmenID = @UserID;
                        DELETE FROM Ogretmenler WHERE OgretmenID = @UserID;
                        DELETE FROM Ogrenciler WHERE OgrenciID = @UserID;
                        DELETE FROM Users WHERE UserID = @UserID;", con, tran);
                    cmd.Parameters.AddWithValue("@UserID", kullaniciID);
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }
            }
        }

        

        public class Kullanici
        {
            public int UserID { get; set; }
            public string KullaniciAdi { get; set; }
            public string Rol { get; set; }
        }

        private List<Kullanici> GetDataFromDatabase()
        {
            List<Kullanici> kullanicilar = new List<Kullanici>();

            
            string query = "SELECT UserID, KullaniciAdi, Rol FROM Users";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            kullanicilar.Add(new Kullanici
                            {
                                UserID = Convert.ToInt32(dr["UserID"]),
                                KullaniciAdi = dr["KullaniciAdi"].ToString(),
                                Rol = dr["Rol"].ToString()
                            });
                        }
                    }
                }
            }

            return kullanicilar;
        }

       
        private void BindGrid(string searchQuery = "")
        {
            var data = GetDataFromDatabase();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                data = data.Where(x => x.KullaniciAdi.Contains(searchQuery) || x.Rol.Contains(searchQuery) || RolAdi(x.Rol).Contains(searchQuery)).ToList();
            }

            gvKullanicilar.DataSource = data;
            gvKullanicilar.DataBind();
        }


        protected void btnDersEkle_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Dersler (DersAdi, OgretmenID) VALUES (@DersAdi, @OgretmenID)", con);
            cmd.Parameters.AddWithValue("@DersAdi", txtDersAdi.Text);
            cmd.Parameters.AddWithValue("@OgretmenID", ddlOgretmenler.SelectedValue);
            cmd.ExecuteNonQuery();
            con.Close();
            DersListesiGetir();
            Mesaj.Basarili(lblMessage, "Ders başarıyla eklendi.");
        }


        protected void gvKullanicilar_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvKullanicilar.PageIndex = e.NewPageIndex;
            BindGrid(txtSearch.Text);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text);
        }
    }
}
