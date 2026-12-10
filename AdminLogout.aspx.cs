using System;
using System.Web;
using System.Web.UI;

namespace Expensoo
{
    public partial class AdminLogoutPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.PreventBackButtonCache(this);

            if (Response.Cookies != null)
            {
                var roleCookie = new HttpCookie("LastRole", "Admin");
                roleCookie.Expires = DateTime.UtcNow.AddHours(2);
                roleCookie.HttpOnly = true;
                Response.Cookies.Add(roleCookie);
            }

            Auth.SignOut();
            Response.Redirect("~/Account/AdminLogin.aspx?loggedout=1", true);
        }
    }
}
