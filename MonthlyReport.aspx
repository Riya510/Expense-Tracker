<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MonthlyReport.aspx.cs" Inherits="Expensoo.MonthlyReportPage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Monthly report</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Monthly report</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="panel">
        <div class="row g-3 align-items-end">
            <div class="col-md-3">
                <label class="form-label" for="ddlMonth">Month</label>
                <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="ddlYear">Year</label>
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnGo" runat="server" Text="View report" CssClass="btn-exp" OnClick="btnGo_Click" />
            </div>
        </div>
    </div>
    <asp:Panel ID="pnlOver" runat="server" Visible="false" CssClass="alert-over">Expenses exceed income for this month.</asp:Panel>
    <section class="stat-grid">
        <article class="tile income"><div class="label">Total income</div><div class="value"><asp:Literal ID="litIncome" runat="server" /></div></article>
        <article class="tile expense"><div class="label">Total expenses</div><div class="value"><asp:Literal ID="litExpense" runat="server" /></div></article>
        <article class="tile balance"><div class="label">Remaining balance</div><div class="value"><asp:Literal ID="litBalance" runat="server" /></div></article>
    </section>
    <section class="stat-grid">
        <article class="tile expense"><div class="label">Highest expense</div><div class="value" style="font-size:1.35rem;"><asp:Literal ID="litHigh" runat="server" /></div></article>
        <article class="tile balance"><div class="label">Average daily spending</div><div class="value" style="font-size:1.35rem;"><asp:Literal ID="litAvg" runat="server" /></div></article>
        <article class="tile income"><div class="label">Savings</div><div class="value" style="font-size:1.35rem;"><asp:Literal ID="litSave" runat="server" /></div></article>
    </section>
    <section class="chart-grid">
        <div class="panel"><h2>Daily expenses</h2><div class="chart-box"><canvas id="chartDaily"></canvas></div></div>
        <div class="panel"><h2>Category split</h2><div class="chart-box"><canvas id="chartCat"></canvas></div></div>
    </section>
    <div class="panel">
        <h2>Income versus expense</h2>
        <div class="chart-box"><canvas id="chartBar"></canvas></div>
    </div>
    <div class="split">
        <div class="panel">
            <h3>Category-wise expenses</h3>
            <asp:Repeater ID="rptCat" runat="server">
                <HeaderTemplate><table class="data"><thead><tr><th>Category</th><th>Total</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></td>
                        <td class="amt-out"><%# Expensoo.Money.Format((decimal)Eval("Total")) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
        <div class="panel">
            <h3>Daily expense details</h3>
            <asp:Repeater ID="rptDay" runat="server">
                <HeaderTemplate><table class="data"><thead><tr><th>Date</th><th>Total</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></td>
                        <td class="amt-out"><%# Expensoo.Money.Format((decimal)Eval("Total")) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
    <script>window.expensooCharts = <%= ChartScript %>;</script>
</asp:Content>
