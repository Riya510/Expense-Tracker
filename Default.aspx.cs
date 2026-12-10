using System;
using System.Web.UI;

namespace Expensoo
{
    public partial class DefaultPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Auth.CurrentUserId == null)
            {
                Response.Redirect("~/Account/Login.aspx");
            }
            else if (Auth.IsAdmin)
            {
                Response.Redirect("~/AdminDashboard.aspx");
            }
            else
            {
                Response.Redirect("~/Dashboard.aspx");
            }
        }
    }
}
