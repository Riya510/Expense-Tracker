<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewIncome.aspx.cs" Inherits="Expensoo.ViewIncomePage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Income history</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Income history</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="panel">
        <h2>All income</h2>
        <p>Total income: <strong class="amt-in"><asp:Literal ID="litTotal" runat="server" /></strong></p>
        <asp:Repeater ID="rpt" runat="server">
            <HeaderTemplate>
                <table class="data"><thead><tr><th>ID</th><th>Date</th><th>Source</th><th>Method</th><th>Description</th><th>Amount</th><th></th></tr></thead><tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("IncomeId") %></td>
                    <td><%# Eval("IncomeDate", "{0:dd/MMM/yyyy}") %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("Source"))) %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %></td>
                    <td class="amt-in"><%# Expensoo.Money.Format((decimal)Eval("Amount")) %></td>
                    <td><a href="AddIncome.aspx?id=<%# Eval("IncomeId") %>">Edit</a></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Literal ID="litEmpty" runat="server" Visible="false" Text="<p>No income records yet.</p>" />
    </div>
</asp:Content>
