<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Giris.aspx.cs" Inherits="OgrenciBilgiSistemi.Giris" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="tr">
<head runat="server">
    <title>Giriş - Öğrenci Bilgi Sistemi</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link href="~/site.css" rel="stylesheet" runat="server" />
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <div class="container">
            <img src="logo.svg" alt="" />
            <h2>Öğrenci Bilgi Sistemi</h2>
            <asp:Label ID="lblMesaj" runat="server" CssClass="message message-error" EnableViewState="false" role="status"></asp:Label>
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtKullaniciAdi" Text="Kullanıcı Adı"></asp:Label>
                <asp:TextBox ID="txtKullaniciAdi" runat="server"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtSifre" Text="Şifre"></asp:Label>
                <asp:TextBox ID="txtSifre" runat="server" TextMode="Password"></asp:TextBox>
            </div>
            <asp:Button ID="btnGiris" runat="server" Text="Giriş Yap" CssClass="btn btn-block" OnClick="btnGiris_Click" />
        </div>
    </form>
</body>
</html>
