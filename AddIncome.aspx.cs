using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AddIncomePage : Page
    {
        protected HiddenField hfId;
        protected TextBox txtAmount;
        protected TextBox txtDate;
        protected TextBox txtDescription;
        protected DropDownList ddlSource;
        protected DropDownList ddlPayment;
        protected Literal litMode;
        protected Literal litTotal;
        protected Panel pnlOk;
        protected Panel pnlError;
        protected Repeater rpt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Lookups.BindCategories(ddlSource, "Income", "Select income source");
                Lookups.BindPayments(ddlPayment, true);
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                    LoadRecord(id);
                BindList();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowError("Income details are not valid. Correct the form and try again.");
                BindList();
                return;
            }

            decimal amount;
            DateTime date;
            string error;
            if (!TryRead(out amount, out date, out error))
            {
                ShowError(error);
                BindList();
                return;
            }

            try
            {
                int? existing = null;
                int parsed;
                if (int.TryParse(hfId.Value, out parsed))
                    existing = parsed;

                int savedId = FinanceRepository.SaveIncome(
                    Auth.CurrentUserId.Value,
                    existing,
                    amount,
                    ddlSource.SelectedValue,
                    date,
                    ddlPayment.SelectedValue,
                    txtDescription.Text.Trim());

                FinanceSnapshot snap = FinanceRepository.GetSnapshot(Auth.CurrentUserId.Value, DateTime.Today.Year, DateTime.Today.Month);
                ShowOk("Income saved (ID " + savedId + "). Total income " + Money.Format(snap.TotalIncome) + ". Remaining balance " + Money.Format(snap.Balance) + ".");
                hfId.Value = "";
                litMode.Text = "Add income";
                txtAmount.Text = "";
                txtDescription.Text = "";
                ddlSource.SelectedIndex = 0;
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
                Response.Redirect("AddIncome.aspx?id=" + id);
                return;
            }

            if (e.CommandName == "delete")
            {
                try
                {
                    FinanceRepository.DeleteIncome(Auth.CurrentUserId.Value, id);
                    FinanceSnapshot snap = FinanceRepository.GetSnapshot(Auth.CurrentUserId.Value, DateTime.Today.Year, DateTime.Today.Month);
                    ShowOk("Income deleted. Total income " + Money.Format(snap.TotalIncome) + ". Remaining balance " + Money.Format(snap.Balance) + ".");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
                BindList();
            }
        }

        private void LoadRecord(int id)
        {
            IncomeRecord row = FinanceRepository.GetIncome(Auth.CurrentUserId.Value, id);
            if (row == null)
            {
                ShowError("That income record was not found.");
                return;
            }

            hfId.Value = row.IncomeId.ToString();
            txtAmount.Text = row.Amount.ToString("0.##", CultureInfo.InvariantCulture);
            txtDate.Text = row.IncomeDate.ToString("yyyy-MM-dd");
            txtDescription.Text = row.Description;
            Lookups.Select(ddlSource, row.Source);
            Lookups.Select(ddlPayment, row.PaymentMethod);
            litMode.Text = "Edit income " + row.IncomeId;
        }

        private bool TryRead(out decimal amount, out DateTime date, out string error)
        {
            amount = 0;
            date = DateTime.Today;
            error = null;
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount) &&
                !decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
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
            if (string.IsNullOrEmpty(ddlSource.SelectedValue))
            {
                error = "Select an income source.";
                return false;
            }
            if (!DateTime.TryParse(txtDate.Text, out date))
            {
                error = "Enter a valid income date.";
                txtDate.CssClass = "form-control is-invalid";
                return false;
            }
            if (string.IsNullOrEmpty(ddlPayment.SelectedValue))
            {
                error = "Select a payment method.";
                return false;
            }
            return true;
        }

        private void BindList()
        {
            int userId = Auth.CurrentUserId.Value;
            List<IncomeRecord> rows = FinanceRepository.ListIncome(userId, null);
            rpt.DataSource = rows;
            rpt.DataBind();
            litTotal.Text = Money.Format(FinanceRepository.SumIncome(userId, null, null));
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
