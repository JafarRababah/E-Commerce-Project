<%@ Page Title="Shop"
    Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="Shop.aspx.cs"
    Inherits="EcommerceSite.User.Shop" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        window.onload = function () {
            var seconds = 5;
            setTimeout(function () {
                document.getElementById("<%=lblMsg.ClientID%>").style.display = "none";
            }, seconds * 1000);
        };
    </script>
    <style>
        .cart-control {
    display: inline-flex;
    align-items: center;
    min-height: 36px;
}

.quantity-control {
    display: flex;
    align-items: center;
    border: 1px solid #007bff;
    border-radius: 6px;
    overflow: hidden;
    background: #fff;
}

.quantity-btn {
    width: 34px;
    height: 34px;
    border: none;
    background: #f0f6ff;
    color: #007bff;
    cursor: pointer;
    transition: .2s;
}

.quantity-btn:hover {
    background: #007bff;
    color: #fff;
}

.quantity-value {
    min-width: 38px;
    text-align: center;
    font-weight: 600;
    color: #333;
}

.cart-control button:disabled {
    opacity: .5;
    cursor: wait;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- EnableEventValidation="false" -->
    <!-- Page Header Start -->
    <div class="container-fluid bg-secondary mb-5">
        <div class="d-flex flex-column align-items-center justify-content-center" style="min-height: 300px">
            <h1 class="font-weight-semi-bold text-uppercase mb-3">Our Shop</h1>
            <div class="d-inline-flex">
                <p class="m-0"><a href="">Home</a></p>
                <p class="m-0 px-2">-</p>
                <p class="m-0">Shop</p>
            </div>
        </div>
    </div>
    <!-- Page Header End -->
    <div class="mb-4">
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
    </div>

    <!-- Shop Start -->
    <div class="container-fluid pt-5">
        <div class="row px-xl-5">
            <!-- Shop Sidebar Start -->
            <div class="col-lg-3 col-md-12">
                <!-- Price Start -->
                <div class="border-bottom mb-4 pb-4">
                    <h5 class="font-weight-semi-bold mb-4">Filter by price</h5>
                    <div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" checked id="price-all">
                            <label class="custom-control-label" for="price-all">All Price</label>
                            <span class="badge border font-weight-normal">1000</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="price-1">
                            <label class="custom-control-label" for="price-1">$0 - $100</label>
                            <span class="badge border font-weight-normal">150</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="price-2">
                            <label class="custom-control-label" for="price-2">$100 - $200</label>
                            <span class="badge border font-weight-normal">295</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="price-3">
                            <label class="custom-control-label" for="price-3">$200 - $300</label>
                            <span class="badge border font-weight-normal">246</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="price-4">
                            <label class="custom-control-label" for="price-4">$300 - $400</label>
                            <span class="badge border font-weight-normal">145</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between">
                            <input type="checkbox" class="custom-control-input" id="price-5">
                            <label class="custom-control-label" for="price-5">$400 - $500</label>
                            <span class="badge border font-weight-normal">168</span>
                        </div>
                    </div>
                </div>
                <!-- Price End -->

                <!-- Color Start -->
                <div class="border-bottom mb-4 pb-4">
                    <h5 class="font-weight-semi-bold mb-4">Filter by color</h5>
                    <div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" checked id="color-all">
                            <label class="custom-control-label" for="price-all">All Color</label>
                            <span class="badge border font-weight-normal">1000</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="color-1">
                            <label class="custom-control-label" for="color-1">Black</label>
                            <span class="badge border font-weight-normal">150</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="color-2">
                            <label class="custom-control-label" for="color-2">White</label>
                            <span class="badge border font-weight-normal">295</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="color-3">
                            <label class="custom-control-label" for="color-3">Red</label>
                            <span class="badge border font-weight-normal">246</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="color-4">
                            <label class="custom-control-label" for="color-4">Blue</label>
                            <span class="badge border font-weight-normal">145</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between">
                            <input type="checkbox" class="custom-control-input" id="color-5">
                            <label class="custom-control-label" for="color-5">Green</label>
                            <span class="badge border font-weight-normal">168</span>
                        </div>
                    </div>
                </div>
                <!-- Color End -->

                <!-- Size Start -->
                <div class="mb-5">
                    <h5 class="font-weight-semi-bold mb-4">Filter by size</h5>
                    <div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" checked id="size-all">
                            <label class="custom-control-label" for="size-all">All Size</label>
                            <span class="badge border font-weight-normal">1000</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="size-1">
                            <label class="custom-control-label" for="size-1">XS</label>
                            <span class="badge border font-weight-normal">150</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="size-2">
                            <label class="custom-control-label" for="size-2">S</label>
                            <span class="badge border font-weight-normal">295</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="size-3">
                            <label class="custom-control-label" for="size-3">M</label>
                            <span class="badge border font-weight-normal">246</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between mb-3">
                            <input type="checkbox" class="custom-control-input" id="size-4">
                            <label class="custom-control-label" for="size-4">L</label>
                            <span class="badge border font-weight-normal">145</span>
                        </div>
                        <div class="custom-control custom-checkbox d-flex align-items-center justify-content-between">
                            <input type="checkbox" class="custom-control-input" id="size-5">
                            <label class="custom-control-label" for="size-5">XL</label>
                            <span class="badge border font-weight-normal">168</span>
                        </div>
                    </div>
                </div>
                <!-- Size End -->
            </div>
            <!-- Shop Sidebar End -->


            <!-- Shop Product Start -->
            <div class="col-lg-9 col-md-12">
                <div class="row pb-3">
                    <div class="col-12 pb-1">
                        <div class="d-flex align-items-center justify-content-between mb-4">
                            <div action="">
                                <div class="input-group">
                                                                            <asp:TextBox
                                                                                ID="txtSearchInput"
                                                                                runat="server"
                                                                                CssClass="form-control"
                                                                                ClientIDMode="Static"
                                                                                Placeholder="Search by name"
                                                                                AutoCompleteType="Disabled" />

                                    <div class="input-group-append">
                                   
                                        <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CssClass="input-group-text bg-transparent text-primary">
                                            <i class="fa fa-search"></i>
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnReset" runat="server" OnClick="btnReset_Click" CssClass="input-group-text bg-transparent text-primary">
                                             <i class="fas fa-sync-alt"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="dropdown ml-4">
                                <div class="input-group">
                                  
                                    <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlSortBy_SelectedIndexChanged">
                                        <asp:ListItem Value="0">Sort By</asp:ListItem>
                                        <asp:ListItem Value="1">Latest</asp:ListItem>
                                        <asp:ListItem Value="2">A to Z</asp:ListItem>
                                        <asp:ListItem Value="3">Price</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:LinkButton ID="btnSortReset" runat="server" CssClass="input-group-text bg-transparent text-primary" OnClick="btnSortReset_Click" >
                                      <i class="fas fa-sync-alt"></i>
                                    </asp:LinkButton>
                                </div>

                            </div>
                        </div>
                    </div>
                    <asp:Repeater ID="rProducts" runat="server" >
                        <ItemTemplate>
                        <div class="col-lg-4 col-md-6 col-sm-12 pb-1">
                            <div class="card product-item border-0 mb-4 h-100">
                                <div class="card-header product-img position-relative overflow-hidden bg-transparent border p-0">
                                   <a href='<%# ResolveUrl("~/User/ShopDetails.aspx") + "?ProductID=" + Eval("ProductID") %>'>
                                    <img class="img-fluid w-100" src='<%# EcommerceSite.clsUtils.GetImageUrl(Eval("ImageURL")) %>' alt="">
                                </a>
                                       </div>
                                <div class="card-body border-left border-right text-center p-0 pt-4 pb-3">
                                    <h6 class="text-truncate mb-3"> <%# Eval("ShortDescription") %></h6>
                                    <div class="d-flex justify-content-center">
                                        <h6> <%# Eval("Price") %></h6>
                                        <h6 class="text-muted ml-2"><del>$123.00</del></h6>
                                    </div>
                                </div>
   <asp:PlaceHolder
    ID="phQuickCart"
    runat="server"
    Visible='<%# !Convert.ToBoolean(Eval("HasVariants")) %>'>

    <div class="cart-control"
         data-product-id='<%# Eval("ProductID") %>'>

        <button type="button"
            class="btn btn-sm btn-outline-primary add-cart-btn"
            onclick="changeCart(this, 'Add')">

            <i class="fas fa-shopping-cart mr-1"></i>
            Add To Cart
        </button>

        <div class="quantity-control d-none">

            <button type="button"
                class="quantity-btn minus-btn"
                onclick="changeCart(this, 'Decrease')">

                <i class="fas fa-minus"></i>
            </button>

            <span class="quantity-value">0</span>

            <button type="button"
                class="quantity-btn plus-btn"
                onclick="changeCart(this, 'Add')">

                <i class="fas fa-plus"></i>
            </button>

        </div>

    </div>

</asp:PlaceHolder>

<asp:PlaceHolder
    ID="phChooseOptions"
    runat="server"
    Visible='<%# Convert.ToBoolean(Eval("HasVariants")) %>'>

    <div class="text-center p-2">

        <a class="btn btn-sm btn-outline-primary"
           href='<%# ResolveUrl("~/User/ShopDetails.aspx") + "?ProductID=" + Eval("ProductID") %>'>

            <i class="fas fa-sliders-h mr-1"></i>
            Choose Options

        </a>

    </div>

</asp:PlaceHolder>
                            </div>
                        </div>

                        </ItemTemplate>
                    </asp:Repeater>


                </div>
        </div>
        <!-- Shop Product End -->
    </div>
    </div>
   
    <!-- Shop End -->
    <script>

        // =========================================
        // Load existing cart items
        // =========================================

        function loadCartItems() {

            fetch('<%= ResolveUrl("~/User/Shop.aspx/GetCartItems") %>', {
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

            if (!card)
                return;

            var productId = parseInt(card.dataset.productId);

            if (!productId || productId <= 0)
                return;

            var buttons = card.querySelectorAll('button');

            buttons.forEach(function (item) {
                item.disabled = true;
            });

            fetch('Shop.aspx/UpdateCart', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },
                body: JSON.stringify({
                    productId: productId,
                    variantId: null,
                    action: action
                })
            })
                .then(function (response) {

                    return response.json();

                })
                .then(function (result) {

                    var data = result.d;

                    if (!data || !data.success) {

                        if (data && data.loginRequired) {

                            window.location.href =
                    '<%= ResolveUrl("~/User/Login.aspx") %>';

                return;
            }

                        showToast(
                data && data.message
                    ? data.message
                                : 'Unable to update cart.', 'warning'
            );

            return;
        }

        updateCartDisplay(card, data.itemQuantity);

    })
                .catch(function (error) {

                    console.error('Update cart error:', error);

                    showToast('Unable to update cart. Please try again.');

                })
                .finally(function () {

                    buttons.forEach(function (item) {
                        item.disabled = false;
                    });

                });
        }

        document.addEventListener(
            'DOMContentLoaded',
            loadCartItems
        );

</script>

</asp:Content>
