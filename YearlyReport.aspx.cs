using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public class MonthRow
    {
        public string Name { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Balance { get { return Income - Expense; } }
    }

    public partial class YearlyReportPage : Page
    {
        protected DropDownList ddlYear;
        protected Literal litIncome;
        protected Literal litExpense;
        protected Literal litBalance;
        protected Literal litSave;
        protected Literal litPeak;
        protected Literal litHigh;
        protected Panel pnlOver;
        protected Panel pnlError;
        protected Repeater rpt;
        protected string ChartScript = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int thisYear = DateTime.Today.Year;
                for (int y = thisYear; y >= thisYear - 6; y--)
                    ddlYear.Items.Add(y.ToString());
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
                decimal income = FinanceRepository.SumIncome(userId, year, null);
                decimal expenses = FinanceRepository.SumExpenses(userId, year, null);
                decimal balance = income - expenses;
                litIncome.Text = Money.Format(income);
                litExpense.Text = Money.Format(expenses);
                litBalance.Text = Money.Format(balance);
                litSave.Text = Money.Format(balance > 0 ? balance : 0);
                pnlOver.Visible = expenses > income;

                int peak = FinanceRepository.HighestSpendingMonth(userId, year);
                litPeak.Text = peak == 0 ? "—" : CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(peak);

                ExpenseRecord high = FinanceRepository.HighestExpense(userId, year, null);
                litHigh.Text = high == null ? "—" : Server.HtmlEncode(Money.Format(high.Amount) + " · " + high.Category);

                decimal[] incomeSeries = FinanceRepository.MonthlySeries(userId, year, "income", "income_date");
                decimal[] expenseSeries = FinanceRepository.MonthlySeries(userId, year, "expenses", "expense_date");
                var rows = new List<MonthRow>();
                var labels = new string[12];
                for (int i = 0; i < 12; i++)
                {
                    labels[i] = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames[i];
                    rows.Add(new MonthRow { Name = labels[i], Income = incomeSeries[i], Expense = expenseSeries[i] });
                }
                rpt.DataSource = rows;
                rpt.DataBind();

                List<NamedTotal> categories = FinanceRepository.ExpenseByCategory(userId, year, null);
                var catLabels = new List<string>();
                var catValues = new List<decimal>();
                foreach (NamedTotal row in categories)
                {
                    catLabels.Add(row.Name);
                    catValues.Add(row.Total);
                }

                ChartScript = JsonUtil.Serialize(new object[]
                {
                    new {
                        id = "chartMonths",
                        type = "bar",
                        data = new {
                            labels,
                            datasets = new object[] {
                                new { label = "Income", data = incomeSeries, backgroundColor = "#0d7a45" },
                                new { label = "Expenses", data = expenseSeries, backgroundColor = "#b42318" }
                            }
                        }
                    },
                    new {
                        id = "chartLine",
                        type = "line",
                        data = new {
                            labels,
                            datasets = new object[] {
                                new { label = "Expenses", data = expenseSeries, borderColor = "#b42318", tension = 0.25 }
                            }
                        }
                    },
                    new {
                        id = "chartCat",
                        type = "doughnut",
                        data = new {
                            labels = catLabels,
                            datasets = new object[] { new { data = catValues, backgroundColor = new[] { "#0f6e68", "#e2b15a", "#1a5fad", "#b42318", "#6b8f71", "#c47b4a", "#35524a", "#3d5a80", "#7a8b4a", "#9c4a3c", "#4c6b7a", "#d17a22", "#8d6a9f" } } }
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
