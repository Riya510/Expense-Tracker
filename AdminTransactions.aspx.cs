using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminTransactionsPage : Page
    {
        protected Panel pnlOk;
        protected Panel pnlError;
        protected TextBox txtSearch;
        protected DropDownList ddlType;
        protected TextBox txtFrom;
        protected TextBox txtTo;
        protected Literal litCount;
        protected Literal litTotalAmount;
        protected Repeater rptTx;
        protected Literal litEmpty;

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack)
            {
                BindTransactions();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindTransactions();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlType.SelectedIndex = 0;
            txtFrom.Text = "";
            txtTo.Text = "";
            BindTransactions();
        }

        protected void rptTx_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "delete_tx")
            {
                try
                {
                    string[] parts = Convert.ToString(e.CommandArgument).Split(':');
                    int txId = Convert.ToInt32(parts[0]);
                    string type = parts[1];

                    if (type == "Income")
                    {
                        FinanceRepository.DeleteIncome(0, txId);
                    }
                    else
                    {
                        FinanceRepository.DeleteExpense(0, txId);
                    }

                    ShowOk("Transaction " + txId + " (" + type + ") was successfully deleted.");
                    BindTransactions();
                }
                catch (Exception ex)
                {
                    ShowError("Error deleting transaction: " + ex.Message);
                }
            }
        }

        private void BindTransactions()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string type = ddlType.SelectedValue;
                DateTime fromDate, toDate;
                DateTime? from = DateTime.TryParse(txtFrom.Text, out fromDate) ? fromDate : (DateTime?)null;
                DateTime? to = DateTime.TryParse(txtTo.Text, out toDate) ? toDate : (DateTime?)null;

                List<TransactionRecord> list = FinanceRepository.AdminListAllTransactions(search, type, from, to, null);

                decimal total = 0;
                foreach (TransactionRecord t in list)
                {
                    total += t.Amount;
                }

                rptTx.DataSource = list;
                rptTx.DataBind();

                litCount.Text = list.Count.ToString();
                litTotalAmount.Text = Money.Format(total);
                rptTx.Visible = list.Count > 0;
                litEmpty.Visible = list.Count == 0;
            }
            catch (Exception ex)
            {
                ShowError("Error loading transactions: " + ex.Message);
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
