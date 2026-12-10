using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminUsersPage : Page
    {
        protected Panel pnlOk;
        protected Panel pnlError;
        protected TextBox txtSearch;
        protected Literal litUserCount;
        protected Repeater rptUsers;
        protected Literal litEmpty;

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindUsers();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            pnlOk.Visible = false;
            pnlError.Visible = false;

            if (e.CommandName == "toggle_role")
            {
                try
                {
                    string[] parts = Convert.ToString(e.CommandArgument).Split(':');
                    int targetId = Convert.ToInt32(parts[0]);
                    string currentRole = parts[1];
                    string newRole = currentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "User" : "Admin";

                    if (targetId == Auth.CurrentUserId.Value && newRole != "Admin")
                    {
                        ShowError("You cannot demote your own administrator account.");
                        return;
                    }

                    FinanceRepository.AdminUpdateUserRole(targetId, newRole);
                    ShowOk("User ID " + targetId + " role changed to " + newRole + " successfully.");
                    BindUsers();
                }
                catch (Exception ex)
                {
                    ShowError("Error updating role: " + ex.Message);
                }
            }
            else if (e.CommandName == "delete_user")
            {
                try
                {
                    int targetId = Convert.ToInt32(e.CommandArgument);
                    if (targetId == Auth.CurrentUserId.Value)
                    {
                        ShowError("You cannot delete your own logged-in administrator account.");
                        return;
                    }

                    FinanceRepository.AdminDeleteUser(targetId);
                    ShowOk("User ID " + targetId + " and all related records have been deleted successfully.");
                    BindUsers();
                }
                catch (Exception ex)
                {
                    ShowError("Error deleting user: " + ex.Message);
                }
            }
        }

        private void BindUsers()
        {
            try
            {
                string query = txtSearch.Text.Trim();
                List<UserSummaryRecord> list = FinanceRepository.AdminListUsers(query);
                rptUsers.DataSource = list;
                rptUsers.DataBind();

                litUserCount.Text = list.Count.ToString();
                rptUsers.Visible = list.Count > 0;
                litEmpty.Visible = list.Count == 0;
            }
            catch (Exception ex)
            {
                ShowError("Failed to load users: " + ex.Message);
            }
        }

        private void ShowOk(string msg)
        {
            pnlOk.Visible = true;
            pnlOk.Controls.Clear();
            pnlOk.Controls.Add(new Literal { Text = Server.HtmlEncode(msg) });
        }

        private void ShowError(string msg)
        {
            pnlError.Visible = true;
            pnlError.Controls.Clear();
            pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(msg) });
        }
    }
}
