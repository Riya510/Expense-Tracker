using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class AdminReportsPage : Page
    {
        protected DropDownList ddlYear;
        protected Literal litYearIncome;
        protected Literal litYearExpense;
        protected Literal litYearBalance;
        protected Literal litPeakMonth;
        protected Literal litChartYear;
        protected Repeater rptCategories;
        protected Literal litNoCat;
        protected Repeater rptTopUsers;
        protected string ChartScript = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack)
            {
                int currentYear = DateTime.Today.Year;
                for (int y = currentYear; y >= currentYear - 5; y--)
                {
                    ddlYear.Items.Add(new ListItem(y.ToString(), y.ToString()));
                }
                LoadReport();
            }
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            int year = int.Parse(ddlYear.SelectedValue);
            litChartYear.Text = year.ToString();

            decimal income = FinanceRepository.SumIncome(0, year, null);
            decimal expense = FinanceRepository.SumExpenses(0, year, null);
            litYearIncome.Text = Money.Format(income);
            litYearExpense.Text = Money.Format(expense);
            litYearBalance.Text = Money.Format(income - expense);

            int peakMonth = FinanceRepository.HighestSpendingMonth(0, year);
            if (peakMonth >= 1 && peakMonth <= 12)
            {
                litPeakMonth.Text = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(peakMonth);
            }
            else
            {
                litPeakMonth.Text = "None";
            }

            // Monthly series across system
            decimal[] incomeSeries = FinanceRepository.MonthlySeries(0, year, "income", "income_date");
            decimal[] expenseSeries = FinanceRepository.MonthlySeries(0, year, "expenses", "expense_date");

            // Category breakdown across system
            List<NamedTotal> categories = FinanceRepository.ExpenseByCategory(0, year, null);
            rptCategories.DataSource = categories;
            rptCategories.DataBind();
            rptCategories.Visible = categories.Count > 0;
            litNoCat.Visible = categories.Count == 0;

            // Top users
            List<UserSummaryRecord> topUsers = FinanceRepository.AdminListUsers(null);
            rptTopUsers.DataSource = topUsers;
            rptTopUsers.DataBind();

            // Build Chart.js payload
            string[] months = CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames;
            var monthLabels = new string[12];
            for (int i = 0; i < 12; i++)
                monthLabels[i] = months[i];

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
                    id = "chartAdminMonthly",
                    type = "bar",
                    data = new {
                        labels = monthLabels,
                        datasets = new object[] {
                            new { label = "System Income", data = incomeSeries, backgroundColor = "#0d7a45" },
                            new { label = "System Expenses", data = expenseSeries, backgroundColor = "#b42318" }
                        }
                    }
                },
                new {
                    id = "chartAdminCat",
                    type = "doughnut",
                    data = new {
                        labels = catLabels,
                        datasets = new object[] {
                            new { data = catValues, backgroundColor = new[] { "#0f6e68", "#e2b15a", "#1a5fad", "#b42318", "#6b8f71", "#c47b4a", "#35524a", "#8d6a9f", "#d17a22", "#3d5a80", "#7a8b4a", "#9c4a3c" } }
                        }
                    }
                }
            });
        }
    }
}
