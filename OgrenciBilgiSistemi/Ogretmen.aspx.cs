using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OgrenciBilgiSistemi
{
    public partial class Ogretmen : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Ogretmen")
            {
                Response.Redirect("Giris.aspx");
            }

            if (!IsPostBack)
            {
                OgrencilerimiGetir();
            }
        }

        
        private void OgrencilerimiGetir()
        {
            SqlConnection con = new SqlConnection(connectionString);
                try
            {

                con.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT ogr.OgrenciID, ogr.OgrenciAdi, d.DersID, d.DersAdi
            FROM OgretmenOgrenci oo
            JOIN Ogrenciler ogr ON oo.OgrenciID = ogr.OgrenciID
            JOIN Dersler d ON oo.OgretmenID = d.OgretmenID
            WHERE oo.OgretmenID = @OgretmenID", con);

                cmd.Parameters.AddWithValue("@OgretmenID", Session["OgretmenID"]);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    gvOgrencilerim.DataSource = reader;
                    gvOgrencilerim.DataBind();
                }
                else
                {
                    Mesaj.Bilgi(lblMessage, "Henüz atanmış öğrenciniz bulunmamaktadır.");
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


        protected void btnNotVer_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow satir = (GridViewRow)btn.NamingContainer;
            DataKey anahtar = gvOgrencilerim.DataKeys[satir.RowIndex];
            int ogrenciID = Convert.ToInt32(anahtar["OgrenciID"]);
            int dersID = Convert.ToInt32(anahtar["DersID"]);
            TextBox txtNot = (TextBox)satir.FindControl("txtNot");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                if (int.TryParse(txtNot.Text, out int notDegeri) && notDegeri >= 0 && notDegeri <= 100)
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Notlar (OgrenciID, OgretmenID, DersID, OgrenciNot) 
                VALUES (@OgrenciID, @OgretmenID, @DersID, @OgrenciNot)", con);

                    cmd.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    cmd.Parameters.AddWithValue("@OgretmenID", Session["OgretmenID"]);
                    cmd.Parameters.AddWithValue("@DersID", dersID); 
                    cmd.Parameters.AddWithValue("@OgrenciNot", notDegeri);

                    cmd.ExecuteNonQuery();
                    con.Close();

                    Mesaj.Basarili(lblMessage, "Not başarıyla eklendi.");
                    OgrencilerimiGetir(); 
                }
                else
                {
                    Mesaj.Hata(lblMessage, "Geçerli bir not giriniz (0-100).");
                }
            }
        }


    }
}