using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class MonthlyReportPage : Page
    {
        protected DropDownList ddlMonth;
        protected DropDownList ddlYear;
        protected Literal litIncome;
        protected Literal litExpense;
        protected Literal litBalance;
        protected Literal litHigh;
        protected Literal litAvg;
        protected Literal litSave;
        protected Panel pnlOver;
        protected Panel pnlError;
        protected Repeater rptCat;
        protected Repeater rptDay;
        protected string ChartScript = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                for (int m = 1; m <= 12; m++)
                    ddlMonth.Items.Add(new ListItem(CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m), m.ToString()));
                int thisYear = DateTime.Today.Year;
                for (int y = thisYear; y >= thisYear - 6; y--)
                    ddlYear.Items.Add(y.ToString());
                ddlMonth.SelectedValue = DateTime.Today.Month.ToString();
                ddlYear.SelectedValue = thisYear.ToString();
            }
            LoadReport();
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                int userId = Auth.CurrentUserId.Value;
                int year = int.Parse(ddlYear.SelectedValue);
                int month = int.Parse(ddlMonth.SelectedValue);
                decimal income = FinanceRepository.SumIncome(userId, year, month);
                decimal expenses = FinanceRepository.SumExpenses(userId, year, month);
                decimal balance = income - expenses;
                litIncome.Text = Money.Format(income);
                litExpense.Text = Money.Format(expenses);
                litBalance.Text = Money.Format(balance);
                litSave.Text = Money.Format(balance > 0 ? balance : 0);
                pnlOver.Visible = expenses > income;

                int days = DateTime.DaysInMonth(year, month);
                litAvg.Text = Money.Format(days == 0 ? 0 : expenses / days);

                ExpenseRecord high = FinanceRepository.HighestExpense(userId, year, month);
                litHigh.Text = high == null
                    ? "—"
                    : Server.HtmlEncode(Money.Format(high.Amount) + " · " + high.Category);

                List<NamedTotal> categories = FinanceRepository.ExpenseByCategory(userId, year, month);
                List<NamedTotal> daily = FinanceRepository.DailyExpenses(userId, year, month);
                rptCat.DataSource = categories;
                rptCat.DataBind();
                rptDay.DataSource = daily;
                rptDay.DataBind();

                var catLabels = new List<string>();
                var catValues = new List<decimal>();
                foreach (NamedTotal row in categories)
                {
                    catLabels.Add(row.Name);
                    catValues.Add(row.Total);
                }
                var dayLabels = new List<string>();
                var dayValues = new List<decimal>();
                foreach (NamedTotal row in daily)
                {
                    dayLabels.Add(row.Name);
                    dayValues.Add(row.Total);
                }

                ChartScript = JsonUtil.Serialize(new object[]
                {
                    new {
                        id = "chartDaily",
                        type = "line",
                        data = new {
                            labels = dayLabels,
                            datasets = new object[] { new { label = "Daily expenses", data = dayValues, borderColor = "#b42318", tension = 0.2 } }
                        }
                    },
                    new {
                        id = "chartCat",
                        type = "doughnut",
                        data = new {
                            labels = catLabels,
                            datasets = new object[] { new { data = catValues, backgroundColor = new[] { "#0f6e68", "#e2b15a", "#1a5fad", "#b42318", "#6b8f71", "#c47b4a", "#35524a", "#3d5a80", "#7a8b4a", "#9c4a3c", "#4c6b7a", "#d17a22", "#8d6a9f" } } }
                        }
                    },
                    new {
                        id = "chartBar",
                        type = "bar",
                        data = new {
                            labels = new[] { "Income", "Expenses", "Balance" },
                            datasets = new object[] { new { label = "Month", data = new[] { income, expenses, balance }, backgroundColor = new[] { "#0d7a45", "#b42318", "#1a5fad" } } }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlError.Controls.Clear();
                pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(ex.Message) });
            }
        }
    }
}
