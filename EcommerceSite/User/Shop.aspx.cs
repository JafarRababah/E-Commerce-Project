
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.User
{
    public partial class Shop : System.Web.UI.Page
    {
        private const string ProductsSessionKey = "ShopProducts";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProductsFromRequest();
            }
        }

        // =========================================
        // 1. Load products according to category
        // =========================================

        private void LoadProductsFromRequest()
        {
            string category = Request.QueryString["cid"];
            string subCategory = Request.QueryString["sid"];

            int id;

            if (!string.IsNullOrWhiteSpace(category))
            {
                if (!int.TryParse(category, out id) || id <= 0)
                {
                    ShowMessage("Invalid category.");
                    BindProducts(new DataTable());
                    return;
                }

                LoadProducts("ProductByCategory", "@CategoryID", id);
            }
            else if (!string.IsNullOrWhiteSpace(subCategory))
            {
                if (!int.TryParse(subCategory, out id) || id <= 0)
                {
                    ShowMessage("Invalid subcategory.");
                    BindProducts(new DataTable());
                    return;
                }

                LoadProducts("ProductBySubCategory", "@SubCategoryID", id);
            }
            else
            {
                LoadProducts("ActiveProduct");
            }
        }

        // =========================================
        // 2. Load products from database
        // =========================================

        private void LoadProducts(
            string action,
            string parameterName = null,
            int? parameterValue = null)
        {
            try
            {
                DataTable products = new DataTable();

                using (SqlConnection connection =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand command =
                    new SqlCommand("sp_Product", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@Action", SqlDbType.VarChar, 50).Value = action;

                    if (parameterName != null && parameterValue.HasValue)
                    {
                        command.Parameters.Add(
                            parameterName, SqlDbType.Int).Value =
                            parameterValue.Value;
                    }

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(products);
                    }
                }

                // Identify products that have variants.
                MarkProductsWithVariants(products);

                Session[ProductsSessionKey] = products;

                // Preserve old session key for other pages.
                Session["product"] = products;

                BindCurrentProducts();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Shop LoadProducts Error: " + ex);

                ShowMessage(
                    "Unable to load products. Please try again.");
            }
        }

        // =========================================
        // 3. Mark products that have variants
        // =========================================

        private void MarkProductsWithVariants(DataTable products)
        {
            if (!products.Columns.Contains("ProductID"))
                return;

            if (!products.Columns.Contains("HasVariants"))
            {
                products.Columns.Add(
                    "HasVariants", typeof(bool));
            }

            HashSet<int> variantProductIDs =
                new HashSet<int>();

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT DISTINCT ProductID
                FROM dbo.tblProductVariants;", con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        variantProductIDs.Add(
                            Convert.ToInt32(reader["ProductID"]));
                    }
                }
            }

            foreach (DataRow row in products.Rows)
            {
                int productID =
                    Convert.ToInt32(row["ProductID"]);

                row["HasVariants"] =
                    variantProductIDs.Contains(productID);
            }
        }

        // =========================================
        // 4. Bind products to Repeater
        // =========================================

        private void BindProducts(DataTable products)
        {
            rProducts.FooterTemplate = products.Rows.Count == 0
                ? new CustomTemplate(ListItemType.Footer)
                : null;

            rProducts.DataSource = products;
            rProducts.DataBind();
        }

        // =========================================
        // 5. Search and sort
        // =========================================

        private void BindCurrentProducts()
        {
            DataTable products =
                Session[ProductsSessionKey] as DataTable;

            if (products == null)
            {
                BindProducts(new DataTable());
                return;
            }

            DataTable filteredProducts = products.Clone();

            string search = txtSearchInput.Text.Trim();

            foreach (DataRow row in products.Rows)
            {
                string description =
                    Convert.ToString(row["ShortDescription"]);

                if (string.IsNullOrEmpty(search) ||
                    description.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filteredProducts.ImportRow(row);
                }
            }

            DataView view = filteredProducts.DefaultView;

            switch (ddlSortBy.SelectedValue)
            {
                case "1":

                    if (filteredProducts.Columns.Contains("CreateDate"))
                        view.Sort = "CreateDate DESC";

                    break;

                case "2":

                    view.Sort = "ShortDescription ASC";

                    break;

                case "3":

                    if (filteredProducts.Columns.Contains("Price"))
                        view.Sort = "Price ASC";

                    break;
            }

            rProducts.FooterTemplate = view.Count == 0
                ? new CustomTemplate(ListItemType.Footer)
                : null;

            rProducts.DataSource = view;
            rProducts.DataBind();
        }

        // =========================================
        // 6. Search button
        // =========================================

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindCurrentProducts();
        }

        // =========================================
        // 7. Reset search
        // =========================================

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchInput.Text = string.Empty;
            BindCurrentProducts();
        }

        // =========================================
        // 8. Sort products
        // =========================================

        protected void ddlSortBy_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            BindCurrentProducts();
        }

        // =========================================
        // 9. Reset sorting
        // =========================================

        protected void btnSortReset_Click(object sender, EventArgs e)
        {
            ddlSortBy.SelectedValue = "0";
            BindCurrentProducts();
        }

        // =========================================
        // 10. Show message
        // =========================================

        private void ShowMessage(string message)
        {
            lblMsg.Text = Server.HtmlEncode(message);
        }

        // =========================================
        // 11. Empty products footer
        // =========================================

        private sealed class CustomTemplate : ITemplate
        {
            private readonly ListItemType itemType;

            public CustomTemplate(ListItemType listItemType)
            {
                itemType = listItemType;
            }

            public void InstantiateIn(Control container)
            {
                if (itemType == ListItemType.Footer)
                {
                    LiteralControl footer =
                        new LiteralControl(
                            "<div class='alert alert-info text-center'>" +
                            "No products available to display." +
                            "</div>");

                    container.Controls.Add(footer);
                }
            }
        }

        // =========================================
        // 12. Update cart
        // =========================================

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

        // =========================================
        // 13. Check returned column
        // =========================================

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

        // =========================================
        // 14. Get cart count
        // =========================================

        [WebMethod(EnableSession = true)]
        public static int GetCartCount()
        {
            if (HttpContext.Current.Session["UserID"] == null)
                return 0;

            int userId = Convert.ToInt32(
                HttpContext.Current.Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd =
                new SqlCommand("dbo.sp_Cart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(
                    "@Action", SqlDbType.VarChar, 15).Value = "Count";

                cmd.Parameters.Add(
                    "@UserID", SqlDbType.Int).Value = userId;

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt32(result);
            }
        }

        // =========================================
        // 15. Get cart items
        // =========================================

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
    }
}
