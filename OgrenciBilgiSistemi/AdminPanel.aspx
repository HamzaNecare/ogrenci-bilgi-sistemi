<%@ Page Title="Admin Paneli - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminPanel.aspx.cs" Inherits="OgrenciBilgiSistemi.AdminPanel" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2>Admin Paneli</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" role="status"></asp:Label>

        <div class="columns columns-sections">
            <!-- kullanıcı -->
            <asp:Panel runat="server" DefaultButton="btnKullaniciEkle" CssClass="form-group">
                <h3>Kullanıcı Ekle</h3>
                <div class="form-group">
                    <asp:Label ID="lblKullaniciAdi" runat="server" AssociatedControlID="txtKullaniciAdi" Text="Kullanıcı Adı"></asp:Label>
                    <asp:TextBox ID="txtKullaniciAdi" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblSifre" runat="server" AssociatedControlID="txtSifre" Text="Şifre"></asp:Label>
                    <asp:TextBox ID="txtSifre" runat="server" TextMode="Password"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblRol" runat="server" AssociatedControlID="ddlRol" Text="Rol"></asp:Label>
                    <asp:DropDownList ID="ddlRol" runat="server" onchange="toggleBransField()">
                        <asp:ListItem Text="Öğrenci" Value="Ogrenci"></asp:ListItem>
                        <asp:ListItem Text="Öğretmen" Value="Ogretmen"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div id="bransDiv" class="form-group">
                    <asp:Label ID="lblBrans" runat="server" AssociatedControlID="txtBrans" Text="Branş"></asp:Label>
                    <asp:TextBox ID="txtBrans" runat="server"></asp:TextBox>
                </div>
                <asp:Button ID="btnKullaniciEkle" runat="server" Text="Kullanıcı Ekle" CssClass="btn" OnClick="btnKullaniciEkle_Click" />
            </asp:Panel>

            <!-- ders -->
            <asp:Panel runat="server" DefaultButton="btnDersEkle" CssClass="form-group">
                <h3>Ders Ekle</h3>
                <div class="form-group">
                    <asp:Label ID="lblDersAdi" runat="server" AssociatedControlID="txtDersAdi" Text="Ders Adı"></asp:Label>
                    <asp:TextBox ID="txtDersAdi" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblOgretmenSec" runat="server" AssociatedControlID="ddlOgretmenler" Text="Dersi Veren Öğretmen"></asp:Label>
                    <asp:DropDownList ID="ddlOgretmenler" runat="server"></asp:DropDownList>
                </div>
                <asp:Button ID="btnDersEkle" runat="server" Text="Ders Ekle" CssClass="btn" OnClick="btnDersEkle_Click" />
            </asp:Panel>
        </div>

        <div class="section">
            <h3>Kullanıcı Listesi</h3>
            <asp:Panel runat="server" DefaultButton="btnSearch" CssClass="form-inline">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Kullanıcı adı veya rol" aria-label="Kullanıcı ara"></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Ara" CssClass="btn" OnClick="btnSearch_Click" />
            </asp:Panel>
            <div class="grid">
                <asp:GridView
                    ID="gvKullanicilar"
                    runat="server"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    DataKeyNames="UserID"
                    EmptyDataText="Kayıt bulunamadı."
                    AllowPaging="True"
                    PageSize="10"
                    PagerStyle-CssClass="pager"
                    OnPageIndexChanging="gvKullanicilar_PageIndexChanging"
                    OnRowDataBound="gvKullanicilar_RowDataBound"
                    OnRowCommand="gvKullanicilar_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="UserID" HeaderText="ID" HeaderStyle-CssClass="optional" ItemStyle-CssClass="optional" />
                        <asp:BoundField DataField="KullaniciAdi" HeaderText="Kullanıcı Adı" />
                        <asp:TemplateField HeaderText="Rol">
                            <ItemTemplate><%# RolAdi(Eval("Rol").ToString()) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField Text="Güncelle" CommandName="Guncelle" ButtonType="Button" ControlStyle-CssClass="btn btn-small" ItemStyle-CssClass="action" />
                        <asp:ButtonField Text="Sil" CommandName="Sil" ButtonType="Button" ControlStyle-CssClass="btn btn-small btn-danger" ItemStyle-CssClass="action" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="section">
            <h3>Ders Listesi</h3>
            <div class="grid">
                <asp:GridView ID="gvDersler" runat="server" AutoGenerateColumns="False" GridLines="None" EmptyDataText="Kayıt bulunamadı.">
                    <Columns>
                        <asp:BoundField DataField="DersID" HeaderText="ID" />
                        <asp:BoundField DataField="DersAdi" HeaderText="Ders Adı" />
                        <asp:BoundField DataField="OgretmenAdi" HeaderText="Öğretmen" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <script>
        // Branş yalnızca öğretmen eklerken sorulur.
        function toggleBransField() {
            var rol = document.getElementById('<%= ddlRol.ClientID %>').value;
            document.getElementById('bransDiv').style.display = rol === 'Ogretmen' ? '' : 'none';
        }
        toggleBransField();
    </script>
</asp:Content>
