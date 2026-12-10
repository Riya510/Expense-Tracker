<%@ Page Title="User Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminUsers.aspx.cs" Inherits="Expensoo.AdminUsersPage" %>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">User Management</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">User Management</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok mb-3" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad mb-3" />

    <div class="panel">
        <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px; margin-bottom:16px;">
            <div style="display:flex; gap:10px; align-items:center; flex:1; max-width:480px;">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by name, email, or role..." />
                <asp:Button ID="btnSearch" runat="server" CssClass="btn-exp" Text="Search" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" CssClass="btn-ghost" Text="Reset" OnClick="btnReset_Click" />
            </div>
            <div style="color:var(--muted); font-size:0.9rem;">
                Total Registered Users: <strong><asp:Literal ID="litUserCount" runat="server" /></strong>
            </div>
        </div>

        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
            <HeaderTemplate>
                <table class="data">
                    <thead>
                        <tr>
                            <th>User ID</th>
                            <th>Full Name</th>
                            <th>Email Address</th>
                            <th>Current Role</th>
                            <th>Registration Date</th>
                            <th style="text-align:right;">Total Income</th>
                            <th style="text-align:right;">Total Expenses</th>
                            <th style="text-align:center;">Transactions</th>
                            <th style="text-align:center;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("UserId") %></td>
                    <td style="font-weight:600;"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></td>
                    <td style="color:var(--muted);"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
                    <td>
                        <span style='<%# Convert.ToString(Eval("Role")) == "Admin" ? "background:rgba(180,35,24,0.15);color:var(--expense);" : "background:rgba(26,95,173,0.15);color:var(--balance);" %> font-size:11px; font-weight:700; padding:2px 8px; border-radius:12px;'>
                            <%# Eval("Role") %>
                        </span>
                    </td>
                    <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MMM/yyyy") %></td>
                    <td style="text-align:right;" class="amt-in"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("TotalIncome"))) %></td>
                    <td style="text-align:right;" class="amt-out"><%# Expensoo.Money.Format(Convert.ToDecimal(Eval("TotalExpense"))) %></td>
                    <td style="text-align:center;"><%# Eval("TransactionCount") %></td>
                    <td style="text-align:center;">
                        <asp:Button ID="btnToggleRole" runat="server" 
                            CommandName="toggle_role" 
                            CommandArgument='<%# Eval("UserId") + ":" + Eval("Role") %>'
                            CssClass="btn-ghost" 
                            style="font-size:0.75rem; min-height:28px; padding:2px 8px; margin-right:4px;"
                            Text='<%# Convert.ToString(Eval("Role")) == "Admin" ? "Demote to User" : "Make Admin" %>' />
                        <asp:Button ID="btnDelete" runat="server" 
                            CommandName="delete_user" 
                            CommandArgument='<%# Eval("UserId") %>'
                            CssClass="btn-ghost" 
                            style="font-size:0.75rem; min-height:28px; padding:2px 8px; color:var(--expense); border-color:rgba(180,35,24,0.3);"
                            OnClientClick="return confirm('Are you sure you want to permanently delete this user and all associated financial records?');"
                            Text="Delete" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Literal ID="litEmpty" runat="server" Text="<div style='color:var(--muted);padding:18px 0;text-align:center;'>No matching users found.</div>" Visible="false" />
    </div>
</asp:Content>
