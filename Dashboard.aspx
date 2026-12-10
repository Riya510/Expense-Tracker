<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Expensoo.DashboardPage" %>

<script runat="server">

    protected void Page_Load(object sender, EventArgs e)
    {

    }
</script>
<asp:Content ID="Title" ContentPlaceHolderID="TitleContent" runat="server">Dashboard</asp:Content>
<asp:Content ID="Heading" ContentPlaceHolderID="HeadingContent" runat="server">Dashboard</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOver" runat="server" Visible="false" CssClass="alert-over">
        Expenses are higher than income. Remaining balance is negative.
    </asp:Panel>
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <section class="stat-grid">
        <article class="tile income"><div class="label">Total income</div><div class="value"><asp:Literal ID="litIncome" runat="server" Text="Rs.0.00" /></div></article>
        <article class="tile expense"><div class="label">Total expenses</div><div class="value"><asp:Literal ID="litExpense" runat="server" Text="Rs.0.00" /></div></article>
        <article class="tile balance"><div class="label">Remaining balance</div><div class="value"><asp:Literal ID="litBalance" runat="server" Text="Rs.0.00" /></div></article>
        <article class="tile expense"><div class="label">Monthly expenses</div><div class="value"><asp:Literal ID="litMonth" runat="server" Text="Rs.0.00" /></div></article>
        <article class="tile expense"><div class="label">Yearly expenses</div><div class="value"><asp:Literal ID="litYear" runat="server" Text="Rs.0.00" /></div></article>
        <article class="tile balance"><div class="label">Total savings</div><div class="value"><asp:Literal ID="litSavings" runat="server" Text="Rs.0.00" /></div></article>
    </section>
    <section class="chart-grid">
        <div class="panel">
            <h2>Income versus expense</h2>
            <div class="chart-box"><canvas id="chartCompare"></canvas></div>
        </div>
        <div class="panel">
            <h2>Category spending</h2>
            <div class="chart-box"><canvas id="chartCategory"></canvas></div>
        </div>
    </section>
    <div class="panel">
        <h2>Monthly expenses this year</h2>
        <div class="chart-box"><canvas id="chartMonthly"></canvas></div>
    </div>
    <section class="split">
        <div class="panel">
            <h3>Recent income</h3>
            <asp:Repeater ID="rptIncome" runat="server">
                <HeaderTemplate><table class="data"><thead><tr><th>Date</th><th>Source</th><th>Amount</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("IncomeDate", "{0:dd/MMM/yyyy}") %></td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Source"))) %></td>
                        <td class="amt-in"><%# Expensoo.Money.Format((decimal)Eval("Amount")) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
            <asp:Literal ID="litNoIncome" runat="server" Visible="false" Text="<p>No income yet. Start by entering income.</p>" />
        </div>
        <div class="panel">
            <h3>Recent expenses</h3>
            <asp:Repeater ID="rptExpenses" runat="server">
                <HeaderTemplate><table class="data"><thead><tr><th>Date</th><th>Category</th><th>Amount</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ExpenseDate", "{0:dd/MMM/yyyy}") %></td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %></td>
                        <td class="amt-out"><%# Expensoo.Money.Format((decimal)Eval("Amount")) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
            <asp:Literal ID="litNoExpense" runat="server" Visible="false" Text="<p>No expenses yet.</p>" />
        </div>
    </section>
    <script>window.expensooCharts = <%= ChartScript %>;</script>
</asp:Content>
