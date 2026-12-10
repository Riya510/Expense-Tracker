
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Expensoo.LoginPage" %>

<!DOCTYPE html>
<html>
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Expensoo Tracker — Login</title>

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
        .auth-hero .flow {
            display: flex !important;
            flex-wrap: wrap !important;
            justify-content: center !important;
            align-items: center !important;
            gap: 8px !important;
            margin: 16px auto 0 auto !important;
            text-align: center !important;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="auth-wrap">

            <section class="auth-hero" style="display: flex !important; flex-direction: column !important; justify-content: center !important; align-items: center !important; text-align: center !important;">
                <h1 style="text-align: center !important; width: 100% !important; margin: 0 0 16px 0 !important;">EXPENSOO</h1>

                <p style="text-align: center !important; max-width: 44ch !important; margin: 0 auto 20px auto !important; line-height: 1.6 !important;">
                    Enter income, record every expense, and see what remains — month by month.
                </p>

                <div class="flow" style="display: flex !important; flex-wrap: wrap !important; justify-content: center !important; align-items: center !important; gap: 8px !important; margin: 16px auto 0 auto !important; text-align: center !important;">
                    <span>Income</span><i>→</i>
                    <span>Expense</span><i>→</i>
                    <span>Validate</span><i>→</i>
                    <span>Save</span><i>→</i>
                    <span>Balance</span><i>→</i>
                    <span>Report</span>
                </div>
            </section>

            <section class="auth-side">
                <div class="auth-card">

                    <h2>Sign in</h2>

                    <p class="text-muted">
                        Your records stay separate from every other account.
                    </p>

                    <asp:Panel ID="pnlMessage" runat="server"
                        Visible="false" CssClass="alert-ok">
                    </asp:Panel>

                    <asp:Panel ID="pnlError" runat="server"
                        Visible="false" CssClass="alert-bad">
                    </asp:Panel>

                    <div class="mb-3 mt-3">

                        <label class="form-label" for="txtEmail">Email</label>

                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="form-control"
                            TextMode="Email">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            CssClass="validator"
                            Display="Dynamic"
                            ErrorMessage="Email is required." />

                    </div>

                    <div class="mb-3">

                        <label class="form-label" for="txtPassword">Password</label>

                        <asp:TextBox ID="txtPassword" runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvPassword"
                            runat="server"
                            ControlToValidate="txtPassword"
                            CssClass="validator"
                            Display="Dynamic"
                            ErrorMessage="Password is required." />

                    </div>

                    <asp:Button
                        ID="btnLogin"
                        runat="server"
                        Text="Login"
                        CssClass="btn-exp w-100"
                        OnClick="btnLogin_Click" />

                    <p class="mt-3 mb-0">
                        New here?
                        <a href="Register.aspx">Create an account</a>
                    </p>

                </div>
            </section>

        </div>

    </form>
</body>
</html>
