using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public partial class DashboardPage : Page
    {
        protected Literal litIncome;
        protected Literal litExpense;
        protected Literal litBalance;
        protected Literal litMonth;
        protected Literal litYear;
        protected Literal litSavings;
        protected Literal litNoIncome;
        protected Literal litNoExpense;
        protected Panel pnlOver;
        protected Panel pnlError;
        protected Repeater rptIncome;
        protected Repeater rptExpenses;
        protected string ChartScript = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            int userId = Auth.CurrentUserId.Value;
            int year = DateTime.Today.Year;
            int month = DateTime.Today.Month;
            try
            {
                FinanceSnapshot snap = FinanceRepository.GetSnapshot(userId, year, month);
                litIncome.Text = Money.Format(snap.TotalIncome);
                litExpense.Text = Money.Format(snap.TotalExpenses);
                litBalance.Text = Money.Format(snap.Balance);
                litMonth.Text = Money.Format(snap.MonthlyExpenses);
                litYear.Text = Money.Format(snap.YearlyExpenses);
                litSavings.Text = Money.Format(snap.Savings);
                pnlOver.Visible = snap.Overspent;

                List<IncomeRecord> income = FinanceRepository.ListIncome(userId, 6);
                List<ExpenseRecord> expenses = FinanceRepository.ListExpenses(userId, null, null, null, null, null, 6);
                rptIncome.DataSource = income;
                rptIncome.DataBind();
                rptExpenses.DataSource = expenses;
                rptExpenses.DataBind();
                litNoIncome.Visible = income.Count == 0;
                litNoExpense.Visible = expenses.Count == 0;
                rptIncome.Visible = income.Count > 0;
                rptExpenses.Visible = expenses.Count > 0;

                decimal[] incomeSeries = FinanceRepository.MonthlySeries(userId, year, "income", "income_date");
                decimal[] expenseSeries = FinanceRepository.MonthlySeries(userId, year, "expenses", "expense_date");
                List<NamedTotal> categories = FinanceRepository.ExpenseByCategory(userId, year, null);
                string[] months = CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames;
                var labels = new string[12];
                for (int i = 0; i < 12; i++)
                    labels[i] = months[i];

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
                        id = "chartCompare",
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
                        id = "chartCategory",
                        type = "doughnut",
                        data = new {
                            labels = catLabels,
                            datasets = new object[] {
                                new { data = catValues, backgroundColor = new[] { "#0f6e68", "#e2b15a", "#1a5fad", "#b42318", "#6b8f71", "#c47b4a", "#35524a", "#8d6a9f", "#d17a22", "#3d5a80", "#7a8b4a", "#9c4a3c", "#4c6b7a" } }
                            }
                        }
                    },
                    new {
                        id = "chartMonthly",
                        type = "line",
                        data = new {
                            labels,
                            datasets = new object[] {
                                new { label = "Monthly expenses", data = expenseSeries, borderColor = "#b42318", backgroundColor = "rgba(180,35,24,0.15)", fill = true, tension = 0.25 }
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                pnlError.Controls.Add(new Literal { Text = Server.HtmlEncode(ex.Message) });
            }
        }
    }
}
