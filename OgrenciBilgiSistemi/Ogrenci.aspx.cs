using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;

namespace OgrenciBilgiSistemi
{
    public partial class Ogrenci : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Ogrenci")
            {
                Response.Redirect("Giris.aspx");
            }

            if (!IsPostBack)
            {
                NotlarimiGetir();
            }
        }


        private void NotlarimiGetir()
        {
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT n.NotID, d.DersAdi, o.OgretmenAdi, n.OgrenciNot
            FROM Notlar n
            JOIN Dersler d ON n.DersID = d.DersID
            JOIN Ogretmenler o ON d.OgretmenID = o.OgretmenID
            WHERE n.OgrenciID = @OgrenciID", con);

                cmd.Parameters.AddWithValue("@OgrenciID", Session["OgrenciID"]);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    gvNotlarim.DataSource = reader;
                    gvNotlarim.DataBind();
                }
                else
                {
                    Mesaj.Bilgi(lblMessage, "Henüz notunuz bulunmamaktadır.");
                }
            }
            catch (Exception ex)
            {
                Mesaj.Hata(lblMessage, "Hata: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

       

    }
}
