
<%@ Page Title="Shopping Cart" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="Cart.aspx.cs"
    Inherits="EcommerceSite.User.Cart" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .cart-page {
            background: #f8f9fa;
            padding: 45px 0 60px;
            min-height: 550px;
        }

        .cart-title {
            font-weight: 700;
            color: #3d464d;
            margin-bottom: 8px;
        }

        .cart-subtitle {
            color: #888;
            margin-bottom: 30px;
        }

        .cart-card {
            background: #fff;
            border-radius: 12px;
            padding: 25px;
            box-shadow: 0 3px 18px rgba(0,0,0,.05);
            border: 1px solid #eee;
            margin-bottom: 25px;
        }

        .cart-table {
            width: 100%;
            border-collapse: collapse;
        }

        .cart-table th {
            background: #f5f7fa;
            color: #555;
            font-size: 13px;
            font-weight: 700;
            padding: 16px 12px;
            border-bottom: 1px solid #eee;
            text-align: center;
        }

        .cart-table td {
            padding: 18px 12px;
            border-bottom: 1px solid #eee;
            vertical-align: middle;
            text-align: center;
        }

        .cart-product {
            display: flex;
            align-items: center;
            text-align: left;
            min-width: 210px;
        }

        .cart-product img {
            width: 75px;
            height: 75px;
            object-fit: contain;
            border: 1px solid #eee;
            border-radius: 8px;
            margin-right: 15px;
            padding: 5px;
        }

        .cart-product-name {
            color: #444;
            font-weight: 600;
            font-size: 14px;
        }

        .cart-price {
            color: #444;
            font-weight: 600;
            white-space: nowrap;
        }

        .cart-quantity {
            display: inline-flex;
            align-items: center;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            overflow: hidden;
            background: #fff;
        }

        .cart-quantity button {
            width: 34px;
            height: 36px;
            border: none;
            background: #f2f6fc;
            color: #007bff;
            cursor: pointer;
        }

        .cart-quantity button:hover {
            background: #007bff;
            color: #fff;
        }

        .cart-quantity button:disabled {
            opacity: .5;
            cursor: wait;
        }

        .cart-quantity span {
            min-width: 40px;
            font-weight: 600;
            color: #333;
        }

        .cart-line-total {
            color: #007bff;
            font-weight: 700;
            white-space: nowrap;
        }

        .cart-remove {
            border: none;
            background: #fff0f0;
            color: #dc3545;
            border-radius: 7px;
            width: 35px;
            height: 35px;
            cursor: pointer;
        }

        .cart-remove:hover {
            background: #dc3545;
            color: #fff;
        }

        .summary-title {
            font-weight: 700;
            color: #3d464d;
            padding-bottom: 18px;
            border-bottom: 1px solid #eee;
            margin-bottom: 20px;
        }

        .summary-row {
            display: flex;
            justify-content: space-between;
            margin-bottom: 17px;
            color: #666;
            font-size: 14px;
        }

        .summary-total {
            border-top: 1px solid #eee;
            padding-top: 18px;
            margin-top: 20px;
            font-size: 18px;
            font-weight: 700;
            color: #333;
        }

        .checkout-btn {
            width: 100%;
            padding: 14px;
            border-radius: 7px;
            font-weight: 700;
            margin-top: 20px;
        }

        .empty-cart {
            text-align: center;
            padding: 65px 20px;
        }

        .empty-cart i {
            font-size: 65px;
            color: #d5dce5;
            margin-bottom: 20px;
        }

        .empty-cart h4 {
            color: #444;
            font-weight: 700;
        }

        .empty-cart p {
            color: #999;
            margin: 12px 0 25px;
        }

        @media(max-width:767px) {
            .cart-page {
                padding: 25px 0;
            }

            .cart-card {
                padding: 15px;
            }

            .cart-table th,
            .cart-table td {
                padding: 12px 8px;
                font-size: 12px;
            }

            .cart-product img {
                width: 55px;
                height: 55px;
                margin-right: 8px;
            }

            .cart-product-name {
                font-size: 12px;
            }
        }
            #toastContainer {
        position: fixed;
        top: 20px;
        right: 20px;
        z-index: 99999;
        display: flex;
        flex-direction: column;
        gap: 10px;
    }

    .app-toast {
        min-width: 260px;
        max-width: 340px;
        padding: 14px 18px;
        border-radius: 8px;
        background: #fff;
        color: #333;
        font-size: 14px;
        box-shadow: 0 4px 18px rgba(0,0,0,.15);
        border-left: 5px solid #17a2b8;
        opacity: 0;
        transform: translateX(30px);
        transition: all .3s ease;
    }

    .app-toast.show {
        opacity: 1;
        transform: translateX(0);
    }
    .app-toast.warning { border-left-color: #ffc107; }
    .app-toast.success { border-left-color: #28a745; }
    .app-toast.error   { border-left-color: #dc3545; }
    .app-toast.info    { border-left-color: #17a2b8; }
        
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="cart-page">

        <div class="container">

            <!-- Header -->
            <div class="mb-4">
                <h2 class="cart-title">
                    <i class="fas fa-shopping-cart text-primary mr-2"></i>
                    Shopping Cart
                </h2>

                <p class="cart-subtitle">
                    Review your products before checkout.
                </p>
            </div>

            <!-- Empty Cart -->
            <asp:Panel ID="pnlEmptyCart"
                runat="server"
                Visible="false"
                ClientIDMode="Static"
                CssClass="cart-card empty-cart">

                <i class="fas fa-shopping-basket"></i>

                <h4>Your Shopping Cart is Empty</h4>

                <p>
                    You haven't added any products to your cart yet.
                </p>

                <a href="Shop.aspx"
                   class="btn btn-primary px-4 py-2">
                    Continue Shopping
                </a>

            </asp:Panel>

            <!-- Cart Content -->
            <asp:Panel ID="pnlCartContent"
                runat="server"
                ClientIDMode="Static"
                Visible="false">

                <div class="row">

                    <!-- Products -->
                    <div class="col-lg-8">

                        <div class="cart-card">

                            <div class="table-responsive">

                                <table class="cart-table">

                                    <thead>
                                        <tr>
                                            <th class="text-left">Product</th>
                                            <th>Price</th>
                                            <th>Quantity</th>
                                            <th>Total</th>
                                            <th>Remove</th>
                                        </tr>
                                    </thead>

                                    <tbody id="cartTableBody">

                                        <asp:Repeater ID="rCart"
                                            runat="server">

                                            <ItemTemplate>

                                               <tr class="cart-row"
    data-product-id='<%# Eval("ProductID") %>'
    data-variant-id='<%# Eval("VariantID") == DBNull.Value ? "" : Eval("VariantID") %>'
    data-price='<%# Convert.ToDecimal(Eval("Price")).ToString(System.Globalization.CultureInfo.InvariantCulture) %>'>

                                                    <td>
                                                        <div class="cart-product">

                                                            <img src='<%# ResolveUrl(Convert.ToString(Eval("ImageURL"))) %>'
                                                                 alt="Product" />

                                                            <div>
    <span class="cart-product-name">
        <%#: Eval("ShortDescription") %>
    </span>

    <br />

    <small class="text-muted">
        <%#: Eval("VariantDescription") %>
    </small>
</div>

                                                        </div>
                                                    </td>

                                                    <td class="cart-price">
                                                        <span class="unit-price">
                                                            <%# Convert.ToDecimal(Eval("Price")).ToString("N2") %>
                                                        </span>
                                                        QAR
                                                    </td>

                                                    <td>

                                                        <div class="cart-quantity">

                                                            <button type="button"
                                                                onclick="updateCartPage(this,'Decrease')">
                                                                <i class="fas fa-minus"></i>
                                                            </button>

                                                            <span class="item-quantity">
                                                                <%# Eval("Quantity") %>
                                                            </span>

                                                            <button type="button"
                                                                onclick="updateCartPage(this,'Add')">
                                                                <i class="fas fa-plus"></i>
                                                            </button>

                                                        </div>

                                                    </td>

                                                    <td class="cart-line-total">
                                                        <span class="line-total">
                                                            <%# Convert.ToDecimal(Eval("LineTotal")).ToString("N2") %>
                                                        </span>
                                                        QAR
                                                    </td>

                                                    <td>

                                                        <button type="button"
                                                            class="cart-remove"
                                                            title="Remove Product"
                                                            onclick="updateCartPage(this,'Remove')">

                                                            <i class="fas fa-trash"></i>

                                                        </button>

                                                    </td>

                                                </tr>

                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </tbody>

                                </table>

                            </div>

                            <div class="mt-4">
                                <a href="Shop.aspx"
                                   class="btn btn-outline-primary">

                                    <i class="fas fa-arrow-left mr-2"></i>
                                    Continue Shopping

                                </a>
                            </div>

                        </div>

                    </div>

                    <!-- Cart Summary -->
                    <div class="col-lg-4">

                        <div class="cart-card">

                            <h4 class="summary-title">
                                Cart Summary
                            </h4>

                            <div class="summary-row">
                                <span>Subtotal</span>

                                <strong>
                                    <asp:Label ID="lblSubtotal"
                                        runat="server"
                                        ClientIDMode="Static" />
                                </strong>
                            </div>

                            <div class="summary-row">
                                <span>Shipping</span>

                                <strong>Calculated at checkout</strong>
                            </div>

                            <div class="summary-row summary-total">
                                <span>Total</span>

                                <strong>
                                    <asp:Label ID="lblTotal"
                                        runat="server"
                                        ClientIDMode="Static" />
                                </strong>
                            </div>

                            <a href="Checkout.aspx"
                               class="btn btn-primary checkout-btn">

                                Proceed To Checkout
                                <i class="fas fa-arrow-right ml-2"></i>

                            </a>

                        </div>

                    </div>

                </div>

            </asp:Panel>

            <asp:Label ID="lblCartMessage"
                runat="server"
                ClientIDMode="Static"
                CssClass="d-none" />

        </div>

    </div>
    
<script>

    function updateCartPage(button, action) {

        var row = button.closest('.cart-row');

        if (!row) return;

        var productId = parseInt(row.dataset.productId);
        var variantId = row.dataset.variantId
            ? parseInt(row.dataset.variantId)
            : null;

        var buttons = row.querySelectorAll('button');

        buttons.forEach(function (btn) {
            btn.disabled = true;
        });

        fetch('<%= ResolveUrl("~/User/Shop.aspx/UpdateCart") %>', {
            method: 'POST',

            headers: {
                'Content-Type': 'application/json; charset=utf-8'
            },

            body: JSON.stringify({
                productId: productId,
                variantId: variantId,
                action: action
            }),

            credentials: 'same-origin'
        })

        .then(response => {
            if (!response.ok) {
                throw new Error("Server error");
            }

            return response.json();
        })

        .then(result => {

            var data = result.d;

            if (data.loginRequired) {
                window.location.href =
                    '<%= ResolveUrl("~/User/Login.aspx") %>';
                return;
            }

            if (!data.success) {
                showToast(data.message || "Unable to update cart.");
                return;
            }

            var quantity = data.itemQuantity;

            if (quantity <= 0) {

                row.remove();

            } else {

                row.querySelector('.item-quantity').innerText =
                    quantity;

                var price = parseFloat(row.dataset.price);

                var lineTotal = price * quantity;

                row.querySelector('.line-total').innerText =
                    lineTotal.toFixed(2);
            }

            // Update subtotal and total
            calculateCartTotal();

            // Update main cart badge
            var cartBadge = document.getElementById('cartCount');

            if (cartBadge) {
                cartBadge.innerText = data.cartCount;
            }

            // Show empty cart if no products remain
            var remainingRows =
                document.querySelectorAll('.cart-row');

            if (remainingRows.length === 0) {

                document.getElementById('pnlCartContent')
                    .style.display = 'none';

                document.getElementById('pnlEmptyCart')
                    .style.display = 'block';
            }

        })

        .catch(error => {
            console.error(error);
            showToast("Something went wrong. Please try again.");
        })

        .finally(function () {
            buttons.forEach(function (btn) {
                btn.disabled = false;
            });
        });
    }


    function calculateCartTotal() {

        var rows = document.querySelectorAll('.cart-row');

        var subtotal = 0;

        rows.forEach(function (row) {

            var price = parseFloat(row.dataset.price);

            var quantity = parseInt(
                row.querySelector('.item-quantity').innerText
            );

            subtotal += price * quantity;

        });

        var formattedTotal = subtotal.toFixed(2) + " QAR";

        document.getElementById('lblSubtotal').innerText =
            formattedTotal;

        document.getElementById('lblTotal').innerText =
            formattedTotal;
    }

</script>
    <div id="toastContainer"></div>

<script>
    function showToast(message, type) {
        var container = document.getElementById('toastContainer');
        if (!container) return;

        var toast = document.createElement('div');
        toast.className = 'app-toast ' + (type || 'info');
        toast.textContent = message;
        container.appendChild(toast);

        // ظهور بحركة
        setTimeout(function () { toast.classList.add('show'); }, 10);

        // اختفاء بعد 3.5 ثانية
        setTimeout(function () {
            toast.classList.remove('show');
            setTimeout(function () { toast.remove(); }, 300);
        }, 3500);
    }
</script>
</asp:Content>


