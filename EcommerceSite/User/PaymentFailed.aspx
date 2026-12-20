
<%@ Page Title="Payment Failed" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="PaymentFailed.aspx.cs"
    Inherits="EcommerceSite.User.PaymentFailed" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container py-5 text-center">
        <div class="card border-0 shadow-sm p-5">
            <h1 class="text-danger mb-4">
                <i class="fa fa-times-circle"></i>
                Payment Failed
            </h1>

            <h4>Unfortunately, your payment could not be completed.</h4>

            <p class="text-muted">
                Please try again or contact our support team.
                If money was deducted, contact us before making another payment.
            </p>

            <hr />

            <p><strong>Order Number:</strong>
                <asp:Label ID="lblOrderNo" runat="server" />
            </p>

            <p><strong>Payment Status:</strong> Failed</p>

            <a href="Cart.aspx" class="btn btn-primary mt-3">
                Return to Cart
            </a>
        </div>
    </div>

</asp:Content>
