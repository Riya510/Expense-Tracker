using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class ViewIncomePage : Page
    {
        protected Repeater rpt;
        protected Literal litTotal;
        protected Literal litEmpty;
        protected Panel pnlError;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int userId = Auth.CurrentUserId.Value;
                List<IncomeRecord> rows = FinanceRepository.ListIncome(userId, null);
                rpt.DataSource = rows;
                rpt.DataBind();
                rpt.Visible = rows.Count > 0;
                litEmpty.Visible = rows.Count == 0;
                litTotal.Text = Money.Format(FinanceRepository.SumIncome(userId, null, null));
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(ex.Message) });
            }
        }
    }
}
