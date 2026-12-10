using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminCategoriesPage : Page
    {
        protected Panel pnlOk;
        protected Panel pnlError;
        protected TextBox txtCategoryName;
        protected DropDownList ddlCategoryType;
        protected Literal litCatCount;
        protected Repeater rptCategories;

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                string name = txtCategoryName.Text.Trim();
                string type = ddlCategoryType.SelectedValue;

                bool added = FinanceRepository.AddCategory(name, type);
                if (added)
                {
                    ShowOk("Category '" + name + "' (" + type + ") was added successfully.");
                    txtCategoryName.Text = "";
                    BindCategories();
                }
                else
                {
                    ShowError("A category named '" + name + "' already exists under " + type + ".");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error adding category: " + ex.Message);
            }
        }

        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "delete_cat")
            {
                try
                {
                    int catId = Convert.ToInt32(e.CommandArgument);
                    FinanceRepository.DeleteCategory(catId);
                    ShowOk("Category #" + catId + " was removed.");
                    BindCategories();
                }
                catch (Exception ex)
                {
                    ShowError("Error deleting category: " + ex.Message);
                }
            }
        }

        private void BindCategories()
        {
            try
            {
                List<CategoryRecord> list = FinanceRepository.ListCategories();
                rptCategories.DataSource = list;
                rptCategories.DataBind();
                litCatCount.Text = list.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowError("Error loading categories: " + ex.Message);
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
