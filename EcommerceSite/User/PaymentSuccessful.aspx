
<%@ Page Title="Payment Successful" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="PaymentSuccessful.aspx.cs"
    Inherits="EcommerceSite.User.PaymentSuccessful" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container py-5 text-center">
        <div class="card border-0 shadow-sm p-5">
            <h1 class="text-success mb-4">
                <i class="fa fa-check-circle"></i>
                Payment Successful!
            </h1>

            <h4>Your payment has been completed successfully.</h4>

            <p class="text-muted">
                Thank you for shopping with us.
            </p>

            <hr />

            <p><strong>Order Number:</strong>
                <asp:Label ID="lblOrderNo" runat="server" />
            </p>

            <p><strong>Order Date:</strong>
                <asp:Label ID="lblOrderDate" runat="server" />
            </p>

            <p><strong>Amount Paid:</strong>
                <asp:Label ID="lblTotal" runat="server" />
            </p>

            <p><strong>Payment Status:</strong> Successful</p>

            <a href="Shop.aspx" class="btn btn-primary mt-3">
                Continue Shopping
            </a>
        </div>
    </div>

</asp:Content>
