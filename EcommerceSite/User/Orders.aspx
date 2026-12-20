
<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/User/User.Master"
    AutoEventWireup="true" CodeBehind="Orders.aspx.cs"
    Inherits="EcommerceSite.User.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .order-card {
            border: 1px solid #e5e5e5;
            border-radius: 8px;
            padding: 22px;
            margin-bottom: 25px;
            background: #fff;
        }

        .order-status {
            padding: 6px 14px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
        }

        .status-complete {
            background: #d4edda;
            color: #155724;
        }

        .status-pending {
            background: #fff3cd;
            color: #856404;
        }

        .status-cancelled {
            background: #f8d7da;
            color: #721c24;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid pt-5">
        <div class="container">

            <div class="text-center mb-5">
                <h2 class="section-title px-5">
                    <span class="px-2">My Orders</span>
                </h2>
                <p>View your orders and track their status.</p>
            </div>

            <asp:Panel ID="pnlNoOrders" runat="server"
                Visible="false" CssClass="text-center py-5">

                <i class="fas fa-box-open fa-3x text-primary mb-3"></i>

                <h4>You haven't placed any orders yet.</h4>

                <a href="Shop.aspx" class="btn btn-primary mt-3">
                    Continue Shopping
                </a>

            </asp:Panel>

            <asp:Repeater ID="rptOrders" runat="server"
                OnItemDataBound="rptOrders_ItemDataBound">

                <ItemTemplate>

                    <div class="order-card">

                        <div class="row align-items-center mb-3">

                            <div class="col-md-8">
                                <h5>
                                    Order #<%#: Eval("OrderNo") %>
                                </h5>

                                <small class="text-muted">
                                    Order Date:
                                    <%#: Eval("OrderDate", "{0:dd MMM yyyy}") %>
                                </small>
                            </div>

                            <div class="col-md-4 text-md-right mt-2 mt-md-0">

                                <span class='order-status
                                    <%# Convert.ToString(Eval("OrderStatus")) == "Complete"
                                        ? "status-complete"
                                        : Convert.ToString(Eval("OrderStatus")) == "Cancelled"
                                            ? "status-cancelled"
                                            : "status-pending" %>'>

                                    <%#: Eval("OrderStatus") %>

                                </span>

                            </div>

                        </div>

                        <hr />

                        <asp:Repeater ID="rptOrderItems" runat="server">

                            <ItemTemplate>

                                <div class="row py-2">

                                    <div class="col-md-6">
                                        <%#: Eval("ProductName") %>
                                    </div>

                                    <div class="col-md-3">
                                        Quantity:
                                        <%#: Eval("Quantity") %>
                                    </div>

                                    <div class="col-md-3 text-md-right">
                                        QAR <%#: Eval("LineTotal", "{0:N2}") %>
                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                        <hr />

                        <div class="row">

                            <div class="col-md-6">
                                <p>
                                    Payment:
                                    <%#: Eval("PaymentMode") %>
                                </p>

                                <p>
                                    Payment Status:
                                    <%#: Eval("PaymentStatus") %>
                                </p>
                            </div>

                            <div class="col-md-6 text-md-right">
                                <h5>
                                    Total:
                                    QAR <%#: Eval("TotalAmount", "{0:N2}") %>
                                </h5>
                            </div>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>
    </div>

</asp:Content>
