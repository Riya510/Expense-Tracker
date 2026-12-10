using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class LogoutPage : Page
    {
        protected Button btnYesLogout;
        protected Button btnCancel;

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireUser(this);
        }

        protected void btnYesLogout_Click(object sender, EventArgs e)
        {
            Auth.PreventBackButtonCache(this);
            Auth.SignOut();
            Response.Redirect("~/Account/Login.aspx?loggedout=1", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Dashboard.aspx", true);
        }
    }
}
