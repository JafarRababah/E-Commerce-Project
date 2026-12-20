
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.User
{
    public partial class ShopDetails : System.Web.UI.Page
    {
        private int ProductID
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
                    }
                    else
                    {
                        ViewState["SelectedVariantID"] = null;

                        ViewState["ProductStock"] = 0;

                        lblPrice.Text = "Unavailable";

                        lblStock.Text = "0";

                        lblMessage.Text =
                            "This combination is not available.";
                    }
                }
            }
        }

        // ==========================================
        // 5. Add To Cart
        // ==========================================


        protected void btnAddToCart_Click(
            object sender,
            EventArgs e)
        {
            // 1. Check login
            if (Session["UserID"] == null)
            {
                lblMessage.Text = "Please login before adding products to your cart.";
                return;
            }

            int userID;
            if (!int.TryParse(Convert.ToString(Session["UserID"]), out userID))
            {
                lblMessage.Text = "Invalid user session. Please login again.";
                return;
            }

            // 2. Validate quantity
            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                lblMessage.Text = "Please enter a valid quantity.";
                return;
            }

            // 3. Refresh selected variant
            UpdateSelectedVariant();

            int? variantID = null;

            if (phProductOptions.Controls.Count > 0)
            {
                if (ViewState["SelectedVariantID"] == null)
                {
                    lblMessage.Text = "Please select all product options.";
                    return;
                }

                variantID = Convert.ToInt32(
                    ViewState["SelectedVariantID"]);
            }

            // 4. Check displayed stock
            if (ViewState["ProductStock"] == null)
            {
                lblMessage.Text = "Unable to verify product stock.";
                return;
            }

            int availableStock =
                Convert.ToInt32(ViewState["ProductStock"]);

            if (availableStock <= 0)
            {
                lblMessage.Text = "This product is currently out of stock.";
                return;
            }

            if (quantity > availableStock)
            {
                lblMessage.Text =
                    "Requested quantity exceeds available stock.";
                return;
            }

            // 5. Insert or update cart using stored procedure
            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd =
                    new SqlCommand("dbo.sp_Cart", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Action", SqlDbType.VarChar, 15)
                        .Value = "Insert";

                    cmd.Parameters.Add("@ProductID", SqlDbType.Int)
                        .Value = ProductID;

                    cmd.Parameters.Add("@VariantID", SqlDbType.Int)
                        .Value = variantID.HasValue
                            ? (object)variantID.Value
                            : DBNull.Value;

                    cmd.Parameters.Add("@Quantity", SqlDbType.Int)
                        .Value = quantity;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text =
                    "Product added to your cart successfully.";
            }
            catch (SqlException ex)
            {
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "An unexpected error occurred while adding the product to your cart.";
            }
        }

    }
}
