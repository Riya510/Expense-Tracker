using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AddExpensePage : Page
    {
        protected HiddenField hfId;
        protected TextBox txtAmount;
        protected TextBox txtDate;
        protected TextBox txtMerchant;
        protected TextBox txtDescription;
        protected DropDownList ddlCategory;
        protected DropDownList ddlPayment;
        protected Literal litMode;
        protected Literal litTotal;
        protected Literal litBalance;
        protected Panel pnlOk;
        protected Panel pnlError;
        protected Repeater rpt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Lookups.BindCategories(ddlCategory, "Expense", "Select category");
                Lookups.BindPayments(ddlPayment, true);
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                    LoadRecord(id);
                BindList();
            }
        }

        protected void Date_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime date;
            args.IsValid = DateTime.TryParse(args.Value, out date);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowError("Validation failed. Nothing was saved. Correct the highlighted fields and re-enter the expense.");
                BindList();
                return;
            }

            decimal amount;
            DateTime date;
            string error;
            if (!ValidateDetails(out amount, out date, out error))
            {
                ShowError(error + " Nothing was saved. Re-enter the expense details.");
                BindList();
                return;
            }

            try
            {
                int? existing = null;
                int parsed;
                if (int.TryParse(hfId.Value, out parsed))
                    existing = parsed;

                int userId = Auth.CurrentUserId.Value;
                int savedId = FinanceRepository.SaveExpense(
                    userId,
                    existing,
                    amount,
                    ddlCategory.SelectedValue,
                    date,
                    ddlPayment.SelectedValue,
                    txtMerchant.Text.Trim(),
                    txtDescription.Text.Trim());

                FinanceSnapshot snap = FinanceRepository.GetSnapshot(userId, DateTime.Today.Year, DateTime.Today.Month);
                string message = "Expense saved (ID " + savedId + "). Total expenses " + Money.Format(snap.TotalExpenses) +
                                 ". Remaining balance " + Money.Format(snap.Balance) + ".";
                if (snap.Overspent)
                    message += " Alert: expenses now exceed income.";
                ShowOk(message);

                hfId.Value = "";
                litMode.Text = "Add expense";
                txtAmount.Text = "";
                txtMerchant.Text = "";
                txtDescription.Text = "";
                ddlCategory.SelectedIndex = 0;
                ddlPayment.SelectedIndex = 0;
                BindList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                BindList();
            }
        }

        protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "edit")
            {
                Response.Redirect("AddExpense.aspx?id=" + id);
                return;
            }

            if (e.CommandName == "delete")
            {
                try
                {
                    int userId = Auth.CurrentUserId.Value;
                    FinanceRepository.DeleteExpense(userId, id);
                    FinanceSnapshot snap = FinanceRepository.GetSnapshot(userId, DateTime.Today.Year, DateTime.Today.Month);
                    ShowOk("Expense deleted. Total expenses " + Money.Format(snap.TotalExpenses) + ". Remaining balance " + Money.Format(snap.Balance) + ".");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
                BindList();
            }
        }

        private bool ValidateDetails(out decimal amount, out DateTime date, out string error)
        {
            amount = 0;
            date = DateTime.Today;
            error = null;

            bool parsed = decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount)
                || decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
            if (!parsed)
            {
                error = "Amount must be numeric.";
                txtAmount.CssClass = "form-control is-invalid";
                return false;
            }
            if (amount <= 0)
            {
                error = "Amount must be greater than zero.";
                txtAmount.CssClass = "form-control is-invalid";
                return false;
            }
            if (string.IsNullOrEmpty(ddlCategory.SelectedValue))
            {
                error = "Category must be selected.";
                ddlCategory.CssClass = "form-select is-invalid";
                return false;
            }
            if (!DateTime.TryParse(txtDate.Text, out date))
            {
                error = "Date must be valid.";
                txtDate.CssClass = "form-control is-invalid";
                return false;
            }
            if (string.IsNullOrEmpty(ddlPayment.SelectedValue))
            {
                error = "Payment method must be selected.";
                ddlPayment.CssClass = "form-select is-invalid";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMerchant.Text))
            {
                error = "Merchant name cannot be empty.";
                txtMerchant.CssClass = "form-control is-invalid";
                return false;
            }
            return true;
        }

        private void LoadRecord(int id)
        {
            ExpenseRecord row = FinanceRepository.GetExpense(Auth.CurrentUserId.Value, id);
            if (row == null)
            {
                ShowError("That expense was not found for your account.");
                return;
            }
            hfId.Value = row.ExpenseId.ToString();
            txtAmount.Text = row.Amount.ToString("0.##", CultureInfo.InvariantCulture);
            txtDate.Text = row.ExpenseDate.ToString("yyyy-MM-dd");
            txtMerchant.Text = row.MerchantName;
            txtDescription.Text = row.Description;
            Lookups.Select(ddlCategory, row.Category);
            Lookups.Select(ddlPayment, row.PaymentMethod);
            litMode.Text = "Edit expense " + row.ExpenseId;
        }

        private void BindList()
        {
            int userId = Auth.CurrentUserId.Value;
            rpt.DataSource = FinanceRepository.ListExpenses(userId, null, null, null, null, null, 12);
            rpt.DataBind();
            decimal income = FinanceRepository.SumIncome(userId, null, null);
            decimal expenses = FinanceRepository.SumExpenses(userId, null, null);
            litTotal.Text = Money.Format(expenses);
            litBalance.Text = Money.Format(income - expenses);
        }

        private void ShowOk(string message) { Show(pnlOk, message); }
        private void ShowError(string message) { Show(pnlError, message); }

        private void Show(Panel panel, string message)
        {
            panel.Visible = true;
            panel.Controls.Clear();
            panel.Controls.Add(new Literal { Text = Server.HtmlEncode(message) });
        }
    }
}
