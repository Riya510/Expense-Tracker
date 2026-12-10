using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminDashboardPage : Page
    {
        protected Panel pnlAlert;
        protected Literal litTotalUsers;
        protected Literal litSystemIncome;
        protected Literal litSystemExpense;
        protected Literal litNetBalance;
        protected Literal litTotalTx;
        protected Repeater rptRecentTx;
        protected Literal litNoTx;
        protected Repeater rptRecentUsers;

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            try
            {
                SystemSnapshot snap = FinanceRepository.AdminGetSystemSnapshot();
                litTotalUsers.Text = snap.TotalUsers.ToString();
                litSystemIncome.Text = Money.Format(snap.TotalSystemIncome);
                litSystemExpense.Text = Money.Format(snap.TotalSystemExpense);
                litNetBalance.Text = Money.Format(snap.NetSystemBalance);
                litTotalTx.Text = snap.TotalTransactions.ToString();

                List<TransactionRecord> recentTx = FinanceRepository.AdminListAllTransactions(null, null, null, null, 7);
                rptRecentTx.DataSource = recentTx;
                rptRecentTx.DataBind();
                rptRecentTx.Visible = recentTx.Count > 0;
                litNoTx.Visible = recentTx.Count == 0;

                List<UserSummaryRecord> users = FinanceRepository.AdminListUsers(null);
                rptRecentUsers.DataSource = users;
                rptRecentUsers.DataBind();
            }
            catch (Exception ex)
            {
                pnlAlert.CssClass = "alert-bad mb-3";
                pnlAlert.Controls.Clear();
                pnlAlert.Controls.Add(new Literal { Text = "Error loading dashboard metrics: " + Server.HtmlEncode(ex.Message) });
                pnlAlert.Visible = true;
            }
        }
    }
}
