using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminLoginPage : Page
    {
        protected Panel pnlMessage;
        protected Panel pnlError;
        protected TextBox txtEmail;
        protected TextBox txtPassword;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Auth.CurrentUserId != null && Auth.IsAdmin)
            {
                Response.Redirect("~/AdminDashboard.aspx");
                return;
            }

            if (!IsPostBack && Request.QueryString["loggedout"] == "1")
            {
                ShowOk("Admin logged out successfully.");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                string inputEmail = txtEmail.Text.Trim();
                string inputPassword = txtPassword.Text;

                // Validate administrator credentials against database
                UserRecord user = FinanceRepository.GetUserByEmail(inputEmail);

                if (user == null || 
                    !PasswordHasher.Verify(inputPassword, user.PasswordHash) || 
                    !string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    ShowBad("Invalid Admin Email or Password.");
                    return;
                }

                // Create required login session variables
                Auth.SignIn(user.UserId, user.FullName, user.Email, user.Role);
                Response.Redirect("~/AdminDashboard.aspx");
            }
            catch (Exception ex)
            {
                ShowBad("Database error: " + ex.Message);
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
    }
}
