<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="YearlyReport.aspx.cs" Inherits="Expensoo.YearlyReportPage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Yearly report</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Yearly report</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="panel">
        <div class="row g-3 align-items-end">
            <div class="col-md-3">
                <label class="form-label" for="ddlYear">Year</label>
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnGo" runat="server" Text="View year" CssClass="btn-exp" OnClick="btnGo_Click" />
            </div>
        </div>
    </div>
    <asp:Panel ID="pnlOver" runat="server" Visible="false" CssClass="alert-over">Yearly expenses exceed yearly income.</asp:Panel>
    <section class="stat-grid">
        <article class="tile income"><div class="label">Yearly income</div><div class="value"><asp:Literal ID="litIncome" runat="server" /></div></article>
        <article class="tile expense"><div class="label">Yearly expenses</div><div class="value"><asp:Literal ID="litExpense" runat="server" /></div></article>
        <article class="tile balance"><div class="label">Remaining balance</div><div class="value"><asp:Literal ID="litBalance" runat="server" /></div></article>
        <article class="tile balance"><div class="label">Yearly savings</div><div class="value"><asp:Literal ID="litSave" runat="server" /></div></article>
        <article class="tile expense"><div class="label">Highest spending month</div><div class="value" style="font-size:1.45rem;"><asp:Literal ID="litPeak" runat="server" /></div></article>
        <article class="tile expense"><div class="label">Highest expense</div><div class="value" style="font-size:1.2rem;"><asp:Literal ID="litHigh" runat="server" /></div></article>
    </section>
    <div class="panel">
        <h2>Monthly income and expense</h2>
        <div class="chart-box"><canvas id="chartMonths"></canvas></div>
    </div>
    <section class="chart-grid">
        <div class="panel"><h2>Expense trend</h2><div class="chart-box"><canvas id="chartLine"></canvas></div></div>
        <div class="panel"><h2>Category-wise yearly expenses</h2><div class="chart-box"><canvas id="chartCat"></canvas></div></div>
    </section>
    <div class="panel">
        <h3>Month by month</h3>
        <asp:Repeater ID="rpt" runat="server">
            <HeaderTemplate><table class="data"><thead><tr><th>Month</th><th>Income</th><th>Expenses</th><th>Balance</th></tr></thead><tbody></HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td class="amt-in"><%# Expensoo.Money.Format((decimal)Eval("Income")) %></td>
                    <td class="amt-out"><%# Expensoo.Money.Format((decimal)Eval("Expense")) %></td>
                    <td class="amt-bal"><%# Expensoo.Money.Format((decimal)Eval("Balance")) %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>
    <script>window.expensooCharts = <%= ChartScript %>;</script>
</asp:Content>
