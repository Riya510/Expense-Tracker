<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewExpenses.aspx.cs" Inherits="Expensoo.ViewExpensesPage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Expenses</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Expenses</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="panel">
        <h2>Search and filter</h2>
        <div class="row g-3">
            <div class="col-12 col-md-6 col-lg-3">
                <label class="form-label" for="txtSearch">Search</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Merchant, note, category" />
            </div>
            <div class="col-6 col-md-3 col-lg-2">
                <label class="form-label" for="ddlCategory">Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
            </div>
            <div class="col-6 col-md-3 col-lg-2">
                <label class="form-label" for="ddlPayment">Payment</label>
                <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select" />
            </div>
            <div class="col-6 col-md-4 col-lg-2">
                <label class="form-label" for="txtFrom">From</label>
                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-6 col-md-4 col-lg-2">
                <label class="form-label" for="txtTo">To</label>
                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-12 col-md-4 col-lg-1 d-flex align-items-end">
                <asp:Button ID="btnFilter" runat="server" Text="Apply" CssClass="btn-exp w-100" OnClick="btnFilter_Click" />
            </div>
        </div>
    </div>
    <div class="panel">
        <p>Filtered total: <strong class="amt-out"><asp:Literal ID="litTotal" runat="server" /></strong>
           · Remaining balance: <strong class="amt-bal"><asp:Literal ID="litBalance" runat="server" /></strong></p>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <HeaderTemplate>
                <table class="data"><thead><tr><th>ID</th><th>Date</th><th>Category</th><th>Merchant</th><th>Method</th><th>Amount</th><th></th></tr></thead><tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("ExpenseId") %></td>
                    <td><%# Eval("ExpenseDate", "{0:dd/MMM/yyyy}") %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("MerchantName"))) %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
                    <td class="amt-out"><%# Expensoo.Money.Format((decimal)Eval("Amount")) %></td>
                    <td>
                        <a href="AddExpense.aspx?id=<%# Eval("ExpenseId") %>">Edit</a>
                        <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("ExpenseId") %>' Text="Delete" CssClass="btn-danger-soft" OnClientClick="return confirmDelete();" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Literal ID="litEmpty" runat="server" Visible="false" Text="<p>No expenses match this filter.</p>" />
    </div>
</asp:Content>
