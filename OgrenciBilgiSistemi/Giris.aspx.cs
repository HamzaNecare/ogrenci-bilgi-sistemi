using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;

namespace OgrenciBilgiSistemi
{
    public partial class Giris : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e) {}

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT UserID, Rol, Sifre FROM Users WHERE KullaniciAdi=@KullaniciAdi", con);
                cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read() && SifreHash.Dogrula(txtSifre.Text, dr["Sifre"].ToString()))
                {
                    Session["UserID"] = dr["UserID"];
                    Session["KullaniciAdi"] = txtKullaniciAdi.Text;
                    Session["Rol"] = dr["Rol"];

                    if (dr["Rol"].ToString() == "Ogretmen")
                    {
                        Session["OgretmenID"] = dr["UserID"];
                        Response.Redirect("Ogretmen.aspx");
                    }
                    else if (dr["Rol"].ToString() == "Ogrenci")
                    {
                        Session["OgrenciID"] = dr["UserID"];
                        Response.Redirect("Ogrenci.aspx");
                    }
                    else if (dr["Rol"].ToString() == "Admin")
                    {
                        Response.Redirect("AdminPanel.aspx");
                    }
                }
                else
                {
                    lblMesaj.Text = "Kullanıcı adı veya şifre hatalı.";
                }
                con.Close();
            }
        }

    }
}
