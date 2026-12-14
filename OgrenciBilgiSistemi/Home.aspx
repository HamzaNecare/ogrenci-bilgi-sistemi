<%@ Page Title="Not Ekle - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="OgrenciBilgiSistemi.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel runat="server" DefaultButton="btnNotEkle" CssClass="container">
        <h2>Not Ekle</h2>

        <div class="columns">
            <div class="form-group">
                <asp:Label ID="lblDers" runat="server" AssociatedControlID="ddlDersler" Text="Ders"></asp:Label>
                <asp:DropDownList ID="ddlDersler" runat="server"></asp:DropDownList>
            </div>
            <div class="form-group">
                <asp:Label ID="lblOgrenci" runat="server" AssociatedControlID="ddlOgrenciler" Text="Öğrenci"></asp:Label>
                <asp:DropDownList ID="ddlOgrenciler" runat="server"></asp:DropDownList>
            </div>
            <div class="form-group">
                <asp:Label ID="lblNot" runat="server" AssociatedControlID="txtNot" Text="Not"></asp:Label>
                <asp:TextBox ID="txtNot" runat="server" placeholder="0-100" MaxLength="3"></asp:TextBox>
            </div>
        </div>
        <asp:Button ID="btnNotEkle" runat="server" Text="Not Ekle" CssClass="btn" OnClick="btnNotEkle_Click" />

        <div class="section">
            <h3>Not Listesi</h3>
            <div class="grid">
                <asp:GridView ID="gvNotlar" runat="server" AutoGenerateColumns="False" GridLines="None" DataKeyNames="NotID" EmptyDataText="Kayıt bulunamadı.">
                    <Columns>
                        <asp:BoundField DataField="DersAdi" HeaderText="Ders" />
                        <asp:BoundField DataField="OgrenciAdi" HeaderText="Öğrenci" />
                        <asp:BoundField DataField="OgrenciNot" HeaderText="Not" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
