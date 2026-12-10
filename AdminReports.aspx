<%@ Page Title="Admin Reports & Analytics" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminReports.aspx.cs" Inherits="Expensoo.AdminReportsPage" %>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Reports & Analytics</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">System Reports & Analytics</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Filter Bar -->
    <div class="panel" style="margin-bottom:18px;">
        <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px;">
            <div style="display:flex; align-items:center; gap:10px;">
                <label class="form-label" style="margin:0; font-weight:600;">Analysis Year:</label>
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" style="width:130px;" />
            </div>
            <div style="color:var(--muted); font-size:0.9rem;">
                Cross-system aggregation for all users.
            </div>
        </div>
    </div>

    <!-- Annual Summary Strip -->
    <div class="stat-grid" style="grid-template-columns: repeat(4, minmax(0, 1fr));">
        <div class="tile income">
            <div class="label">Annual System Income</div>
            <div class="value"><asp:Literal ID="litYearIncome" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile expense">
            <div class="label">Annual System Expenses</div>
            <div class="value"><asp:Literal ID="litYearExpense" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile balance">
            <div class="label">Annual Net Balance</div>
            <div class="value"><asp:Literal ID="litYearBalance" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile">
            <div class="label">Peak Spending Month</div>
            <div class="value" style="color:var(--gold);"><asp:Literal ID="litPeakMonth" runat="server" Text="N/A" /></div>
        </div>
    </div>

    <!-- Charts Split -->
    <div class="chart-grid">
        <div class="panel">
            <h2>Monthly Cash Flow Comparison (<asp:Literal ID="litChartYear" runat="server" />)</h2>
            <div class="chart-box" style="height:320px;">
                <canvas id="chartAdminMonthly"></canvas>
            </div>
        </div>
        <div class="panel">
            <h2>Expense Category Distribution</h2>
            <div class="chart-box" style="height:320px;">
                <canvas id="chartAdminCat"></canvas>
            </div>
        </div>
    </div>

    <!-- Tables Split -->
    <div class="split">
        <div class="panel">
            <h2>Category-Wise Expense Breakdown</h2>
            <asp:Repeater ID="rptCategories" runat="server">
                <HeaderTemplate>
                    <table class="data">
                        <thead>
                            <tr>
                                <th>Category</th>
                                <th style="text-align:right;">Total Volume</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td style="font-weight:600;"><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></td>
                        <td style="text-align:right;" class="amt-out"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("Total"))) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <asp:Literal ID="litNoCat" runat="server" Text="<div style='color:var(--muted);padding:14px 0;'>No expenses found for this year.</div>" Visible="false" />
        </div>

        <div class="panel">
            <h2>Top Active User Accounts</h2>
            <asp:Repeater ID="rptTopUsers" runat="server">
                <HeaderTemplate>
                    <table class="data">
                        <thead>
                            <tr>
                                <th>User</th>
                                <th style="text-align:center;">Tx Count</th>
                                <th style="text-align:right;">Total Expenses</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <div style="font-weight:600;"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></div>
                            <div style="font-size:0.8rem; color:var(--muted);"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></div>
                        </td>
                        <td style="text-align:center;"><%# Eval("TransactionCount") %></td>
                        <td style="text-align:right;" class="amt-out"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("TotalExpense"))) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>

    <script>
        window.expensooCharts = <%= ChartScript %>;
    </script>
</asp:Content>
