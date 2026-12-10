using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class ProfilePage : Page
    {
        protected TextBox txtName;
        protected TextBox txtEmail;
        protected TextBox txtCurrent;
        protected TextBox txtNew;
        protected Literal litJoined;
        protected Panel pnlOk;
        protected Panel pnlError;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;
            try
            {
                UserRecord user = FinanceRepository.GetUser(Auth.CurrentUserId.Value);
                if (user == null)
                {
                    Auth.SignOut();
                    Response.Redirect("~/Account/Login.aspx");
                    return;
                }
                txtName.Text = user.FullName;
                txtEmail.Text = user.Email;
                litJoined.Text = user.CreatedAt.ToString("dd/MMM/yyyy");
            }
            catch (Exception ex)
            {
                Show(pnlError, ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            try
            {
                int userId = Auth.CurrentUserId.Value;
                string email = txtEmail.Text.Trim().ToLowerInvariant();
                if (FinanceRepository.EmailExists(email, userId))
                {
                    Show(pnlError, "That email is already used.");
                    return;
                }
                string name = txtName.Text.Trim();
                FinanceRepository.UpdateProfile(userId, name, email);
                Session["FullName"] = name;
                Session["Email"] = email;
                Show(pnlOk, "Profile updated.");
            }
            catch (Exception ex)
            {
                Show(pnlError, ex.Message);
            }
        }

        protected void btnPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCurrent.Text) || txtNew.Text.Length < 8)
                {
                    Show(pnlError, "Enter your current password and a new password of at least 8 characters.");
                    return;
                }
                UserRecord user = FinanceRepository.GetUser(Auth.CurrentUserId.Value);
                if (user == null || !PasswordHasher.Verify(txtCurrent.Text, user.PasswordHash))
                {
                    Show(pnlError, "Current password is incorrect.");
                    return;
                }
                FinanceRepository.UpdatePassword(user.UserId, PasswordHasher.Hash(txtNew.Text));
                Show(pnlOk, "Password updated.");
            }
            catch (Exception ex)
            {
                Show(pnlError, ex.Message);
            }
        }

        private void Show(Panel panel, string message)
        {
            pnlOk.Visible = false;
            pnlError.Visible = false;
            panel.Visible = true;
            panel.Controls.Clear();
            panel.Controls.Add(new Literal { Text = Server.HtmlEncode(message) });
        }
    }
}
