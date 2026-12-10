<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddExpense.aspx.cs" Inherits="Expensoo.AddExpensePage" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Enter expense</asp:Content>
<asp:Content ContentPlaceHolderID="HeadingContent" runat="server">Enter expense</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="clientError" class="alert-bad" hidden></div>
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad" />
    <div class="split">
        <div class="panel">
            <h2><asp:Literal ID="litMode" runat="server" Text="Add expense" /></h2>
            <p class="text-muted">Invalid details are rejected and the form stays open so you can re-enter them.</p>
            <asp:HiddenField ID="hfId" runat="server" />
            <div class="mb-3">
                <label class="form-label" for="txtAmount">Expense amount (Rs.)</label>
                <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvExpAmount" runat="server" ControlToValidate="txtAmount" CssClass="validator" Display="Dynamic" ErrorMessage="Amount is required." ValidationGroup="expense" />
                <asp:CompareValidator ID="cvExpAmountType" runat="server" ControlToValidate="txtAmount" Operator="DataTypeCheck" Type="Double" CssClass="validator" Display="Dynamic" ErrorMessage="Amount must be numeric." ValidationGroup="expense" />
                <asp:CompareValidator ID="cvExpAmountPositive" runat="server" ControlToValidate="txtAmount" Operator="GreaterThan" ValueToCompare="0" Type="Double" CssClass="validator" Display="Dynamic" ErrorMessage="Amount must be greater than zero." ValidationGroup="expense" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="ddlCategory">Expense category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="rfvExpCategory" runat="server" ControlToValidate="ddlCategory" InitialValue="" CssClass="validator" Display="Dynamic" ErrorMessage="Select a category." ValidationGroup="expense" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDate">Expense date</label>
                <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                <asp:RequiredFieldValidator ID="rfvExpDate" runat="server" ControlToValidate="txtDate" CssClass="validator" Display="Dynamic" ErrorMessage="Date is required." ValidationGroup="expense" />
                <asp:CustomValidator ID="cvExpDateValid" runat="server" ControlToValidate="txtDate" CssClass="validator" Display="Dynamic" ErrorMessage="Date is not valid." ValidationGroup="expense" OnServerValidate="Date_ServerValidate" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="ddlPayment">Payment method</label>
                <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="rfvExpPayment" runat="server" ControlToValidate="ddlPayment" InitialValue="" CssClass="validator" Display="Dynamic" ErrorMessage="Select a payment method." ValidationGroup="expense" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtMerchant">Merchant name</label>
                <asp:TextBox ID="txtMerchant" runat="server" CssClass="form-control" MaxLength="120" />
                <asp:RequiredFieldValidator ID="rfvExpMerchant" runat="server" ControlToValidate="txtMerchant" CssClass="validator" Display="Dynamic" ErrorMessage="Merchant name is required." ValidationGroup="expense" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDescription">Description</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="Save expense" CssClass="btn-exp" ValidationGroup="expense" OnClientClick="return validateExpenseForm();" OnClick="btnSave_Click" />
            <a class="btn-ghost" href="AddExpense.aspx" style="display:inline-flex;align-items:center;margin-left:8px;">Clear</a>
        </div>
        <div class="panel">
            <h2>Saved expenses</h2>
            <p>Total expenses: <strong class="amt-out"><asp:Literal ID="litTotal" runat="server" /></strong></p>
            <p>Remaining balance: <strong class="amt-bal"><asp:Literal ID="litBalance" runat="server" /></strong></p>
            <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
                <HeaderTemplate>
                    <table class="data"><thead><tr><th>ID</th><th>Date</th><th>Category</th><th>Amount</th><th></th></tr></thead><tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ExpenseId") %></td>
                        <td><%# Eval("ExpenseDate", "{0:dd/MMM/yyyy}") %></td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %></td>
                        <td class="amt-out"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("Amount"))) %></td>
                        <td>
                            <a class="btn-ghost" style="padding:2px 8px;font-size:0.85rem;" href='<%# "AddExpense.aspx?id=" + Eval("ExpenseId") %>'>Edit</a>
                            <asp:Button runat="server" CommandName="delete" CommandArgument='<%# Eval("ExpenseId") %>' Text="Delete" CssClass="btn-danger-soft" style="margin-left:8px;font-size:0.85rem;" OnClientClick="return confirm('Delete this expense?');" />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
