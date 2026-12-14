using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OgrenciBilgiSistemi
{
    public partial class Site : System.Web.UI.MasterPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] != null)
                {
                    string userID = Session["UserID"].ToString();
                    LoadUserDetails(userID);
                }
                else
                {
                    Response.Redirect("~/Giris.aspx");
                }
            }
        }


        private void LoadUserDetails(string userID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT KullaniciAdi, Rol FROM Users WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblUserName.Text = "Hoş geldin, " + HttpUtility.HtmlEncode(reader["KullaniciAdi"]);

                        string role = reader["Rol"].ToString();
                        pnlOgretmenLinks.Visible = (role == "Ogretmen");
                        pnlOgrenciLinks.Visible = (role == "Ogrenci");
                        pnlYoneticiLinks.Visible = (role == "Admin");
                    }
                    else
                    {
                        lblUserName.Text = "Kullanıcı bilgileri bulunamadı.";
                    }
                }
                catch (Exception ex)
                {
                    lblUserName.Text = "Hata: " + ex.Message;
                }
            }
        }

        // Menüde açık olan sayfanın bağlantısını işaretler.
        protected string Aktif(params string[] sayfalar)
        {
            string acikSayfa = Path.GetFileName(Request.Path);
            return sayfalar.Contains(acikSayfa, StringComparer.OrdinalIgnoreCase) ? "active" : "";
        }

        protected void btnCikis_Click(object sender, EventArgs e)
        {
            Session.Clear();       
            Session.Abandon();     
            Response.Redirect("Giris.aspx");
        }

    }
}