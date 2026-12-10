<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Expensoo.RegisterPage" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Expensoo Tracker — Register</title>
    <link href="https://fonts.googleapis.com/css2?family=Fraunces:opsz,wght@9..144,560&family=Outfit:wght@380;600&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/CSS/style.css?v=20261130_resp") %>" rel="stylesheet" />
    <style>
        .auth-hero {
            display: flex !important;
            flex-direction: column !important;
            justify-content: center !important;
            align-items: center !important;
            text-align: center !important;
            padding: 48px 32px;
        }
        @media (min-width: 981px) {
            .auth-hero { min-height: 100vh; }
        }
        .auth-hero h1 {
            text-align: center !important;
            width: 100% !important;
            margin: 0 0 16px 0 !important;
        }
        .auth-hero p {
            text-align: center !important;
            max-width: 44ch !important;
            margin: 0 auto 20px auto !important;
            line-height: 1.6 !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-wrap">
            <section class="auth-hero" style="display: flex !important; flex-direction: column !important; justify-content: center !important; align-items: center !important; text-align: center !important;">
                <h1 style="text-align: center !important; width: 100% !important; margin: 0 0 16px 0 !important;">EXPENSOO</h1>
                <p style="text-align: center !important; max-width: 44ch !important; margin: 0 auto 20px auto !important; line-height: 1.6 !important;">One ledger for salary, spending, and the balance that is left.</p>
            </section>
            <section class="auth-side">
                <div class="auth-card">
                    <h2>Create account</h2>
                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
                    <div class="mb-3 mt-3">
                        <label class="form-label" for="txtName">Full name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="120" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" CssClass="validator" Display="Dynamic" ErrorMessage="Name is required." />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtEmail">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" ErrorMessage="Email is required." />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email." />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtPassword">Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" CssClass="validator" Display="Dynamic" ErrorMessage="Password is required." />
                        <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword" CssClass="validator" Display="Dynamic"
                            ValidationExpression=".{8,}" ErrorMessage="Use at least 8 characters." />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtConfirm">Confirm password</label>
                        <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" TextMode="Password" />
                        <asp:CompareValidator ID="cvConfirm" runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" CssClass="validator" Display="Dynamic" ErrorMessage="Passwords do not match." />
                    </div>
                    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn-exp w-100" OnClick="btnRegister_Click" />
                    <p class="mt-3 mb-0">Already registered? <a href="Login.aspx">Login</a></p>
                </div>
            </section>
        </div>
    </form>
</body>
</html>
