using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace OgrenciBilgiSistemi
{
    public partial class Home : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DevConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Admin")
            {
                Response.Redirect("Giris.aspx");
            }

            if (!IsPostBack)
            {
                DersleriDoldur();
                OgrencileriDoldur();
                NotlariGoster();
            }
        }

        private void DersleriDoldur()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT DersID, DersAdi FROM Dersler", con);
                SqlDataReader dr = cmd.ExecuteReader();
                ddlDersler.DataSource = dr;
                ddlDersler.DataTextField = "DersAdi";
                ddlDersler.DataValueField = "DersID";
                ddlDersler.DataBind();
            }
        }

        private void OgrencileriDoldur()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT OgrenciID, OgrenciAdi FROM Ogrenciler", con);
                SqlDataReader dr = cmd.ExecuteReader();
                ddlOgrenciler.DataSource = dr;
                ddlOgrenciler.DataTextField = "OgrenciAdi";
                ddlOgrenciler.DataValueField = "OgrenciID";
                ddlOgrenciler.DataBind();
            }
        }

        protected void btnNotEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Notlar (DersID, OgrenciID, OgrenciNot) VALUES (@DersID, @OgrenciID, @OgrenciNot)", con);
                cmd.Parameters.AddWithValue("@DersID", ddlDersler.SelectedValue);
                cmd.Parameters.AddWithValue("@OgrenciID", ddlOgrenciler.SelectedValue);
                cmd.Parameters.AddWithValue("@OgrenciNot", txtNot.Text);
                cmd.ExecuteNonQuery();
            }
            NotlariGoster();
        }

        private void NotlariGoster()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT n.NotID, d.DersAdi, o.OgrenciAdi, n.OgrenciNot 
                                                  FROM Notlar n 
                                                  JOIN Dersler d ON n.DersID = d.DersID 
                                                  JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvNotlar.DataSource = dt;
                gvNotlar.DataBind();
            }
        }
    }
}
