
<%@ Page Title="Order Confirmation" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="OrderConfirmation.aspx.cs"
    Inherits="EcommerceSite.User.OrderConfirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container py-5 text-center">
        <div class="card border-0 shadow-sm p-5">
            <h1 class="text-success mb-4">
                <i class="fa fa-check-circle"></i>
                Order Confirmed!
            </h1>

            <h4>Thank you for your order.</h4>

            <p class="text-muted">
                Your order has been received successfully.
                You will pay when your order is delivered.
            </p>

            <hr />

            <p><strong>Order Number:</strong>
                <asp:Label ID="lblOrderNo" runat="server" />
            </p>

            <p><strong>Order Date:</strong>
                <asp:Label ID="lblOrderDate" runat="server" />
            </p>

            <p><strong>Total:</strong>
                <asp:Label ID="lblTotal" runat="server" />
            </p>

            <p><strong>Payment:</strong> Cash on Delivery</p>
            <p><strong>Status:</strong> Pending</p>

            <a href="Shop.aspx" class="btn btn-primary mt-3">
                Continue Shopping
            </a>
        </div>
    </div>

</asp:Content>
