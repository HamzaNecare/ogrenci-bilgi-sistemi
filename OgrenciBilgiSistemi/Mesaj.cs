using System.Web.UI.WebControls;

namespace OgrenciBilgiSistemi
{
    // Mesajlar bütün sayfalarda aynı görünsün diye metin ve renk birlikte ayarlanır (site.css, .message).
    internal static class Mesaj
    {
        public static void Basarili(Label label, string metin)
        {
            Goster(label, metin, "message message-ok");
        }

        public static void Hata(Label label, string metin)
        {
            Goster(label, metin, "message message-error");
        }

        public static void Bilgi(Label label, string metin)
        {
            Goster(label, metin, "message");
        }

        private static void Goster(Label label, string metin, string sinif)
        {
            label.Text = metin;
            label.CssClass = sinif;
        }
    }
}
