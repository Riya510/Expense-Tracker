using System;
using System.Globalization;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace Expensoo
{
    public static class Auth
    {
        public static int? CurrentUserId
        {
            get
            {
                if (HttpContext.Current == null || HttpContext.Current.Session == null)
                    return null;
                object value = HttpContext.Current.Session["UserId"];
                if (value == null)
                    return null;
                return Convert.ToInt32(value);
            }
        }

        public static string CurrentName
        {
            get
            {
                if (HttpContext.Current == null || HttpContext.Current.Session == null)
                    return string.Empty;
                return Convert.ToString(HttpContext.Current.Session["FullName"]);
            }
        }

        public static string CurrentEmail
        {
            get
            {
                if (HttpContext.Current == null || HttpContext.Current.Session == null)
                    return string.Empty;
                return Convert.ToString(HttpContext.Current.Session["Email"]);
            }
        }

        public static string CurrentRole
        {
            get
            {
                if (HttpContext.Current == null || HttpContext.Current.Session == null)
                    return "User";
                object role = HttpContext.Current.Session["Role"];
                return role != null ? role.ToString() : "User";
            }
        }

        public static bool IsAdmin
        {
            get
            {
                return string.Equals(CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static void SignIn(int userId, string fullName, string email, string role = "User")
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null)
                return;

            string safeRole = string.IsNullOrEmpty(role) ? "User" : role;
            bool isAdmin = string.Equals(safeRole, "Admin", StringComparison.OrdinalIgnoreCase);

            HttpContext.Current.Session["UserId"] = userId;
            HttpContext.Current.Session["UserID"] = userId;
            HttpContext.Current.Session["FullName"] = fullName;
            HttpContext.Current.Session["UserName"] = fullName;
            HttpContext.Current.Session["Email"] = email;
            HttpContext.Current.Session["Role"] = safeRole;
            HttpContext.Current.Session["UserRole"] = safeRole;
            HttpContext.Current.Session["IsAdmin"] = isAdmin;

            if (HttpContext.Current.Response != null && HttpContext.Current.Response.Cookies != null)
            {
                var roleCookie = new HttpCookie("LastRole", isAdmin ? "Admin" : "User");
                roleCookie.Expires = DateTime.UtcNow.AddHours(12);
                roleCookie.HttpOnly = true;
                HttpContext.Current.Response.Cookies.Add(roleCookie);
            }
        }

        public static void SignOut()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null)
                return;

            if (ctx.Session != null)
            {
                ctx.Session.Clear();
                ctx.Session.Abandon();
            }

            FormsAuthentication.SignOut();

            if (ctx.Response != null && ctx.Response.Cookies != null)
            {
                var sessionCookie = new HttpCookie("ASP.NET_SessionId", "");
                sessionCookie.Expires = DateTime.UtcNow.AddDays(-1);
                sessionCookie.HttpOnly = true;
                ctx.Response.Cookies.Add(sessionCookie);
            }
        }

        public static void PreventBackButtonCache(Page page)
        {
            if (page == null || page.Response == null)
                return;

            HttpContext ctx = HttpContext.Current;
            if (ctx != null && ctx.Items["NoCacheApplied"] != null)
                return;
            if (ctx != null)
                ctx.Items["NoCacheApplied"] = true;

            page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            page.Response.Cache.SetNoStore();
            page.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            page.Response.Cache.SetValidUntilExpires(false);
            page.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            page.Response.AppendHeader("Pragma", "no-cache");
        }

        public static void RequireUser(Page page)
        {
            PreventBackButtonCache(page);
            if (CurrentUserId == null)
            {
                HttpContext ctx = HttpContext.Current;
                if (ctx != null && ctx.Request != null && ctx.Request.Cookies["LastRole"] != null && ctx.Request.Cookies["LastRole"].Value == "Admin")
                {
                    page.Response.Redirect("~/Account/AdminLogin.aspx", true);
                }
                else
                {
                    page.Response.Redirect("~/Account/Login.aspx", true);
                }
            }
        }

        public static void RequireAdmin(Page page)
        {
            PreventBackButtonCache(page);
            if (CurrentUserId == null || !IsAdmin)
            {
                page.Response.Redirect("~/Account/AdminLogin.aspx", true);
            }
        }
    }

    public static class Money
    {
        public static string Format(decimal amount)
        {
            return "Rs." + amount.ToString("N2", new CultureInfo("en-IN"));
        }
    }
}
