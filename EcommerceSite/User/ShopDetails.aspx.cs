
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.User
{
    public partial class ShopDetails : System.Web.UI.Page
    {
        protected int ProductID
        {
            get
            {
                int id;

                return int.TryParse(
                    Request.QueryString["ProductID"],
                    out id) ? id : 0;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (ProductID > 0)
            {
                BuildProductOptions();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (ProductID <= 0)
                {
                    Response.Redirect("~/User/Shop.aspx");
                    return;
                }

                LoadProductDetails();
                UpdateSelectedVariant();
            }
        }

        // ==========================================
        // 1. Build Dynamic Product Options
        // ==========================================

        private void BuildProductOptions()
        {
            string query = @"
                SELECT
                    g.OptionGroupID,
                    g.OptionName,
                    g.IsRequired,
                    ov.OptionValueID,
                    ov.ValueName,
                    ov.DisplayOrder
                FROM dbo.tblProductOptionGroups g
                LEFT JOIN dbo.tblProductOptionValues ov
                    ON g.OptionGroupID = ov.OptionGroupID
                   AND ov.IsActive = 1
                WHERE g.ProductID = @ProductID
                  AND g.IsActive = 1
                ORDER BY
                    g.DisplayOrder,
                    g.OptionGroupID,
                    ov.DisplayOrder,
                    ov.OptionValueID;";

            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@ProductID", SqlDbType.Int)
                    .Value = ProductID;

                da.Fill(dt);
            }

            phProductOptions.Controls.Clear();

            int currentGroupID = 0;
            DropDownList currentDropDown = null;

            foreach (DataRow row in dt.Rows)
            {
                int groupID =
                    Convert.ToInt32(row["OptionGroupID"]);

                if (groupID != currentGroupID)
                {
                    currentGroupID = groupID;

                    Label lblOption = new Label();
                    lblOption.ID = "lblOption_" + groupID;
                    lblOption.Text =
                        Convert.ToString(row["OptionName"]);

                    Panel optionPanel = new Panel();
                    optionPanel.CssClass = "variant-option";

                    optionPanel.Controls.Add(lblOption);

                    currentDropDown = new DropDownList();

                    currentDropDown.ID =
                        "ddlOption_" + groupID;

                    currentDropDown.CssClass =
                        "form-control";

                    currentDropDown.AutoPostBack = true;

                    currentDropDown.SelectedIndexChanged +=
                        ProductOption_SelectedIndexChanged;

                    currentDropDown.Items.Add(
                        new ListItem("-- Select --", ""));

                    optionPanel.Controls.Add(currentDropDown);

                    phProductOptions.Controls.Add(optionPanel);
                }

                if (row["OptionValueID"] != DBNull.Value)
                {
                    string valueName =
                        Convert.ToString(row["ValueName"]);

                    string valueID =
                        Convert.ToString(row["OptionValueID"]);

                    currentDropDown.Items.Add(
                        new ListItem(valueName, valueID));
                }
            }
        }

        // ==========================================
        // 2. Load Product Information
        // ==========================================

        private void LoadProductDetails()
        {
            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                string query = @"
                    SELECT
                        ProductID,
                        ProductName,
                        ShortDescription,
                        LongDescription,
                        AdditionalDescription,
                        Price,
                        Quantity,
                        Size,
                        Color,
                        CompanyName
                    FROM dbo.tblProduct
                    WHERE ProductID = @ProductID
                      AND IsActive = 1;

                    SELECT
                        ImageID,
                        ImageURL,
                        DefaultImage
                    FROM dbo.tblProductImages
                    WHERE ProductID = @ProductID
                    ORDER BY DefaultImage DESC, ImageID ASC;";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ProductID", SqlDbType.Int)
                        .Value = ProductID;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();

                        da.Fill(ds);

                        if (ds.Tables.Count < 2 ||
                            ds.Tables[0].Rows.Count == 0)
                        {
                            Response.Redirect("~/User/Shop.aspx");
                            return;
                        }

                        DataRow product = ds.Tables[0].Rows[0];

                        lblProductName.Text =
                            Convert.ToString(product["ProductName"]);

                        lblShortDescription.Text =
                            Convert.ToString(product["ShortDescription"]);

                        lblPrice.Text =
                            Convert.ToDecimal(product["Price"])
                                .ToString("0.00");

                        lblLongDescription.Text =
                            Convert.ToString(product["LongDescription"]);

                        lblAdditionalDescription.Text =
                            Convert.ToString(product["AdditionalDescription"]);

                        lblCompanyName.Text =
                            Convert.ToString(product["CompanyName"]);

                        lblSize.Text =
                            product["Size"] == DBNull.Value
                                ? ""
                                : Convert.ToString(product["Size"]);

                        lblColor.Text =
                            product["Color"] == DBNull.Value
                                ? ""
                                : Convert.ToString(product["Color"]);

                        lblStock.Text =
                            Convert.ToString(product["Quantity"]);

                        DataTable images = ds.Tables[1];

                        rProductImages.DataSource = images;
                        rProductImages.DataBind();

                        ViewState["ProductID"] = ProductID;

                        ViewState["ProductPrice"] =
                            Convert.ToDecimal(product["Price"]);

                        ViewState["ProductStock"] =
                            Convert.ToInt32(product["Quantity"]);

                        ViewState["SelectedVariantID"] = null;
                        hfVariantID.Value = "";
                    }
                }
            }
        }

        // ==========================================
        // 3. Option Selection Changed
        // ==========================================

        protected void ProductOption_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            UpdateSelectedVariant();
        }

        // ==========================================
        // 4. Find Matching Variant
        // ==========================================
        [WebMethod(EnableSession = true)]
        public static object GetCartItems()
        {
            if (HttpContext.Current.Session["UserID"] == null)
            {
                return new
                {
                    success = true,
                    items = new object[0]
                };
            }

            int userId = Convert.ToInt32(
                HttpContext.Current.Session["UserID"]);

            var items = new List<object>();

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd =
                new SqlCommand("dbo.sp_Cart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(
                    "@Action", SqlDbType.VarChar, 15).Value = "GetItems";

                cmd.Parameters.Add(
                    "@UserID", SqlDbType.Int).Value = userId;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int? variantId = null;

                        if (HasColumn(reader, "VariantID") &&
                            reader["VariantID"] != DBNull.Value)
                        {
                            variantId = Convert.ToInt32(
                                reader["VariantID"]);
                        }

                        items.Add(new
                        {
                            productId = Convert.ToInt32(
                                reader["ProductID"]),

                            variantId = variantId,

                            quantity = Convert.ToInt32(
                                reader["Quantity"])
                        });
                    }
                }
            }

            return new
            {
                success = true,
                items = items
            };
        }
        private void UpdateSelectedVariant()
        {
            int groupCount = 0;

            StringBuilder conditions = new StringBuilder();

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.Parameters.Add("@ProductID", SqlDbType.Int)
                    .Value = ProductID;

                foreach (Control control in phProductOptions.Controls)
                {
                    Panel panel = control as Panel;

                    if (panel == null)
                        continue;

                    DropDownList ddl = null;

                    foreach (Control child in panel.Controls)
                    {
                        ddl = child as DropDownList;

                        if (ddl != null)
                            break;
                    }

                    if (ddl == null)
                        continue;

                    if (string.IsNullOrEmpty(ddl.SelectedValue))
                    {
                        ViewState["SelectedVariantID"] = null;
                        hfVariantID.Value = "";

                        lblPrice.Text = "Select options";

                        lblStock.Text = "Select options";

                        lblMessage.Text =
                            "Please select all product options.";

                        return;
                    }

                    int optionGroupID =
                        Convert.ToInt32(
                            ddl.ID.Substring("ddlOption_".Length));

                    int optionValueID =
                        Convert.ToInt32(ddl.SelectedValue);

                    string groupParameter =
                        "@GroupID" + groupCount;

                    string valueParameter =
                        "@ValueID" + groupCount;

                    conditions.Append(@"
                        AND EXISTS
                        (
                            SELECT 1
                            FROM dbo.tblProductVariantOptions vo
                            WHERE vo.VariantID = v.VariantID
                              AND vo.OptionGroupID = " +
                              groupParameter + @"
                              AND vo.OptionValueID = " +
                              valueParameter + @"
                        )");

                    cmd.Parameters.Add(groupParameter, SqlDbType.Int)
                        .Value = optionGroupID;

                    cmd.Parameters.Add(valueParameter, SqlDbType.Int)
                        .Value = optionValueID;

                    groupCount++;
                }

                // No dynamic options: legacy product
                if (groupCount == 0)
                {
                    ViewState["SelectedVariantID"] = null;
                    hfVariantID.Value = "";

                    lblPrice.Text =
                        Convert.ToDecimal(
                            ViewState["ProductPrice"])
                            .ToString("0.00");

                    lblStock.Text =
                        Convert.ToString(
                            ViewState["ProductStock"]);

                    lblMessage.Text = "";

                    return;
                }

                string query = @"
                    SELECT TOP 1
                        v.VariantID,
                        v.SKU,
                        v.Quantity,
                        COALESCE(v.PriceOverride, p.Price) AS FinalPrice
                    FROM dbo.tblProductVariants v
                    INNER JOIN dbo.tblProduct p
                        ON v.ProductID = p.ProductID
                    WHERE v.ProductID = @ProductID
                      AND v.IsActive = 1
                      AND p.IsActive = 1
                      AND
                      (
                          SELECT COUNT(*)
                          FROM dbo.tblProductVariantOptions allOptions
                          WHERE allOptions.VariantID = v.VariantID
                      ) = @GroupCount
                      " + conditions.ToString() + @"
                    ORDER BY v.VariantID;";

                cmd.CommandText = query;

                cmd.Parameters.Add("@GroupCount", SqlDbType.Int)
                    .Value = groupCount;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int variantID =
                            Convert.ToInt32(reader["VariantID"]);

                        decimal price =
                            Convert.ToDecimal(reader["FinalPrice"]);

                        int stock =
                            Convert.ToInt32(reader["Quantity"]);

                        ViewState["SelectedVariantID"] =
                            variantID;

                        ViewState["ProductStock"] = stock;

                        lblPrice.Text = price.ToString("0.00");

                        lblStock.Text = stock.ToString();

                        lblMessage.Text = "";

                        if (stock <= 0)
                        {
                            lblMessage.Text =
                                "This combination is currently out of stock.";
                        }
                        ViewState["SelectedVariantID"] = variantID;
                        hfVariantID.Value = variantID.ToString();
                    }
                    else
                    {
                        ViewState["SelectedVariantID"] = null;
                        hfVariantID.Value = "";

                        ViewState["ProductStock"] = 0;

                        lblPrice.Text = "Unavailable";

                        lblStock.Text = "0";

                        lblMessage.Text =
                            "This combination is not available.";
                    }
                  
                }
            }
        }

     
        private static bool HasColumn(
           SqlDataReader reader,
           string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(
                    reader.GetName(i),
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        [WebMethod(EnableSession = true)]
        public static object UpdateCart(
           int productId,
           int? variantId,
           string action)
        {
            try
            {
                if (HttpContext.Current.Session["UserID"] == null)
                {
                    return new
                    {
                        success = false,
                        loginRequired = true,
                        message = "Please login first."
                    };
                }

                if (productId <= 0)
                {
                    return new
                    {
                        success = false,
                        message = "Invalid product."
                    };
                }

                if (variantId.HasValue && variantId.Value <= 0)
                {
                    return new
                    {
                        success = false,
                        message = "Invalid product option."
                    };
                }

                if (action != "Add" &&
                    action != "Decrease" &&
                    action != "Remove")
                {
                    return new
                    {
                        success = false,
                        message = "Invalid cart action."
                    };
                }

                int userId = Convert.ToInt32(
                    HttpContext.Current.Session["UserID"]);

                int itemQuantity = 0;
                int cartCount = 0;
                bool success = false;
                string message = "";

                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd =
                    new SqlCommand("dbo.sp_Cart", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        "@Action", SqlDbType.VarChar, 15).Value = action;

                    cmd.Parameters.Add(
                        "@ProductID", SqlDbType.Int).Value = productId;

                    cmd.Parameters.Add(
                        "@VariantID", SqlDbType.Int).Value =
                        variantId.HasValue
                            ? (object)variantId.Value
                            : DBNull.Value;

                    cmd.Parameters.Add(
                        "@UserID", SqlDbType.Int).Value = userId;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            success = Convert.ToBoolean(
                                reader["Success"]);

                            if (HasColumn(reader, "Message") &&
                                reader["Message"] != DBNull.Value)
                            {
                                message = Convert.ToString(
                                    reader["Message"]);
                            }

                            if (HasColumn(reader, "ItemQuantity") &&
                                reader["ItemQuantity"] != DBNull.Value)
                            {
                                itemQuantity = Convert.ToInt32(
                                    reader["ItemQuantity"]);
                            }

                            if (HasColumn(reader, "CartCount") &&
                                reader["CartCount"] != DBNull.Value)
                            {
                                cartCount = Convert.ToInt32(
                                    reader["CartCount"]);
                            }
                        }
                        else
                        {
                            message =
                                "The cart procedure did not return a result.";
                        }
                    }
                }

                return new
                {
                    success = success,
                    message = message,
                    itemQuantity = itemQuantity,
                    cartCount = cartCount
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "UpdateCart Error: " + ex);

                return new
                {
                    success = false,
                    message = "Unable to update cart. Please try again."
                };
            }
        }
    }
}
