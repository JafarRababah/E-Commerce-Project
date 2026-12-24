<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ProductVariants.aspx.cs" Inherits="EcommerceSite.Admin.ProductVariants" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="pcoded-inner-content pt-0">
        <div class="align-align-self-end">
            <asp:Label ID="lblMsg" runat="server" Visible="false"></asp:Label>
        </div>

        <!-- ============ Main product ============ -->
        <div class="card mb-4">
            <div class="card-body">
                <div class="d-flex align-items-center flex-wrap">

                    <asp:Image ID="imgProduct" runat="server" Width="90" Height="90"
                        CssClass="img-thumbnail mr-3" Style="object-fit: contain;" Visible="false" />

                    <div class="flex-grow-1">
                        <h4 class="mb-1">
                            <asp:Label ID="lblProductName" runat="server" />
                        </h4>
                        <div class="text-muted">
                            Category:
                            <asp:Label ID="lblCategory" runat="server" />
                            &nbsp;|&nbsp; Base price:
                            <asp:Label ID="lblBasePrice" runat="server" />
                            QAR
                        </div>
                    </div>

                    <div>
                        <asp:HyperLink ID="lnkEditProduct" runat="server"
                            CssClass="btn btn-outline-info btn-sm">Edit product</asp:HyperLink>

                        <asp:HyperLink ID="lnkBack" runat="server"
                            NavigateUrl="~/Admin/ProductList.aspx"
                            CssClass="btn btn-outline-dark btn-sm">Product list</asp:HyperLink>
                    </div>

                </div>
            </div>
        </div>

        <!-- ============ 1. Options ============ -->
        <div class="card mb-4">
            <div class="card-body">

                <h5 class="card-title">1. Options</h5>
                <p class="text-muted">
                    Define the attributes that distinguish the items of this product
                    (for example Size, Color, Volume), then list the values of each one.
                </p>

                <asp:Panel ID="pnlNoOptions" runat="server" CssClass="alert alert-info">
                    This product has no options yet.
                    <asp:LinkButton ID="btnLoadTemplate" runat="server"
                        Text="Load options for this category"
                        CssClass="btn btn-sm btn-info ml-2"
                        CausesValidation="false"
                        OnClick="btnLoadTemplate_Click" />
                </asp:Panel>

                <asp:Repeater ID="rGroups" runat="server"
                    OnItemDataBound="rGroups_ItemDataBound"
                    OnItemCommand="rGroups_ItemCommand">
                    <ItemTemplate>

                        <div class="border rounded p-3 mb-3">

                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <h6 class="mb-0"><%#: Eval("OptionName") %></h6>

                                <asp:LinkButton ID="btnDeleteGroup" runat="server"
                                    CommandName="DeleteGroup"
                                    CommandArgument='<%# Eval("OptionGroupID") %>'
                                    CssClass="btn btn-sm btn-outline-danger"
                                    CausesValidation="false"
                                    OnClientClick="return confirm('Delete this option and all its values?');">
                                    Delete option
                                </asp:LinkButton>
                            </div>

                            <div class="mb-2">
                                <asp:Repeater ID="rValues" runat="server"
                                    OnItemCommand="rValues_ItemCommand">
                                    <ItemTemplate>
                                        <span class="badge badge-info p-2 mr-1 mb-1" style="font-size: 13px;">
                                            <%#: Eval("ValueName") %>
                                            <asp:LinkButton ID="btnDeleteValue" runat="server"
                                                CommandName="DeleteValue"
                                                CommandArgument='<%# Eval("OptionValueID") %>'
                                                CssClass="text-white ml-1"
                                                CausesValidation="false"
                                                ToolTip="Delete value"
                                                OnClientClick="return confirm('Delete this value?');">&times;</asp:LinkButton>
                                        </span>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>

                            <asp:Panel runat="server" CssClass="input-group" Style="max-width: 380px;"
                                DefaultButton="btnAddValue">
                                <asp:TextBox ID="txtNewValue" runat="server" CssClass="form-control"
                                    MaxLength="50" placeholder="New value (e.g. 50ml)" />
                                <div class="input-group-append">
                                    <asp:LinkButton ID="btnAddValue" runat="server"
                                        CommandName="AddValue"
                                        CommandArgument='<%# Eval("OptionGroupID") %>'
                                        CssClass="btn btn-info"
                                        CausesValidation="false">Add value</asp:LinkButton>
                                </div>
                            </asp:Panel>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

                <asp:Panel runat="server" CssClass="input-group mt-3" Style="max-width: 420px;"
                    DefaultButton="btnAddGroup">
                    <asp:TextBox ID="txtNewGroup" runat="server" CssClass="form-control"
                        MaxLength="50" placeholder="New option name (e.g. Size)" />
                    <div class="input-group-append">
                        <asp:LinkButton ID="btnAddGroup" runat="server" CssClass="btn btn-info"
                            CausesValidation="false" OnClick="btnAddGroup_Click">Add option</asp:LinkButton>
                    </div>
                </asp:Panel>

            </div>
        </div>

        <!-- ============ 2. Add variant ============ -->
        <asp:Label ID="lblAddHint" runat="server" Visible="false"
            CssClass="alert alert-warning d-block"
            Text="Add at least one value to every option to start creating variants." />

        <asp:Panel ID="pnlAddVariant" runat="server" DefaultButton="btnAddVariant">
            <div class="card mb-4">
                <div class="card-body">

                    <h5 class="card-title">2. Add a variant</h5>
                    <p class="text-muted">
                        Each variant is a separate item of this product with its own price and quantity.
                    </p>

                    <div class="row">
                        <asp:Repeater ID="rAddOptions" runat="server"
                            OnItemDataBound="rAddOptions_ItemDataBound">
                            <ItemTemplate>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label><%#: Eval("OptionName") %></label>
                                        <asp:HiddenField ID="hfGroupID" runat="server"
                                            Value='<%# Eval("OptionGroupID") %>' />
                                        <asp:DropDownList ID="ddlValue" runat="server"
                                            CssClass="form-control" />
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="row">
                        <div class="col-md-3">
                            <div class="form-group">
                                <label>SKU (optional)</label>
                                <asp:TextBox ID="txtSku" runat="server" CssClass="form-control"
                                    MaxLength="50" placeholder="Auto-generated if empty" />
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label>Price (QAR)</label>
                                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"
                                    placeholder="Empty = base price" />
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label>Quantity</label>
                                <asp:TextBox ID="txtQty" runat="server" CssClass="form-control"
                                    TextMode="Number" Text="0" />
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label>&nbsp;</label>
                                <div>
                                    <asp:CheckBox ID="cbActive" runat="server" Checked="true" Text="&nbsp;Active" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:LinkButton ID="btnAddVariant" runat="server" CssClass="btn btn-info"
                        CausesValidation="false" OnClick="btnAddVariant_Click">Add variant</asp:LinkButton>

                    <asp:LinkButton ID="btnGenerate" runat="server" CssClass="btn btn-outline-info ml-2"
                        CausesValidation="false" OnClick="btnGenerate_Click"
                        OnClientClick="return confirm('Create every missing combination using the price and quantity above?');">
                        Generate all combinations
                    </asp:LinkButton>

                </div>
            </div>
        </asp:Panel>

        <!-- ============ 3. Variants list ============ -->
        <div class="card mb-4">
            <div class="card-body">

                <h5 class="card-title">3. Variants</h5>
                <p class="text-muted">
                    <asp:Label ID="lblVariantSummary" runat="server" />
                </p>

                <div class="table-responsive">
                    <asp:GridView ID="gvVariants" runat="server"
                        AutoGenerateColumns="false"
                        DataKeyNames="VariantID"
                        CssClass="table table-bordered table-hover"
                        GridLines="None"
                        EmptyDataText="No variants yet. Add the first one above."
                        OnRowEditing="gvVariants_RowEditing"
                        OnRowCancelingEdit="gvVariants_RowCancelingEdit"
                        OnRowUpdating="gvVariants_RowUpdating"
                        OnRowDeleting="gvVariants_RowDeleting">
                        <Columns>

                            <asp:TemplateField HeaderText="Variant">
                                <ItemTemplate>
                                    <strong><%#: Eval("Description") %></strong>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <strong><%#: Eval("Description") %></strong>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SKU">
                                <ItemTemplate>
                                    <%#: Eval("SKU") %>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtEditSku" runat="server"
                                        CssClass="form-control form-control-sm" MaxLength="50"
                                        Text='<%# Eval("SKU") %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Price (QAR)">
                                <ItemTemplate>
                                    <%# FormatPrice(Eval("PriceOverride")) %>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtEditPrice" runat="server"
                                        CssClass="form-control form-control-sm"
                                        placeholder="Empty = base price"
                                        Text='<%# PriceToText(Eval("PriceOverride")) %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Quantity">
                                <ItemTemplate>
                                    <%# Eval("Quantity") %>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtEditQty" runat="server"
                                        CssClass="form-control form-control-sm" TextMode="Number"
                                        Text='<%# Eval("Quantity") %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <%# Convert.ToBoolean(Eval("IsActive"))
                                            ? "<span class='badge badge-success'>Active</span>"
                                            : "<span class='badge badge-secondary'>Inactive</span>" %>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="cbEditActive" runat="server" Text="&nbsp;Active"
                                        Checked='<%# Convert.ToBoolean(Eval("IsActive")) %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit"
                                        CssClass="btn btn-sm btn-outline-info"
                                        CausesValidation="false">Edit</asp:LinkButton>

                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Delete this variant?');">Delete</asp:LinkButton>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:LinkButton ID="lnkUpdate" runat="server" CommandName="Update"
                                        CssClass="btn btn-sm btn-info"
                                        CausesValidation="false">Save</asp:LinkButton>

                                    <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cancel"
                                        CssClass="btn btn-sm btn-outline-dark"
                                        CausesValidation="false">Cancel</asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>

            </div>
        </div>

    </div>

</asp:Content>
