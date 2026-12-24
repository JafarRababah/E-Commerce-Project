using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.Admin
{
    public partial class ProductVariants : System.Web.UI.Page
    {
        private readonly ProductVariantDAL dal = new ProductVariantDAL();

        // Filled by LoadProduct / BindOptions on every request
        private decimal _basePrice;
        private int _categoryId;
        private DataTable _values;

        private int ProductID
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        // ==========================================
        // Page life cycle
        // ==========================================

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breakCumbTitle"] = "Product Variants";
            Session["breakCumbPage"] = "Product Variants";

            lblMsg.Visible = false;

            if (ProductID <= 0 || !LoadProduct())
            {
                Response.Redirect("ProductList.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindOptions();
                BindVariants();
            }
        }

        // Header information (runs on every request because the price
        // and the category are needed by the event handlers too)
        private bool LoadProduct()
        {
            DataTable dt = dal.GetProduct(ProductID);

            if (dt.Rows.Count == 0)
                return false;

            DataRow row = dt.Rows[0];

            _basePrice = Convert.ToDecimal(row["Price"]);
            _categoryId = Convert.ToInt32(row["CategoryID"]);

            string categoryName = Convert.ToString(row["CategoryName"]);

            lblProductName.Text = Server.HtmlEncode(Convert.ToString(row["ProductName"]));
            lblCategory.Text = Server.HtmlEncode(categoryName);
            lblBasePrice.Text = _basePrice.ToString("0.00", CultureInfo.InvariantCulture);
            lnkEditProduct.NavigateUrl = "~/Admin/Product.aspx?id=" + ProductID;
            btnLoadTemplate.Text = "Load options for " + Server.HtmlEncode(categoryName);

            if (row["ImageURL"] != DBNull.Value &&
                !string.IsNullOrWhiteSpace(Convert.ToString(row["ImageURL"])))
            {
                imgProduct.ImageUrl = Convert.ToString(clsUtils.GetImageUrl(row["ImageURL"]));
                imgProduct.Visible = true;
            }

            return true;
        }

        // ==========================================
        // Binding
        // ==========================================

        private void BindOptions()
        {
            DataTable groups = dal.GetOptionGroups(ProductID);
            _values = dal.GetOptionValues(ProductID);

            rGroups.DataSource = groups;
            rGroups.DataBind();

            pnlNoOptions.Visible = groups.Rows.Count == 0;

            bool allHaveValues = groups.Rows.Count > 0;

            foreach (DataRow g in groups.Rows)
            {
                int groupId = Convert.ToInt32(g["OptionGroupID"]);

                if (_values.Select("OptionGroupID = " + groupId).Length == 0)
                {
                    allHaveValues = false;
                    break;
                }
            }

            pnlAddVariant.Visible = allHaveValues;
            lblAddHint.Visible = groups.Rows.Count > 0 && !allHaveValues;

            rAddOptions.DataSource = groups;
            rAddOptions.DataBind();
        }

        private void BindVariants()
        {
            DataTable dt = dal.GetVariants(ProductID);

            gvVariants.DataSource = dt;
            gvVariants.DataBind();

            int total = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToBoolean(row["IsActive"]))
                    total += Convert.ToInt32(row["Quantity"]);
            }

            lblVariantSummary.Text = dt.Rows.Count == 0
                ? ""
                : dt.Rows.Count + " variant(s) | total stock of active variants: " + total;
        }

        private void RefreshAll()
        {
            gvVariants.EditIndex = -1;
            BindOptions();
            BindVariants();
        }

        // ==========================================
        // Messages and helpers
        // ==========================================

        private void ShowMessage(string text, string type)
        {
            lblMsg.Visible = true;
            lblMsg.Text = Server.HtmlEncode(text);
            lblMsg.CssClass = "alert alert-" + type + " d-block";
        }

        private void ShowResult(bool ok, string message)
        {
            ShowMessage(message, ok ? "success" : "warning");
        }

        private void ShowError(Exception ex)
        {
            System.Diagnostics.Trace.TraceError("ProductVariants error: " + ex);
            ShowMessage("Something went wrong. Please try again.", "danger");
        }

        private static bool TryParsePrice(string text, out decimal? price)
        {
            price = null;
            text = (text ?? "").Trim();

            if (text.Length == 0)
                return true; // empty = use the base price

            decimal value;

            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
                || value < 0 || value > 1000000000m)
                return false;

            price = Math.Round(value, 2);
            return true;
        }

        private static bool TryParseQuantity(string text, out int quantity)
        {
            quantity = 0;
            text = (text ?? "").Trim();

            if (text.Length == 0)
                return true;

            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity)
                && quantity >= 0;
        }

        // Used by the markup of the variants grid
        protected string FormatPrice(object priceOverride)
        {
            if (priceOverride == null || priceOverride == DBNull.Value)
            {
                return _basePrice.ToString("0.00", CultureInfo.InvariantCulture) +
                       " <small class='text-muted'>(base price)</small>";
            }

            return Convert.ToDecimal(priceOverride).ToString("0.00", CultureInfo.InvariantCulture);
        }

        protected string PriceToText(object priceOverride)
        {
            if (priceOverride == null || priceOverride == DBNull.Value)
                return "";

            return Convert.ToDecimal(priceOverride).ToString("0.00", CultureInfo.InvariantCulture);
        }

        // ==========================================
        // Options: groups and values
        // ==========================================

        protected void btnLoadTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                string message;
                int count = dal.LoadTemplate(ProductID, _categoryId, out message);

                ShowResult(count > 0, message);
                RefreshAll();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            try
            {
                string message;
                int id = dal.AddGroup(ProductID, txtNewGroup.Text, out message);

                ShowResult(id > 0, message);

                if (id > 0)
                {
                    txtNewGroup.Text = "";
                    RefreshAll();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void rGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView drv = (DataRowView)e.Item.DataItem;
            int groupId = Convert.ToInt32(drv["OptionGroupID"]);

            Repeater inner = (Repeater)e.Item.FindControl("rValues");

            inner.DataSource = new DataView(
                _values,
                "OptionGroupID = " + groupId,
                "DisplayOrder, OptionValueID",
                DataViewRowState.CurrentRows);

            inner.DataBind();
        }

        protected void rGroups_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int groupId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out groupId))
                return;

            try
            {
                string message;
                bool ok;

                if (e.CommandName == "AddValue")
                {
                    TextBox txt = (TextBox)e.Item.FindControl("txtNewValue");
                    ok = dal.AddValue(ProductID, groupId, txt.Text, out message);
                }
                else if (e.CommandName == "DeleteGroup")
                {
                    ok = dal.DeleteGroup(ProductID, groupId, out message);
                }
                else
                {
                    return;
                }

                ShowResult(ok, message);

                if (ok)
                    RefreshAll();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void rValues_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteValue")
                return;

            int valueId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out valueId))
                return;

            try
            {
                string message;
                bool ok = dal.DeleteValue(ProductID, valueId, out message);

                ShowResult(ok, message);

                if (ok)
                    RefreshAll();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ==========================================
        // Add variant
        // ==========================================

        protected void rAddOptions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView drv = (DataRowView)e.Item.DataItem;
            int groupId = Convert.ToInt32(drv["OptionGroupID"]);

            DropDownList ddl = (DropDownList)e.Item.FindControl("ddlValue");
            ddl.Items.Add(new ListItem("-- Select --", ""));

            DataView values = new DataView(
                _values,
                "OptionGroupID = " + groupId,
                "DisplayOrder, OptionValueID",
                DataViewRowState.CurrentRows);

            foreach (DataRowView v in values)
            {
                ddl.Items.Add(new ListItem(
                    Convert.ToString(v["ValueName"]),
                    Convert.ToString(v["OptionValueID"])));
            }
        }

        private bool TryReadPriceAndQuantity(out decimal? price, out int quantity)
        {
            quantity = 0;

            if (!TryParsePrice(txtPrice.Text, out price))
            {
                ShowMessage("The price is not valid.", "warning");
                return false;
            }

            if (!TryParseQuantity(txtQty.Text, out quantity))
            {
                ShowMessage("The quantity is not valid.", "warning");
                return false;
            }

            return true;
        }

        private void ClearAddForm()
        {
            txtSku.Text = "";
            txtPrice.Text = "";
            txtQty.Text = "0";
            cbActive.Checked = true;
        }

        protected void btnAddVariant_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<int, int> selection = new Dictionary<int, int>();

                foreach (RepeaterItem item in rAddOptions.Items)
                {
                    HiddenField hf = (HiddenField)item.FindControl("hfGroupID");
                    DropDownList ddl = (DropDownList)item.FindControl("ddlValue");

                    int groupId;
                    int valueId;

                    if (!int.TryParse(hf.Value, out groupId) ||
                        !int.TryParse(ddl.SelectedValue, out valueId))
                    {
                        ShowMessage("Please select a value for every option.", "warning");
                        return;
                    }

                    selection[groupId] = valueId;
                }

                decimal? price;
                int quantity;

                if (!TryReadPriceAndQuantity(out price, out quantity))
                    return;

                string message;
                bool ok = dal.AddVariant(ProductID, selection, txtSku.Text, price,
                    quantity, cbActive.Checked, out message);

                ShowResult(ok, message);

                if (ok)
                {
                    ClearAddForm();
                    RefreshAll();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal? price;
                int quantity;

                if (!TryReadPriceAndQuantity(out price, out quantity))
                    return;

                string message;
                int created = dal.GenerateCombinations(ProductID, price, quantity, out message);

                ShowResult(created > 0, message);

                if (created > 0)
                {
                    ClearAddForm();
                    RefreshAll();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ==========================================
        // Variants grid
        // ==========================================

        protected void gvVariants_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvVariants.EditIndex = e.NewEditIndex;
            BindVariants();
        }

        protected void gvVariants_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvVariants.EditIndex = -1;
            BindVariants();
        }

        protected void gvVariants_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int variantId = Convert.ToInt32(gvVariants.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvVariants.Rows[e.RowIndex];

                string sku = ((TextBox)row.FindControl("txtEditSku")).Text;
                string priceText = ((TextBox)row.FindControl("txtEditPrice")).Text;
                string qtyText = ((TextBox)row.FindControl("txtEditQty")).Text;
                bool isActive = ((CheckBox)row.FindControl("cbEditActive")).Checked;

                decimal? price;
                int quantity;

                if (!TryParsePrice(priceText, out price))
                {
                    ShowMessage("The price is not valid.", "warning");
                    return;
                }

                if (!TryParseQuantity(qtyText, out quantity))
                {
                    ShowMessage("The quantity is not valid.", "warning");
                    return;
                }

                string message;
                bool ok = dal.UpdateVariant(ProductID, variantId, sku, price,
                    quantity, isActive, out message);

                ShowResult(ok, message);

                if (ok)
                {
                    gvVariants.EditIndex = -1;
                    BindVariants();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvVariants_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int variantId = Convert.ToInt32(gvVariants.DataKeys[e.RowIndex].Value);

                string message;
                bool ok = dal.DeleteVariant(ProductID, variantId, out message);

                ShowResult(ok, message);
                RefreshAll();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
