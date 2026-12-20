
<%@ Page Title="Payment Pending" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="PaymentPending.aspx.cs"
    Inherits="EcommerceSite.User.PaymentPending" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container py-5 text-center">
        <div class="card border-0 shadow-sm p-5">
            <h1 class="text-warning mb-4">
                <i class="fa fa-clock"></i>
                Payment Pending
            </h1>

            <h4>Your order has been received.</h4>

            <p class="text-muted">
                Your bank transfer is awaiting verification.
                We will update your payment status after confirmation.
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

            <p><strong>Payment:</strong> Bank Transfer</p>
            <p><strong>Status:</strong> Pending</p>

            <a href="Shop.aspx" class="btn btn-primary mt-3">
                Continue Shopping
            </a>
        </div>
    </div>

</asp:Content>
