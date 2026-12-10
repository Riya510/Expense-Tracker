<%@ Page Title="Transaction Monitor" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminTransactions.aspx.cs" Inherits="Expensoo.AdminTransactionsPage" %>

<script runat="server">

    protected void Page_Load(object sender, EventArgs e)
    {

    }
</script>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Transaction Monitor</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">Transaction Monitor</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok mb-3" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad mb-3" />

    <!-- Filter Strip -->
    <div class="panel" style="margin-bottom:18px;">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label">Search</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="User, description, category..." />
            </div>
            <div class="col-md-2">
                <label class="form-label">Type</label>
                <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select">
                    <asp:ListItem Text="All Types" Value="All" />
                    <asp:ListItem Text="Income Only" Value="Income" />
                    <asp:ListItem Text="Expense Only" Value="Expense" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label class="form-label">From Date</label>
                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-2">
                <label class="form-label">To Date</label>
                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="btnFilter" runat="server" CssClass="btn-exp flex-grow-1" Text="Apply Filter" OnClick="btnFilter_Click" />
                <asp:Button ID="btnReset" runat="server" CssClass="btn-ghost" Text="Reset" OnClick="btnReset_Click" />
            </div>
        </div>
    </div>

    <!-- Summary Metrics -->
    <div class="tile mb-3" style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:16px;">
        <div>
            <span style="color:var(--muted); font-size:0.85rem; text-transform:uppercase; letter-spacing:0.05em;">Filtered Records: </span>
            <strong style="font-size:1.15rem; color:var(--ink);"><asp:Literal ID="litCount" runat="server" Text="0" /></strong>
        </div>
        <div>
            <span style="color:var(--muted); font-size:0.85rem; text-transform:uppercase; letter-spacing:0.05em;">Total Filtered Volume: </span>
            <strong style="font-size:1.15rem; color:var(--teal);"><asp:Literal ID="litTotalAmount" runat="server" Text="Rs.0.00" /></strong>
        </div>
    </div>

    <!-- Transactions List -->
    <div class="panel">
        <asp:Repeater ID="rptTx" runat="server" OnItemCommand="rptTx_ItemCommand">
            <HeaderTemplate>
                <table class="data">
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>User Name</th>
                            <th>Type</th>
                            <th>Category / Source</th>
                            <th>Date</th>
                            <th>Payment Method</th>
                            <th>Description</th>
                            <th style="text-align:right;">Amount</th>
                            <th style="text-align:center;">Action</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("TransactionId") %></td>
                    <td style="font-weight:600;"><%# Server.HtmlEncode(Convert.ToString(Eval("UserName"))) %></td>
                    <td>
                        <span style='<%# Convert.ToString(Eval("Type")) == "Income" ? "background:rgba(13,122,69,0.15);color:var(--income);" : "background:rgba(180,35,24,0.15);color:var(--expense);" %> font-size:11px; font-weight:700; padding:2px 8px; border-radius:12px;'>
                            <%# Eval("Type") %>
                        </span>
                    </td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryOrSource"))) %></td>
                    <td><%# Convert.ToDateTime(Eval("Date")).ToString("dd/MMM/yyyy") %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
                    <td style="color:var(--muted); font-size:0.88rem;"><%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %></td>
                    <td style="text-align:right;" class='<%# Convert.ToString(Eval("Type")) == "Income" ? "amt-in" : "amt-out" %>'>
                        <%# Expensoo.Money.Format(Convert.ToDecimal(Eval("Amount"))) %>
                    </td>
                    <td style="text-align:center;">
                        <asp:Button ID="btnDeleteTx" runat="server" 
                            CommandName="delete_tx" 
                            CommandArgument='<%# Eval("TransactionId") + ":" + Eval("Type") %>'
                            CssClass="btn-ghost" 
                            style="font-size:0.75rem; min-height:28px; padding:2px 8px; color:var(--expense); border-color:rgba(180,35,24,0.3);"
                            OnClientClick="return confirm('Are you sure you want to remove this transaction record?');"
                            Text="Remove" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Literal ID="litEmpty" runat="server" Text="<div style='color:var(--muted);padding:18px 0;text-align:center;'>No transactions match the selected criteria.</div>" Visible="false" />
    </div>
</asp:Content>
