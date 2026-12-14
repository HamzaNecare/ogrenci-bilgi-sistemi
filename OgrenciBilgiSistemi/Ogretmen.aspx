<%@ Page Title="Öğretmen Paneli - Öğrenci Bilgi Sistemi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ogretmen.aspx.cs" Inherits="OgrenciBilgiSistemi.Ogretmen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2>Öğretmen Paneli</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" role="status"></asp:Label>

        <h3>Öğrenci Listesi ve Not Girişi</h3>
        <div class="grid">
            <asp:GridView ID="gvOgrencilerim" runat="server" AutoGenerateColumns="False" GridLines="None" DataKeyNames="OgrenciID,DersID">
                <Columns>
                    <asp:BoundField DataField="OgrenciID" HeaderText="ID" HeaderStyle-CssClass="optional" ItemStyle-CssClass="optional" />
                    <asp:BoundField DataField="OgrenciAdi" HeaderText="Öğrenci" />
                    <asp:BoundField DataField="DersAdi" HeaderText="Ders" />
                    <asp:TemplateField HeaderText="Not" ItemStyle-CssClass="action">
                        <ItemTemplate>
                            <asp:Panel runat="server" DefaultButton="btnNotVer" CssClass="grade">
                                <asp:TextBox ID="txtNot" runat="server" placeholder="0-100" MaxLength="3" aria-label="Not"></asp:TextBox>
                                <asp:Button ID="btnNotVer" runat="server" Text="Not Ver" CssClass="btn btn-small" OnClick="btnNotVer_Click" />
                            </asp:Panel>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
