using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class SiteMaster : MasterPage
    {
        protected Literal litUser;
        protected Literal litBadge;
        protected HyperLink lnkHeaderLogout;
        protected HyperLink navDash;
        protected HyperLink navIncome;
        protected HyperLink navIncomeList;
        protected HyperLink navExpense;
        protected HyperLink navExpenseList;
        protected HyperLink navMonth;
        protected HyperLink navYear;
        protected HyperLink navProfile;

        protected PlaceHolder phAdminNav;
        protected HyperLink navAdminDash;
        protected HyperLink navAdminUsers;
        protected HyperLink navAdminTx;
        protected HyperLink navAdminCat;
        protected HyperLink navAdminReports;
        protected HyperLink navLogout;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string path = Request.AppRelativeCurrentExecutionFilePath.ToLowerInvariant();
            if (path.Contains("/admin"))
                Auth.RequireAdmin(Page);
            else
                Auth.RequireUser(Page);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litUser.Text = Server.HtmlEncode(Auth.CurrentName ?? "");
            if (Auth.IsAdmin)
            {
                litBadge.Text = " <span style='background:#b42318;color:#fff;font-size:10px;font-weight:700;padding:2px 7px;border-radius:12px;margin-left:6px;vertical-align:middle;'>ADMIN</span>";
                if (lnkHeaderLogout != null)
                {
                    lnkHeaderLogout.Visible = true;
                }
            }
            else
            {
                litBadge.Text = "";
                if (lnkHeaderLogout != null)
                {
                    lnkHeaderLogout.Visible = false;
                }
            }

            phAdminNav.Visible = Auth.IsAdmin;
            if (navLogout != null)
            {
                navLogout.NavigateUrl = Auth.IsAdmin ? "~/AdminLogout.aspx" : "~/Logout.aspx";
            }

            string path = Request.AppRelativeCurrentExecutionFilePath.ToLowerInvariant();
            Mark(navDash, path.EndsWith("/dashboard.aspx"));
            Mark(navIncome, path.EndsWith("/addincome.aspx"));
            Mark(navIncomeList, path.EndsWith("/viewincome.aspx"));
            Mark(navExpense, path.EndsWith("/addexpense.aspx"));
            Mark(navExpenseList, path.EndsWith("/viewexpenses.aspx"));
            Mark(navMonth, path.EndsWith("/monthlyreport.aspx"));
            Mark(navYear, path.EndsWith("/yearlyreport.aspx"));
            Mark(navProfile, path.EndsWith("/profile.aspx"));

            if (Auth.IsAdmin)
            {
                Mark(navAdminDash, path.EndsWith("/admindashboard.aspx"));
                Mark(navAdminUsers, path.EndsWith("/adminusers.aspx"));
                Mark(navAdminTx, path.EndsWith("/admintransactions.aspx"));
                Mark(navAdminCat, path.EndsWith("/admincategories.aspx"));
                Mark(navAdminReports, path.EndsWith("/adminreports.aspx"));
                Mark(navLogout, path.EndsWith("/adminlogout.aspx"));
            }
            else
            {
                Mark(navLogout, path.EndsWith("/logout.aspx"));
            }
        }

        private static void Mark(HyperLink link, bool active)
        {
            if (link == null) return;
            link.CssClass = active ? "nav-link-app active" : "nav-link-app";
        }
    }
}
