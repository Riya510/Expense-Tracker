<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Expensoo.ProfilePage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Profile</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Profile</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="split">
        <div class="panel">
            <h2>Your account</h2>
            <p class="text-muted">Member since <asp:Literal ID="litJoined" runat="server" /></p>
            <div class="mb-3">
                <label class="form-label" for="txtName">Full name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvProfName" runat="server" ControlToValidate="txtName" CssClass="validator" Display="Dynamic" ErrorMessage="Name is required." ValidationGroup="profile" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                <asp:RequiredFieldValidator ID="rfvProfEmail" runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" ErrorMessage="Email is required." ValidationGroup="profile" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="Save profile" CssClass="btn-exp" ValidationGroup="profile" OnClick="btnSave_Click" />
        </div>
        <div class="panel">
            <h2>Change password</h2>
            <div class="mb-3">
                <label class="form-label" for="txtCurrent">Current password</label>
                <asp:TextBox ID="txtCurrent" runat="server" CssClass="form-control" TextMode="Password" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtNew">New password</label>
                <asp:TextBox ID="txtNew" runat="server" CssClass="form-control" TextMode="Password" />
            </div>
            <asp:Button ID="btnPassword" runat="server" Text="Update password" CssClass="btn-exp" CausesValidation="false" OnClick="btnPassword_Click" />
        </div>
    </div>
</asp:Content>
