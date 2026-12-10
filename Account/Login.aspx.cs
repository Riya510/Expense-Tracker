using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class LoginPage : Page
    {
        // Server controls are declared here because this project archive did not include designer files.
        protected Panel pnlMessage;
        protected Panel pnlError;
        protected TextBox txtEmail;
        protected TextBox txtPassword;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Auth.CurrentUserId != null)
            {
                if (Auth.IsAdmin)
                    Response.Redirect("~/AdminDashboard.aspx");
                else
                    Response.Redirect("~/Dashboard.aspx");
                return;
            }

            if (!IsPostBack && Request.QueryString["registered"] == "1")
            {
                ShowOk("Account created successfully. Please sign in.");
            }
            else if (!IsPostBack && Request.QueryString["loggedout"] == "1")
            {
                ShowOk("You have been logged out successfully.");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                string inputEmail = txtEmail.Text.Trim();
                UserRecord user = FinanceRepository.GetUserByEmail(inputEmail);

                if (user == null || !PasswordHasher.Verify(txtPassword.Text, user.PasswordHash))
                {
                    ShowBad("Email or password is incorrect.");
                    return;
                }

                if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    ShowBad("Administrators must sign in via the Admin Login portal.");
                    return;
                }

                Auth.SignIn(user.UserId, user.FullName, user.Email, user.Role);
                Response.Redirect("~/Dashboard.aspx");
            }
            catch (Exception ex)
            {
                ShowBad(DbMessage(ex));
            }
        }

        private void ShowOk(string message)
        {
            pnlMessage.Visible = true;
            pnlMessage.Controls.Clear();
            pnlMessage.Controls.Add(new Literal
            {
                Text = HttpUtility.HtmlEncode(message)
            });
        }

        private void ShowBad(string message)
        {
            pnlError.Visible = true;
            pnlError.Controls.Clear();
            pnlError.Controls.Add(new Literal
            {
                Text = HttpUtility.HtmlEncode(message)
            });
        }

        private static string DbMessage(Exception ex)
        {
            return "Database error: " + ex.Message;
        }
    }
}
