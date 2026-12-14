<%@ Page Title="Öğrenci Paneli - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ogrenci.aspx.cs" Inherits="OgrenciBilgiSistemi.Ogrenci" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2>Öğrenci Paneli</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" role="status"></asp:Label>

        <h3>Notlarım</h3>
        <div class="grid">
            <asp:GridView ID="gvNotlarim" runat="server" AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="DersAdi" HeaderText="Ders" />
                    <asp:BoundField DataField="OgretmenAdi" HeaderText="Öğretmen" />
                    <asp:BoundField DataField="OgrenciNot" HeaderText="Not" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
