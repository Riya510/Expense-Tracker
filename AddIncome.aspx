<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddIncome.aspx.cs" Inherits="Expensoo.AddIncomePage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Enter income</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Enter income</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="split">
        <div class="panel">
            <h2><asp:Literal ID="litMode" runat="server" Text="Add income" /></h2>
            <asp:HiddenField ID="hfId" runat="server" />
            <div class="mb-3">
                <label class="form-label" for="txtAmount">Income amount (Rs.)</label>
                <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvIncAmount" runat="server" ControlToValidate="txtAmount" CssClass="validator" Display="Dynamic" ErrorMessage="Amount is required." ValidationGroup="income" />
                <asp:CompareValidator ID="cvIncAmountType" runat="server" ControlToValidate="txtAmount" Operator="DataTypeCheck" Type="Double" CssClass="validator" Display="Dynamic" ErrorMessage="Amount must be numeric." ValidationGroup="income" />
                <asp:CompareValidator ID="cvIncAmountPositive" runat="server" ControlToValidate="txtAmount" Operator="GreaterThan" ValueToCompare="0" Type="Double" CssClass="validator" Display="Dynamic" ErrorMessage="Amount must be greater than zero." ValidationGroup="income" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="ddlSource">Income source</label>
                <asp:DropDownList ID="ddlSource" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="rfvIncSource" runat="server" ControlToValidate="ddlSource" InitialValue="" CssClass="validator" Display="Dynamic" ErrorMessage="Select an income source." ValidationGroup="income" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDate">Income date</label>
                <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                <asp:RequiredFieldValidator ID="rfvIncDate" runat="server" ControlToValidate="txtDate" CssClass="validator" Display="Dynamic" ErrorMessage="Date is required." ValidationGroup="income" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="ddlPayment">Payment method</label>
                <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="rfvIncPayment" runat="server" ControlToValidate="ddlPayment" InitialValue="" CssClass="validator" Display="Dynamic" ErrorMessage="Select a payment method." ValidationGroup="income" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDescription">Description</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="Save income" CssClass="btn-exp" ValidationGroup="income" OnClick="btnSave_Click" />
            <a class="btn-ghost" href="AddIncome.aspx" style="display:inline-flex;align-items:center;margin-left:8px;">Clear</a>
        </div>
        <div class="panel">
            <h2>Income history</h2>
            <p>Total income: <strong class="amt-in"><asp:Literal ID="litTotal" runat="server" Text="Rs.0.00" /></strong></p>
            <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
                <HeaderTemplate>
                    <table class="data"><thead><tr><th>Date</th><th>Source</th><th>Amount</th><th></th></tr></thead><tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("IncomeDate", "{0:dd/MMM/yyyy}") %></td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Source"))) %></td>
                        <td class="amt-in"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("Amount"))) %></td>
                        <td>
                            <a class="btn-ghost" style="padding:2px 8px;font-size:0.85rem;" href='<%# "AddIncome.aspx?id=" + Eval("IncomeId") %>'>Edit</a>
                            <asp:Button runat="server" CommandName="delete" CommandArgument='<%# Eval("IncomeId") %>' Text="Delete" CssClass="btn-danger-soft" style="margin-left:8px;font-size:0.85rem;" OnClientClick="return confirm('Delete this income?');" />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
