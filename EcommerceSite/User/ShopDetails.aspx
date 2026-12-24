
<%@ Page Title="Product Details"
    Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="ShopDetails.aspx.cs"
    Inherits="EcommerceSite.User.ShopDetails" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .product-details-image {
            width: 100%;
            height: 450px;
            object-fit: contain;
            background-color: #f5f5f5;
        }

        .product-info-label {
            min-width: 125px;
            font-weight: 600;
            color: #333;
        }

        .product-info-value {
            color: #6c757d;
        }

        .product-description {
            white-space: pre-line;
            line-height: 1.8;
        }

        .product-message {
            display: block;
            margin-top: 15px;
            font-weight: 500;
        }

        .quantity-input {
            max-width: 130px;
        }

        .product-tabs .nav-link {
            color: #333;
            font-weight: 500;
        }

        .product-tabs .nav-link.active {
            color: #D19C97;
            font-weight: 600;
        }

        .product-section {
            margin-bottom: 35px;
        }
        .variant-options {
    margin-bottom: 25px;
}

.variant-option {
    margin-bottom: 18px;
}

.variant-option label {
    display: block;
    font-weight: 600;
    margin-bottom: 8px;
    color: #333;
}

.variant-option select {
    max-width: 350px;
}

.variant-message {
    display: block;
    margin-top: 8px;
    color: #dc3545;
}
    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <!-- Page Header Start -->
    <div class="container-fluid bg-secondary mb-5">

        <div class="d-flex flex-column align-items-center justify-content-center"
             style="min-height: 250px;">

            <h1 class="font-weight-semi-bold text-uppercase mb-3">
                Product Details
            </h1>

            <div class="d-inline-flex">
                <p class="m-0">
                    <a href="<%= ResolveUrl("~/User/Shop.aspx") %>">
                        Home
                    </a>
                </p>

                <p class="m-0 px-2">-</p>

                <p class="m-0">Product Details</p>
            </div>

        </div>

    </div>
    <!-- Page Header End -->


    <!-- Product Details Start -->
    <div class="container-fluid py-5">

        <div class="row px-xl-5">

            <!-- Product Images Start -->
            <div class="col-lg-5 pb-5">

                <div id="product-carousel"
                     class="carousel slide"
                     data-ride="carousel">

                    <div class="carousel-inner border">

                        <asp:Repeater ID="rProductImages"
                            runat="server">

                            <ItemTemplate>

                                <div class='<%# Container.ItemIndex == 0 ? "carousel-item active" : "carousel-item" %>'>

                                    <img class="product-details-image"
                                         src='<%# EcommerceSite.clsUtils.GetImageUrl(Eval("ImageURL")) %>'
                                         alt="Product Image" />

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                    </div>


                    <a class="carousel-control-prev"
                       href="#product-carousel"
                       role="button"
                       data-slide="prev">

                        <i class="fa fa-2x fa-angle-left text-dark"></i>

                    </a>


                    <a class="carousel-control-next"
                       href="#product-carousel"
                       role="button"
                       data-slide="next">

                        <i class="fa fa-2x fa-angle-right text-dark"></i>

                    </a>

                </div>

            </div>
            <!-- Product Images End -->


            <!-- Product Information Start -->
            <div class="col-lg-7 pb-5">

                <!-- Product Name -->
                <h3 class="font-weight-semi-bold mb-3">

                    <asp:Label ID="lblProductName"
                        runat="server" />

                </h3>


                <!-- Product Price -->
                <h3 class="font-weight-semi-bold mb-4">

                    <asp:Label ID="lblPrice"
                        runat="server" />

                </h3>


                <!-- Short Description -->
                <p class="mb-4 product-description">

                    <asp:Label ID="lblShortDescription"
                        runat="server" />

                </p>

                <!-- Dynamic Product Options -->
<div class="variant-options">

    <asp:PlaceHolder ID="phProductOptions"
        runat="server">
    </asp:PlaceHolder>

