
<%@ Page Title="Orders" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" CodeBehind="Orders.aspx.cs"
    Inherits="EcommerceSite.Admin.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stat-card {
            border-radius: 8px;
            padding: 22px;
            background: #fff;
            box-shadow: 0 2px 10px rgba(0,0,0,.04);
            margin-bottom: 20px;
        }

        .stat-title {
            color: #777;
            font-size: 14px;
        }

        .stat-number {
            font-size: 25px;
            font-weight: 700;
            margin-top: 8px;
        }

        .order-search {
            min-width: 250px;
        }

        .status-complete {
            color: #28a745;
            font-weight: 600;
        }

        .status-pending {
            color: #f39c12;
            font-weight: 600;
        }

        .action-btn {
            margin: 2px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Statistics -->
    <div class="row">

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Total Orders</div>
                <div class="stat-number">
                    <asp:Label ID="lblTotalOrders" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Completed Orders</div>
                <div class="stat-number text-success">
                    <asp:Label ID="lblCompletedOrders" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Pending Orders</div>
                <div class="stat-number text-warning">
                    <asp:Label ID="lblPendingOrders" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-6 col-xl-3">
            <div class="stat-card">
                <div class="stat-title">Completed Sales</div>
                <div class="stat-number text-primary">
                    QAR <asp:Label ID="lblTotalSales" runat="server" Text="0.00" />
                </div>
            </div>
        </div>

    </div>

    <!-- Orders -->
    <div class="card">
        <div class="card-body">

            <h4 class="card-title">Orders Management</h4>
            <p class="text-muted">Search, filter and manage customer orders.</p>

            <asp:Label ID="lblMessage" runat="server"
                EnableViewState="false"></asp:Label>

            <!-- Search and Filter -->
            <div class="row mb-3">

                <div class="col-md-5 mb-2">
                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control order-search"
                        placeholder="Search Order Number or Customer Name">
                    </asp:TextBox>
                </div>

                <div class="col-md-3 mb-2">
                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="All Orders" Value="" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="Complete" Value="Complete" />
                        <asp:ListItem Text="Cancelled" Value="Cancelled" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-2">
                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search"
                        CssClass="btn btn-primary"
                        OnClick="btnSearch_Click" />

                    <asp:Button ID="btnReset" runat="server"
                        Text="Reset"
                        CssClass="btn btn-secondary"
                        CausesValidation="false"
                        OnClick="btnReset_Click" />
                </div>

            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvOrders" runat="server"
                    CssClass="table table-bordered table-hover"
                    AutoGenerateColumns="False"
                    DataKeyNames="OrderNo"
                    EmptyDataText="No orders found."
                    GridLines="None"
                    OnRowCommand="gvOrders_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="OrderNo"
                            HeaderText="Order Number" />

                        <asp:BoundField DataField="CustomerName"
                            HeaderText="Customer" />

                        <asp:BoundField DataField="OrderDate"
                            HeaderText="Order Date"
                            DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />

                        <asp:BoundField DataField="TotalAmount"
                            HeaderText="Total (QAR)"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="PaymentMode"
                            HeaderText="Payment Method" />

                        <asp:BoundField DataField="PaymentStatus"
                            HeaderText="Payment Status" />

                        <asp:TemplateField HeaderText="Order Status">
                            <ItemTemplate>
                                <span class='<%# Convert.ToString(Eval("Status")) == "Complete"
                                    ? "status-complete" : "status-pending" %>'>
                                    <%#: Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>

                                <asp:HyperLink ID="lnkDetails" runat="server"
                                    Text="Details"
                                    CssClass="btn btn-info btn-sm action-btn"
                                    NavigateUrl='<%# "OrderDetails.aspx?OrderNo=" +
                                        Server.UrlEncode(Convert.ToString(Eval("OrderNo"))) %>' />

                                <asp:Button ID="btnComplete" runat="server"
                                    Text="Complete Order"
                                    CssClass="btn btn-success btn-sm action-btn"
                                    CommandName="CompleteOrder"
                                    CommandArgument='<%# Eval("OrderNo") %>'
                                    Visible='<%# Convert.ToString(Eval("PaymentMode")) == "Cash on Delivery"
                                        && Convert.ToString(Eval("Status")) != "Complete"
                                        && Convert.ToString(Eval("Status")) != "Cancelled" %>'
                                    OnClientClick="return confirm('Confirm delivery and cash collection for this order?');" />

                                <asp:Label ID="lblDelivered" runat="server"
                                    Text="Delivered"
                                    CssClass="text-success"
                                    Visible='<%# Convert.ToString(Eval("Status")) == "Complete" %>' />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>
    </div>

</asp:Content>
