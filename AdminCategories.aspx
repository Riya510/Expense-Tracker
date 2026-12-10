<%@ Page Title="Manage System Data" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCategories.aspx.cs" Inherits="Expensoo.AdminCategoriesPage" %>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Manage System Data</asp:Content>
<asp:Content ID="cHeading" ContentPlaceHolderID="HeadingContent" runat="server">Manage System Data & Categories</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert-ok mb-3" />
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert-bad mb-3" />

    <div class="split">
        <!-- Add New Category Panel -->
        <div class="panel">
            <h2>Add System Category</h2>
            <p style="color:var(--muted); font-size:0.88rem; margin-bottom:14px;">
                Define standard income sources or expense categories available to all users across the system.
            </p>

            <div class="mb-3">
                <label class="form-label">Category Name</label>
                <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control" MaxLength="80" placeholder="e.g. Health Insurance, Freelance..." />
                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtCategoryName" ErrorMessage="Category name is required." CssClass="amt-out text-sm" Display="Dynamic" ValidationGroup="vgCat" />
            </div>

            <div class="mb-3">
                <label class="form-label">Category Classification</label>
                <asp:DropDownList ID="ddlCategoryType" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Expense Category" Value="Expense" />
                    <asp:ListItem Text="Income Source" Value="Income" />
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnAddCategory" runat="server" CssClass="btn-exp" Text="Add System Category" ValidationGroup="vgCat" OnClick="btnAddCategory_Click" />
        </div>

        <!-- Existing Categories List -->
        <div class="panel">
            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
                <h2 style="margin:0;">Active System Categories</h2>
                <div style="color:var(--muted); font-size:0.85rem;">
                    Total: <strong><asp:Literal ID="litCatCount" runat="server" /></strong>
                </div>
            </div>

            <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                <HeaderTemplate>
                    <table class="data">
                        <thead>
                            <tr>
                                <th>ID</th>
                                <th>Category Name</th>
                                <th>Type</th>
                                <th style="text-align:center;">Action</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("CategoryId") %></td>
                        <td style="font-weight:600;"><%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName"))) %></td>
                        <td>
                            <span style='<%# Convert.ToString(Eval("CategoryType")) == "Income" ? "background:rgba(13,122,69,0.15);color:var(--income);" : "background:rgba(180,35,24,0.15);color:var(--expense);" %> font-size:11px; font-weight:700; padding:2px 8px; border-radius:12px;'>
                                <%# Eval("CategoryType") %>
                            </span>
                        </td>
                        <td style="text-align:center;">
                            <asp:Button ID="btnDeleteCat" runat="server" 
                                CommandName="delete_cat" 
                                CommandArgument='<%# Eval("CategoryId") %>'
                                CssClass="btn-ghost" 
                                style="font-size:0.75rem; min-height:28px; padding:2px 8px; color:var(--expense); border-color:rgba(180,35,24,0.3);"
                                OnClientClick="return confirm('Are you sure you want to remove this category?');"
                                Text="Delete" />
                        </td>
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