</div>
                <!-- Product Information -->
                <div class="product-section">

                    <div class="d-flex mb-3">

                        <span class="product-info-label">
                            Company:
                        </span>

                        <asp:Label ID="lblCompanyName"
                            runat="server"
                            CssClass="product-info-value" />

                    </div>


                    <div class="d-flex mb-3">

                        <span class="product-info-label">
                            Available Stock:
                        </span>

                        <asp:Label ID="lblStock"
                            runat="server"
                            CssClass="product-info-value" />

                    </div>


                    <div class="d-flex mb-3">

                        <span class="product-info-label">
                            Size:
                        </span>

                        <asp:Label ID="lblSize"
                            runat="server"
                            CssClass="product-info-value" />

                    </div>


                    <div class="d-flex mb-3">

                        <span class="product-info-label">
                            Color:
                        </span>

                        <asp:Label ID="lblColor"
                            runat="server"
                            CssClass="product-info-value" />

                    </div>

                </div>


             
              <div class="cart-control mb-3"
     id="cartControl"
     data-product-id="<%=ProductID%>">

    <button type="button"
        class="btn btn-primary px-4 add-cart-btn"
        onclick="changeCart(this, 'Add')">
        <i class="fas fa-shopping-cart mr-1"></i>
        Add To Cart
    </button>

    <div class="quantity-control d-none">
        <button type="button" class="quantity-btn minus-btn"
            onclick="changeCart(this, 'Decrease')">
            <i class="fas fa-minus"></i>
        </button>

        <span class="quantity-value">0</span>

        <button type="button" class="quantity-btn plus-btn"
            onclick="changeCart(this, 'Add')">
            <i class="fas fa-plus"></i>
        </button>
    </div>
</div>

