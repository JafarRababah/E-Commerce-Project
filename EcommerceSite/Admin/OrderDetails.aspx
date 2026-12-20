
<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs"
    Inherits="EcommerceSite.Admin.OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .detail-card {
            background: #fff;
            border-radius: 8px;
            padding: 22px;
            margin-bottom: 20px;
        }

        .detail-label {
            color: #777;
            font-size: 13px;
            margin-bottom: 4px;
        }

        .detail-value {
            font-weight: 600;
            margin-bottom: 15px;
            overflow-wrap: anywhere;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-3">
        <h4>Order Details</h4>

        <asp:HyperLink ID="lnkBack" runat="server"
            NavigateUrl="Orders.aspx"
            CssClass="btn btn-secondary">
            Back to Orders
        </asp:HyperLink>
    </div>

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <asp:Panel ID="pnlOrder" runat="server" Visible="false">

        <!-- Order Information -->
        <div class="detail-card">
            <h5 class="mb-4">Order Information</h5>

            <div class="row">
                <div class="col-md-6">
                    <div class="detail-label">Order Number</div>
                    <div class="detail-value">
                        <asp:Label ID="lblOrderNo" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Order Date</div>
                    <div class="detail-value">
                        <asp:Label ID="lblOrderDate" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Order Status</div>
                    <div class="detail-value">
                        <asp:Label ID="lblOrderStatus" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Payment Method</div>
                    <div class="detail-value">
                        <asp:Label ID="lblPaymentMode" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Payment Status</div>
                    <div class="detail-value">
                        <asp:Label ID="lblPaymentStatus" runat="server" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Customer Information -->
        <div class="detail-card">
            <h5 class="mb-4">Customer Information</h5>

            <div class="row">
                <div class="col-md-6">
                    <div class="detail-label">Full Name</div>
                    <div class="detail-value">
                        <asp:Label ID="lblCustomerName" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Email</div>
                    <div class="detail-value">
                        <asp:Label ID="lblEmail" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Mobile</div>
                    <div class="detail-value">
                        <asp:Label ID="lblMobile" runat="server" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="detail-label">Post Code</div>
                    <div class="detail-value">
                        <asp:Label ID="lblPostCode" runat="server" />
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="detail-label">Address</div>
                    <div class="detail-value">
                        <asp:Label ID="lblAddress" runat="server" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Products -->
        <div class="detail-card">
            <h5 class="mb-4">Ordered Products</h5>

            <div class="table-responsive">
                <asp:GridView ID="gvOrderItems" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    GridLines="None"
                    EmptyDataText="No products found.">

                    <Columns>

                        <asp:BoundField DataField="ProductID"
                            HeaderText="Product ID" />

                        <asp:BoundField DataField="ProductName"
                            HeaderText="Product Name" />

                        <asp:BoundField DataField="Quantity"
                            HeaderText="Quantity" />

                        <asp:BoundField DataField="UnitPrice"
                            HeaderText="Unit Price"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="LineTotal"
                            HeaderText="Total"
                            DataFormatString="{0:N2}" />

                    </Columns>
                </asp:GridView>
            </div>

            <div class="text-right mt-3">
                <h4>
                    Grand Total:
                    QAR <asp:Label ID="lblGrandTotal" runat="server" Text="0.00" />
                </h4>
            </div>

        </div>

    </asp:Panel>

</asp:Content>
