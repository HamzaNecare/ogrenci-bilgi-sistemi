<%@ Page Title="Kullanıcı Güncelle - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KullaniciGuncelle.aspx.cs" Inherits="OgrenciBilgiSistemi.KullaniciGuncelle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel runat="server" DefaultButton="btnGuncelle" CssClass="container container-small">
        <h2>Kullanıcı Güncelle</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" role="status"></asp:Label>

        <div class="form-group">
            <asp:Label runat="server" AssociatedControlID="txtKullaniciAdi" Text="Kullanıcı Adı"></asp:Label>
            <asp:TextBox ID="txtKullaniciAdi" runat="server"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label runat="server" AssociatedControlID="txtSifre" Text="Yeni Şifre"></asp:Label>
            <asp:TextBox ID="txtSifre" runat="server" TextMode="Password" placeholder="Değiştirmemek için boş bırakın"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label runat="server" AssociatedControlID="ddlRol" Text="Rol"></asp:Label>
            <asp:DropDownList ID="ddlRol" runat="server">
                <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
                <asp:ListItem Text="Öğretmen" Value="Ogretmen"></asp:ListItem>
                <asp:ListItem Text="Öğrenci" Value="Ogrenci"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-actions">
            <asp:Button ID="btnGuncelle" runat="server" Text="Güncelle" CssClass="btn" OnClick="btnGuncelle_Click" />
            <a href="AdminPanel.aspx">Vazgeç</a>
        </div>
    </asp:Panel>
</asp:Content>
