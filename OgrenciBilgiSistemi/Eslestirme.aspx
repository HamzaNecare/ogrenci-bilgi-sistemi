<%@ Page Title="Eşleştirme - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eslestirme.aspx.cs" Inherits="OgrenciBilgiSistemi.Eslestirme" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2>Öğrenci-Öğretmen Eşleştirme</h2>

        <div class="columns">
            <div class="form-group">
                <asp:Label ID="lblOgrenci" runat="server" AssociatedControlID="ddlOgrenciler" Text="Öğrenci"></asp:Label>
                <asp:DropDownList ID="ddlOgrenciler" runat="server"></asp:DropDownList>
            </div>
            <div class="form-group">
                <asp:Label ID="lblOgretmen" runat="server" AssociatedControlID="ddlOgretmenler" Text="Öğretmen"></asp:Label>
                <asp:DropDownList ID="ddlOgretmenler" runat="server"></asp:DropDownList>
            </div>
        </div>
        <asp:Button ID="btnEslestir" runat="server" Text="Eşleştir" CssClass="btn" OnClick="btnEslestir_Click" />

        <div class="section">
            <h3>Eşleştirme Listesi</h3>
            <div class="grid">
                <asp:GridView ID="gvEslestirmeler" runat="server" AutoGenerateColumns="False" GridLines="None" EmptyDataText="Kayıt bulunamadı.">
                    <Columns>
                        <asp:BoundField DataField="OgretmenOgrenciID" HeaderText="ID" />
                        <asp:BoundField DataField="OgrenciAdi" HeaderText="Öğrenci" />
                        <asp:BoundField DataField="OgretmenAdi" HeaderText="Öğretmen" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
