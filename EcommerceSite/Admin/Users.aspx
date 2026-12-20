
<%@ Page Title="Users" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" CodeBehind="Users.aspx.cs"
    Inherits="EcommerceSite.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stat-card {
            border-radius: 8px;
            padding: 22px;
            background: #fff;
            box-shadow: 0 2px 10px rgba(0,0,0,.04);
            margin-bottom: 20px;
        }
        .stat-title { color: #777; font-size: 14px; }
        .stat-number { font-size: 25px; font-weight: 700; margin-top: 8px; }
        .action-btn { margin: 2px; }
        .role-admin { color: #28a745; font-weight: 600; }
        .role-customer { color: #f39c12; font-weight: 600; }
        .role-superadmin { color: #007bff; font-weight: 600; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Statistics -->
    <div class="row">
        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Total Users</div>
                <div class="stat-number">
                    <asp:Label ID="lblTotalUsers" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Admin Users</div>
                <div class="stat-number text-success">
                    <asp:Label ID="lblAdminUsers" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Customer Users</div>
                <div class="stat-number text-warning">
                    <asp:Label ID="lblCustomerUsers" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Super Admin Users</div>
                <div class="stat-number text-primary">
                    <asp:Label ID="lblSuperAdminUsers" runat="server" Text="0" />
                </div>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-body">

            <h4 class="card-title">Users Management</h4>
            <p class="text-muted">Search, filter and manage user accounts.</p>

            <asp:Label ID="lblMessage" runat="server"
                EnableViewState="false" />

            <div class="row mb-3">
                <div class="col-md-5 mb-2">
                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control"
                        placeholder="Search name, username, email or mobile" />
                </div>

                <div class="col-md-3 mb-2">
                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="All Users" Value="" />
                        <asp:ListItem Text="Customer" Value="2" />
                        <asp:ListItem Text="Admin" Value="1" />
                        <asp:ListItem Text="SuperAdmin" Value="3" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-2">
                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search" CssClass="btn btn-primary"
                        OnClick="btnSearch_Click" />

                    <asp:Button ID="btnReset" runat="server"
                        Text="Reset" CssClass="btn btn-secondary"
                        CausesValidation="false"
                        OnClick="btnReset_Click" />
                </div>
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvUsers" runat="server"
                    CssClass="table table-bordered table-hover"
                    AutoGenerateColumns="False"
                    DataKeyNames="UserID"
                    EmptyDataText="No users found."
                    GridLines="None"
                    OnRowCommand="gvUsers_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="UserID"
                            HeaderText="User ID" />

                        <asp:BoundField DataField="FullName"
                            HeaderText="Full Name" />

                        <asp:BoundField DataField="UserName"
                            HeaderText="Username" />

                        <asp:BoundField DataField="Email"
                            HeaderText="Email" />

                        <asp:BoundField DataField="Mobile"
                            HeaderText="Mobile" />

                        <asp:BoundField DataField="CreateDate"
                            HeaderText="Registration Date"
                            DataFormatString="{0:dd/MM/yyyy}" />

                        <asp:TemplateField HeaderText="Role">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("RoleID")) == 1
                                    ? "role-admin"
                                    : Convert.ToInt32(Eval("RoleID")) == 3
                                        ? "role-superadmin"
                                        : "role-customer" %>'>
                                    <%#: Eval("RoleName") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnAdmin" runat="server"
                                    Text="Make Admin"
                                    CssClass="btn btn-success btn-sm action-btn"
                                    CommandName="PromoteToAdmin"
                                    CommandArgument='<%# Eval("UserID") %>'
                                    Visible='<%# Convert.ToInt32(Eval("RoleID")) == 2 %>'
                                    OnClientClick="return confirm('Are you sure you want to promote this customer to Admin?');" />

                                <asp:Label ID="lblAdmin" runat="server"
                                    Text="Admin"
                                    CssClass="badge badge-success"
                                    Visible='<%# Convert.ToInt32(Eval("RoleID")) == 1 %>' />

                                <asp:Label ID="lblSuperAdmin" runat="server"
                                    Text="Super Admin"
                                    CssClass="badge badge-primary"
                                    Visible='<%# Convert.ToInt32(Eval("RoleID")) == 3 %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
