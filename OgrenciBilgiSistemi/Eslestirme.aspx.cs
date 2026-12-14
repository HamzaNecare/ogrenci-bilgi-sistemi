using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace OgrenciBilgiSistemi
{
    public partial class Eslestirme : System.Web.UI.Page
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;
        SqlConnection con = new SqlConnection(connectionString);

       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Admin")
            {
                Response.Redirect("Giris.aspx");
            }

            if (!IsPostBack)
            {
                OgrenciDoldur();
                OgretmenDoldur();
                EslestirmeleriGetir();
            }
        }

        private void OgrenciDoldur()
        {
            SqlCommand cmd = new SqlCommand("SELECT OgrenciID, OgrenciAdi FROM Ogrenciler", con);
            con.Open();
            ddlOgrenciler.DataSource = cmd.ExecuteReader();
            ddlOgrenciler.DataTextField = "OgrenciAdi";
            ddlOgrenciler.DataValueField = "OgrenciID";
            ddlOgrenciler.DataBind();
            con.Close();
        }

        private void OgretmenDoldur()
        {
            SqlCommand cmd = new SqlCommand("SELECT OgretmenID, OgretmenAdi FROM Ogretmenler", con);
            con.Open();
            ddlOgretmenler.DataSource = cmd.ExecuteReader();
            ddlOgretmenler.DataTextField = "OgretmenAdi";
            ddlOgretmenler.DataValueField = "OgretmenID";
            ddlOgretmenler.DataBind();
            con.Close();
        }

        protected void btnEslestir_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"
            INSERT INTO OgretmenOgrenci (OgrenciID, OgretmenID)
            VALUES (@OgrenciID, @OgretmenID)", con);

            cmd.Parameters.AddWithValue("@OgrenciID", ddlOgrenciler.SelectedValue);
            cmd.Parameters.AddWithValue("@OgretmenID", ddlOgretmenler.SelectedValue);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            EslestirmeleriGetir();
        }

        private void EslestirmeleriGetir()
        {
            SqlCommand cmd = new SqlCommand(@"
            SELECT eo.OgretmenOgrenciID, o.OgrenciAdi, og.OgretmenAdi
            FROM OgretmenOgrenci eo
            JOIN Ogrenciler o ON eo.OgrenciID = o.OgrenciID
            JOIN Ogretmenler og ON eo.OgretmenID = og.OgretmenID", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvEslestirmeler.DataSource = dt;
            gvEslestirmeler.DataBind();
        }
    }
}