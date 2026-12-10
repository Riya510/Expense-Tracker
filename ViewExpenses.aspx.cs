using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class ViewExpensesPage : Page
    {
        protected TextBox txtSearch;
        protected TextBox txtFrom;
        protected TextBox txtTo;
        protected DropDownList ddlCategory;
        protected DropDownList ddlPayment;
        protected Repeater rpt;
        protected Literal litTotal;
        protected Literal litBalance;
        protected Literal litEmpty;
        protected Panel pnlOk;
        protected Panel pnlError;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Lookups.BindCategories(ddlCategory, "Expense", "All categories");
                ddlCategory.Items[0].Text = "All categories";
                Lookups.BindPayments(ddlPayment, true);
                ddlPayment.Items[0].Text = "All methods";
                ddlPayment.Items[0].Value = "";
                BindList();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindList();
        }

        protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "delete")
                return;
            try
            {
                int userId = Auth.CurrentUserId.Value;
                FinanceRepository.DeleteExpense(userId, Convert.ToInt32(e.CommandArgument));
                FinanceSnapshot snap = FinanceRepository.GetSnapshot(userId, DateTime.Today.Year, DateTime.Today.Month);
                pnlOk.Visible = true;
                pnlOk.Controls.Clear();
                pnlOk.Controls.Add(new Literal
                {
                    Text = Server.HtmlEncode("Expense deleted. Total expenses " + Money.Format(snap.TotalExpenses) + ". Remaining balance " + Money.Format(snap.Balance) + ".")
                });
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(ex.Message) });
            }
            BindList();
        }

        private void BindList()
        {
            int userId = Auth.CurrentUserId.Value;
            DateTime fromDate;
            DateTime toDate;
            DateTime? from = DateTime.TryParse(txtFrom.Text, out fromDate) ? fromDate : (DateTime?)null;
            DateTime? to = DateTime.TryParse(txtTo.Text, out toDate) ? toDate : (DateTime?)null;
            List<ExpenseRecord> rows = FinanceRepository.ListExpenses(
                userId,
                txtSearch.Text.Trim(),
                ddlCategory.SelectedValue,
                ddlPayment.SelectedValue,
                from,
                to,
                null);

            decimal filtered = 0;
            foreach (ExpenseRecord row in rows)
                filtered += row.Amount;

            rpt.DataSource = rows;
            rpt.DataBind();
            rpt.Visible = rows.Count > 0;
            litEmpty.Visible = rows.Count == 0;
            litTotal.Text = Money.Format(filtered);
            decimal income = FinanceRepository.SumIncome(userId, null, null);
            decimal expenses = FinanceRepository.SumExpenses(userId, null, null);
            litBalance.Text = Money.Format(income - expenses);
        }
    }
}
