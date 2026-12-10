<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="Expensoo.AdminDashboardPage" %>

<script runat="server">

    protected void Page_Load(object sender, EventArgs e)
    {

    }
</script>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Admin Dashboard</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">Admin Dashboard</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert-ok mb-3" />

    <!-- System KPI Summary Cards -->
    <div class="stat-grid stat-grid-5">
        <div class="tile">
            <div class="label">Total Users</div>
            <div class="value" style="color:var(--ink);"><asp:Literal ID="litTotalUsers" runat="server" Text="0" /></div>
        </div>
        <div class="tile income">
            <div class="label">System Income</div>
            <div class="value"><asp:Literal ID="litSystemIncome" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile expense">
            <div class="label">System Expenses</div>
            <div class="value"><asp:Literal ID="litSystemExpense" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile balance">
            <div class="label">Net Balance</div>
            <div class="value"><asp:Literal ID="litNetBalance" runat="server" Text="Rs.0.00" /></div>
        </div>
        <div class="tile">
            <div class="label">Transactions</div>
            <div class="value" style="color:var(--gold);"><asp:Literal ID="litTotalTx" runat="server" Text="0" /></div>
        </div>
    </div>

    <!-- Quick Navigation Bar -->
    <div class="panel" style="padding:14px 18px; margin-bottom:18px;">
        <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:10px;">
            <div style="font-weight:600; color:var(--ink);">Admin Control Actions:</div>
            <div style="display:flex; gap:10px; flex-wrap:wrap;">
                <asp:HyperLink runat="server" NavigateUrl="~/AdminUsers.aspx" CssClass="btn-ghost" Text="Manage Users" />
                <asp:HyperLink runat="server" NavigateUrl="~/AdminTransactions.aspx" CssClass="btn-ghost" Text="Monitor Transactions" />
                <asp:HyperLink runat="server" NavigateUrl="~/AdminCategories.aspx" CssClass="btn-ghost" Text="Manage System Data" />
                <asp:HyperLink runat="server" NavigateUrl="~/AdminReports.aspx" CssClass="btn-ghost" Text="Reports & Analytics" />
                <asp:HyperLink runat="server" NavigateUrl="~/Dashboard.aspx" CssClass="btn-exp" Text="Go to User View" />
            </div>
        </div>
    </div>

    <!-- Split view for Recent System Activity -->
    <div class="split">
        <!-- Recent Transactions -->
        <div class="panel">
            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:10px;">
                <h2 style="margin:0;">Recent System Transactions</h2>
                <asp:HyperLink runat="server" NavigateUrl="~/AdminTransactions.aspx" CssClass="btn-ghost" style="font-size:0.8rem; min-height:30px; padding:2px 10px;" Text="View all" />
            </div>
            <asp:Repeater ID="rptRecentTx" runat="server">
                <HeaderTemplate>
                    <table class="data">
                        <thead>
                            <tr>
                                <th>User</th>
                                <th>Type</th>
                                <th>Details</th>
                                <th>Date</th>
                                <th style="text-align:right;">Amount</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td style="font-weight:500;"><%# Server.HtmlEncode(Convert.ToString(Eval("UserName"))) %></td>
                        <td>
                            <span style='<%# Convert.ToString(Eval("Type")) == "Income" ? "background:rgba(13,122,69,0.15);color:var(--income);" : "background:rgba(180,35,24,0.15);color:var(--expense);" %> font-size:11px; font-weight:700; padding:2px 6px; border-radius:6px;'>
                                <%# Eval("Type") %>
                            </span>
                        </td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryOrSource"))) %></td>
                        <td><%# Convert.ToDateTime(Eval("Date")).ToString("dd/MMM/yyyy") %></td>
                        <td style="text-align:right;" class='<%# Convert.ToString(Eval("Type")) == "Income" ? "amt-in" : "amt-out" %>'>
                            <%# Expensoo.Money.Format(Convert.ToDecimal(Eval("Amount"))) %>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <asp:Literal ID="litNoTx" runat="server" Text="<div style='color:var(--muted);padding:14px 0;'>No transactions recorded yet in the system.</div>" Visible="false" />
        </div>

        <!-- Registered Users -->
        <div class="panel">
            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:10px;">
                <h2 style="margin:0;">Registered Users</h2>
                <asp:HyperLink runat="server" NavigateUrl="~/AdminUsers.aspx" CssClass="btn-ghost" style="font-size:0.8rem; min-height:30px; padding:2px 10px;" Text="Manage all" />
            </div>
            <asp:Repeater ID="rptRecentUsers" runat="server">
                <HeaderTemplate>
                    <table class="data">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Email</th>
                                <th>Role</th>
                                <th>Tx Count</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td style="font-weight:500;"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></td>
                        <td style="color:var(--muted);"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
                        <td>
                            <span style='<%# Convert.ToString(Eval("Role")) == "Admin" ? "background:rgba(180,35,24,0.15);color:var(--expense);" : "background:rgba(26,95,173,0.15);color:var(--balance);" %> font-size:11px; font-weight:700; padding:2px 6px; border-radius:6px;'>
                                <%# Eval("Role") %>
                            </span>
                        </td>
                        <td><%# Eval("TransactionCount") %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
