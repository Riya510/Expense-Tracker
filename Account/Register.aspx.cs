using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class RegisterPage : Page
    {
        protected TextBox txtName;
        protected TextBox txtEmail;
        protected TextBox txtPassword;
        protected TextBox txtConfirm;
        protected Panel pnlError;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Auth.CurrentUserId != null)
            {
                if (Auth.IsAdmin)
                    Response.Redirect("~/AdminDashboard.aspx");
                else
                    Response.Redirect("~/Dashboard.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                string email = txtEmail.Text.Trim().ToLowerInvariant();
                if (FinanceRepository.EmailExists(email, 0))
                {
                    ShowBad("That email is already registered.");
                    return;
                }

                string hash = PasswordHasher.Hash(txtPassword.Text);
                FinanceRepository.Register(txtName.Text.Trim(), email, hash, "User");
                Response.Redirect("~/Account/Login.aspx?registered=1");
            }
            catch (Exception ex)
            {
                ShowBad("Could not create the account. " + ex.Message);
            }
        }

        private void ShowBad(string message)
        {
            pnlError.Visible = true;
            pnlError.Controls.Clear();
            pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(message) });
        }
    }
}
