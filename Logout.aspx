<%@ Page Title="Logout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="Expensoo.LogoutPage" %>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Logout</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">Logout</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex; justify-content:center; align-items:flex-start; padding-top:24px;">
        <div class="panel" style="width:min(460px, 100%); padding:28px;">
            <h2 style="margin-top:0; margin-bottom:10px;">Confirm Logout</h2>
            <p style="color:var(--muted); margin-bottom:22px; font-size:1rem;">
                Are you sure you want to logout?
            </p>
            <div style="display:flex; gap:12px; flex-wrap:wrap;">
                <asp:Button ID="btnYesLogout" runat="server" Text="Yes, Logout" CssClass="btn-exp" CausesValidation="false" OnClick="btnYesLogout_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-ghost" CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>
    </div>
</asp:Content>