<asp:HiddenField ID="hfVariantID" runat="server" ClientIDMode="Static" />

                <!-- Operation Message -->
                <asp:Label ID="lblMessage"
                    runat="server"
                    EnableViewState="false"
                    CssClass="product-message" />


                <!-- Share Product -->
                <div class="d-flex align-items-center pt-3">

                    <p class="text-dark font-weight-medium mb-0 mr-2">
                        Share on:
                    </p>

                    <div class="d-inline-flex">

                        <a class="text-dark px-2"
                           href="#"
                           aria-label="Facebook">

                            <i class="fab fa-facebook-f"></i>

                        </a>


                        <a class="text-dark px-2"
                           href="#"
                           aria-label="Twitter">

                            <i class="fab fa-twitter"></i>

                        </a>


                        <a class="text-dark px-2"
                           href="#"
                           aria-label="LinkedIn">

                            <i class="fab fa-linkedin-in"></i>

                        </a>


                        <a class="text-dark px-2"
                           href="#"
                           aria-label="Pinterest">

                            <i class="fab fa-pinterest"></i>

                        </a>

                    </div>

                </div>

            </div>
            <!-- Product Information End -->

        </div>


        <!-- Product Description Tabs Start -->
        <div class="row px-xl-5 mt-5">

            <div class="col">

                <!-- Tab Navigation -->
                <div class="nav nav-tabs justify-content-center border-secondary mb-4 product-tabs">

                    <a class="nav-item nav-link active"
                       data-toggle="tab"
                       href="#tab-pane-1">

                        Description

                    </a>


                    <a class="nav-item nav-link"
                       data-toggle="tab"
                       href="#tab-pane-2">

                        Additional Information

                    </a>


                    <a class="nav-item nav-link"
                       data-toggle="tab"
                       href="#tab-pane-3">

                        Reviews

                    </a>

                </div>


                <!-- Tab Content -->
                <div class="tab-content">


                    <!-- Description Tab -->
                    <div class="tab-pane fade show active"
                         id="tab-pane-1">

                        <h4 class="mb-3">
                            Product Description
                        </h4>

                        <p class="product-description">

                            <asp:Label ID="lblLongDescription"
                                runat="server" />

                        </p>

                    </div>


                    <!-- Additional Information Tab -->
                    <div class="tab-pane fade"
                         id="tab-pane-2">

                        <h4 class="mb-3">
                            Additional Information
                        </h4>

                        <p class="product-description">

                            <asp:Label ID="lblAdditionalDescription"
                                runat="server" />

                        </p>

                    </div>


                    <!-- Reviews Tab -->
                    <div class="tab-pane fade"
                         id="tab-pane-3">

                        <h4 class="mb-3">
                            Customer Reviews
                        </h4>

                        <p class="text-muted">
                            Customer reviews will be available soon.
                        </p>

                    </div>

                </div>

            </div>

        </div>
        <!-- Product Description Tabs End -->

    </div>
    <!-- Product Details End -->

        <script>

        // =========================================
        // Load existing cart items
        // =========================================

        function loadCartItems() {

            fetch('<%= ResolveUrl("~/User/ShopDetails.aspx/GetCartItems") %>', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },
                body: '{}',
                credentials: 'same-origin'
            })
                .then(response => response.json())
                .then(result => {

                    var data = result.d;

                    if (!data || !data.success)
                        return;

                    data.items.forEach(function (item) {

                        // Quick cart is only for products without variants.
                        if (item.variantId !== null)
                            return;

                        var card = document.querySelector(
                            '.cart-control[data-product-id="' +
                            item.productId + '"]'
                        );

                        if (!card)
                            return;

                        updateCartDisplay(card, item.quantity);

                    });

                })
                .catch(error => console.error('Load cart error:', error));
        }


        // =========================================
        // Update cart display
        // =========================================

        function updateCartDisplay(card, quantity) {

            var addButton = card.querySelector('.add-cart-btn');
            var quantityControl = card.querySelector('.quantity-control');
            var quantityValue = card.querySelector('.quantity-value');

            if (quantity <= 0) {

                addButton.classList.remove('d-none');
                quantityControl.classList.add('d-none');

                quantityValue.innerText = '0';

            }
            else {

                addButton.classList.add('d-none');
                quantityControl.classList.remove('d-none');

                quantityValue.innerText = quantity;

            }
        }


        // =========================================
        // Add / Decrease cart quantity
        // =========================================


            function changeCart(button, action) {

                var card = button.closest('.cart-control');
                if (!card) return;

                var productId = parseInt(card.dataset.productId);
                if (!productId || productId <= 0) return;

                // المنتج ذو الخيارات: لازم اختيار الـ variant أولاً
                var hasOptions = document.querySelectorAll('.variant-option select').length > 0;
                var variantValue = document.getElementById('hfVariantID').value;
                var variantId = variantValue ? parseInt(variantValue) : null;

                if (hasOptions && !variantId) {
                    showToast('Please select all product options first.', 'warning');
                    return;
                }

                var buttons = card.querySelectorAll('button');
                buttons.forEach(function (item) { item.disabled = true; });

                fetch('<%= ResolveUrl("~/User/ShopDetails.aspx/UpdateCart") %>', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json; charset=utf-8' },
        body: JSON.stringify({
            productId: productId,
            variantId: variantId,
            action: action
        }),
        credentials: 'same-origin'
    })
    .then(function (response) { return response.json(); })
    .then(function (result) {

        var data = result.d;

        if (!data || !data.success) {
            if (data && data.loginRequired) {
                window.location.href = '<%= ResolveUrl("~/User/Login.aspx") %>';
                return;
            }
            showToast(data && data.message ? data.message : 'Unable to update cart.', 'warning');
            return;
        }

        updateCartDisplay(card, data.itemQuantity);

        var badge = document.getElementById('cartCount');
        if (badge && data.cartCount !== undefined) badge.innerText = data.cartCount;
    })
               .catch(function (error) {
                   console.error('Update cart error:', error);
                   showToast('Unable to update cart. Please try again.', 'error');
               })
               .finally(function () {
                   buttons.forEach(function (item) { item.disabled = false; });
               });
       }

        document.addEventListener(
            'DOMContentLoaded',
            loadCartItems
        );

</script>
</asp:Content>
