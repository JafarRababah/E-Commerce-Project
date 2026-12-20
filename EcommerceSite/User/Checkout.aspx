
<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/User/User.Master"
    AutoEventWireup="true" CodeBehind="Checkout.aspx.cs"
    Inherits="EcommerceSite.User.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid bg-secondary mb-5">
        <div class="d-flex flex-column align-items-center justify-content-center"
            style="min-height: 200px">
            <h1 class="font-weight-semi-bold text-uppercase mb-3">Checkout</h1>
            <div class="d-inline-flex">
                <p class="m-0"><a href="Default.aspx">Home</a></p>
                <p class="m-0 px-2">-</p>
                <p class="m-0">Checkout</p>
            </div>
        </div>
    </div>

    <div class="container-fluid pt-5">
        <div class="row px-xl-5">

            <!-- Delivery Address -->
            <div class="col-lg-8">

                <div class="card border-secondary mb-4">
                    <div class="card-header bg-secondary border-0">
                        <h4 class="font-weight-semi-bold m-0">
                            Delivery Address
                        </h4>
                    </div>

                    <div class="card-body">

                        <h5 class="mb-3">Your Saved Addresses</h5>

                        <asp:Panel ID="pnlSavedAddresses" runat="server">
                            <asp:RadioButtonList
                                ID="rblSavedAddresses"
                                runat="server"
                                CssClass="w-100"
                                RepeatLayout="Flow"
                                RepeatDirection="Vertical">
                            </asp:RadioButtonList>
                        </asp:Panel>

                        <asp:Label ID="lblNoAddresses" runat="server"
                            CssClass="text-muted"
                            Visible="false"
                            Text="You do not have any saved addresses yet." />

                        <hr />

                        <div class="form-group">
                            <asp:CheckBox ID="chkUseNewAddress" runat="server"
                                Text=" Add a new delivery address"
                                AutoPostBack="true"
                                OnCheckedChanged="chkUseNewAddress_CheckedChanged" />
                        </div>

                        <asp:Panel ID="pnlNewAddress" runat="server"
                            Visible="false">

                            <h5 class="mb-3">New Address Details</h5>

                            <div class="row">

                                <div class="col-md-6 form-group">
                                    <label>Address Name</label>
                                    <asp:TextBox ID="txtAddressName" runat="server"
                                        CssClass="form-control"
                                        MaxLength="50"
                                        placeholder="Home / Work" />
                                    <asp:RequiredFieldValidator
                                        ID="rfvAddressName" runat="server"
                                        ControlToValidate="txtAddressName"
                                        ErrorMessage="Address name is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>Full Name</label>
                                    <asp:TextBox ID="txtFullName" runat="server"
                                        CssClass="form-control"
                                        MaxLength="100"
                                        placeholder="Full Name" />
                                    <asp:RequiredFieldValidator
                                        ID="rfvFullName" runat="server"
                                        ControlToValidate="txtFullName"
                                        ErrorMessage="Full name is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>Mobile No</label>
                                    <asp:TextBox ID="txtMobile" runat="server"
                                        CssClass="form-control"
                                        MaxLength="50"
                                        placeholder="+974 XXXXXXXX" />
                                    <asp:RequiredFieldValidator
                                        ID="rfvMobile" runat="server"
                                        ControlToValidate="txtMobile"
                                        ErrorMessage="Mobile number is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>Address</label>
                                    <asp:TextBox ID="txtAddress" runat="server"
                                        CssClass="form-control"
                                        MaxLength="250"
                                        placeholder="Building, street, zone..." />
                                    <asp:RequiredFieldValidator
                                        ID="rfvAddress" runat="server"
                                        ControlToValidate="txtAddress"
                                        ErrorMessage="Address is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>Country</label>
                                    <asp:TextBox ID="txtCountry" runat="server"
                                        CssClass="form-control"
                                        Text="Qatar" />
                                    <asp:RequiredFieldValidator
                                        ID="rfvCountry" runat="server"
                                        ControlToValidate="txtCountry"
                                        ErrorMessage="Country is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>City</label>
                                    <asp:TextBox ID="txtCity" runat="server"
                                        CssClass="form-control"
                                        placeholder="City" />
                                    <asp:RequiredFieldValidator
                                        ID="rfvCity" runat="server"
                                        ControlToValidate="txtCity"
                                        ErrorMessage="City is required."
                                        CssClass="text-danger"
                                        Display="Dynamic" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>State</label>
                                    <asp:TextBox ID="txtState" runat="server"
                                        CssClass="form-control"
                                        placeholder="State" />
                                </div>

                                <div class="col-md-6 form-group">
                                    <label>ZIP Code</label>
                                    <asp:TextBox ID="txtPostCode" runat="server"
                                        CssClass="form-control"
                                        MaxLength="20"
                                        placeholder="ZIP Code" />
                                </div>

                            </div>
                        </asp:Panel>

                        <hr />

                        <div class="form-group">
                            <label>E-mail</label>
                            <asp:TextBox ID="txtEmail" runat="server"
                                CssClass="form-control"
                                TextMode="Email"
                                placeholder="example@email.com" />
                            <asp:RequiredFieldValidator ID="rfvEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ErrorMessage="Email is required."
                                CssClass="text-danger"
                                Display="Dynamic" />
                        </div>

                    </div>
                </div>

            </div>

            <!-- Order Summary and Payment -->
            <div class="col-lg-4">

                <div class="card border-secondary mb-5">

                    <div class="card-header bg-secondary border-0">
                        <h4 class="font-weight-semi-bold m-0">Order Total</h4>
                    </div>

                    <div class="card-body">

                        <h5 class="font-weight-medium mb-3">Products</h5>

                        <asp:Repeater ID="rptCheckoutItems" runat="server">
                            <ItemTemplate>
                                <div class="d-flex justify-content-between">
                                    <p>
                                        <%#: Eval("ShortDescription") %>
                                        x <%#: Eval("Quantity") %>
                                    </p>
                                    <p>
                                        <%#: Eval("LineTotal", "{0:N2}") %>
                                    </p>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <hr />

                        <div class="d-flex justify-content-between mb-3 pt-1">
                            <h6>Subtotal</h6>
                            <h6>
                                <asp:Label ID="lblSubtotal" runat="server" Text="0.00" />
                            </h6>
                        </div>

                        <div class="d-flex justify-content-between">
                            <h6>Shipping</h6>
                            <h6>
                                <asp:Label ID="lblShipping" runat="server" Text="0.00" />
                            </h6>
                        </div>

                    </div>

                    <div class="card-footer border-secondary bg-transparent">
                        <div class="d-flex justify-content-between mt-2">
                            <h5 class="font-weight-bold">Total</h5>
                            <h5 class="font-weight-bold">
                                <asp:Label ID="lblTotal" runat="server" Text="0.00" />
                            </h5>
                        </div>
                    </div>

                </div>

                <div class="card border-secondary mb-5">

                    <div class="card-header bg-secondary border-0">
                        <h4 class="font-weight-semi-bold m-0">Payment</h4>
                    </div>

                    <div class="card-body">

                        <div class="form-group">
                            <asp:RadioButton ID="rbCashOnDelivery" runat="server"
                                GroupName="PaymentMethod"
                                Text="Cash on Delivery"
                                Checked="true" />
                        </div>

                        <div class="form-group">
                            <asp:RadioButton ID="rbBankTransfer" runat="server"
                                GroupName="PaymentMethod"
                                Text="Bank Transfer" />
                        </div>

                        <div class="form-group">
                            <asp:RadioButton ID="rbPayPal" runat="server"
                                GroupName="PaymentMethod"
                                Text="PayPal (Coming Soon)"
                                Enabled="false" />
                        </div>

                    </div>

                    <div class="card-footer border-secondary bg-transparent">

                        <asp:Button ID="btnPlaceOrder" runat="server"
                            Text="Place Order"
                            CssClass="btn btn-lg btn-block btn-primary font-weight-bold my-3 py-3"
                            OnClick="btnPlaceOrder_Click" />

                        <asp:Label ID="lblMessage" runat="server"
                            EnableViewState="false"
                            CssClass="d-block text-center mt-3" />

                    </div>

                </div>

            </div>

        </div>
    </div>

</asp:Content>
