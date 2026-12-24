
using System;
using System.Data;
using System.Data.SqlClient;
using EcommerceSite;

namespace EcommerceSite.User
{
    public partial class Checkout : System.Web.UI.Page
    {
        private int CurrentUserID
        {
            get
            {
                int userId;

                if (Session["UserID"] == null ||
                    !int.TryParse(Session["UserID"].ToString(), out userId))
                {
                    return 0;
                }

                return userId;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUserID == 0)
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCustomerDetails();
                LoadSavedAddresses();
                LoadOrderSummary();
            }

            ConfigureAddressForm();
        }

        private void ConfigureAddressForm()
        {
            pnlNewAddress.Visible = chkUseNewAddress.Checked;

            rfvAddressName.Enabled = chkUseNewAddress.Checked;
            rfvFullName.Enabled = chkUseNewAddress.Checked;
            rfvMobile.Enabled = chkUseNewAddress.Checked;
            rfvAddress.Enabled = chkUseNewAddress.Checked;
            rfvCountry.Enabled = chkUseNewAddress.Checked;
            rfvCity.Enabled = chkUseNewAddress.Checked;
        }

        protected void chkUseNewAddress_CheckedChanged(
            object sender, EventArgs e)
        {
            ConfigureAddressForm();
        }

        private void LoadCustomerDetails()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                {
                    const string query = @"
                        SELECT Email
                        FROM dbo.tblUsers
                        WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        con.Open();

                        object result = cmd.ExecuteScalar();

                        txtEmail.Text =
                            result == null || result == DBNull.Value
                            ? ""
                            : result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load customer information: " + ex.Message,
                    false);
            }
        }

        private void LoadSavedAddresses()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                {
                    using (SqlCommand cmd =
                        new SqlCommand("dbo.sp_GetUserAddresses", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        rblSavedAddresses.DataSource = dt;
                        rblSavedAddresses.DataTextField = "AddressLabel";
                        rblSavedAddresses.DataValueField = "UserAddressID";
                        rblSavedAddresses.DataBind();

                        pnlSavedAddresses.Visible = dt.Rows.Count > 0;
                        lblNoAddresses.Visible = dt.Rows.Count == 0;

                        if (dt.Rows.Count > 0)
                        {
                            DataRow[] defaultAddresses =
                                dt.Select("IsDefault = true");

                            if (defaultAddresses.Length > 0)
                            {
                                rblSavedAddresses.SelectedValue =
                                    defaultAddresses[0]["UserAddressID"].ToString();
                            }
                            else
                            {
                                rblSavedAddresses.SelectedIndex = 0;
                            }

                            chkUseNewAddress.Checked = false;
                        }
                        else
                        {
                            // First-time checkout: user must enter an address.
                            chkUseNewAddress.Checked = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load saved addresses: " + ex.Message,
                    false);
            }
        }

        private void LoadOrderSummary()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                {
                    const string query = @"SELECT
    p.ProductID,
    c.VariantID,

    p.ProductName AS ShortDescription,

    variantInfo.VariantDescription,

    COALESCE(v.PriceOverride, p.Price) AS Price,

    c.Quantity,

    CAST(
        COALESCE(v.PriceOverride, p.Price) * c.Quantity
        AS DECIMAL(18,2)
    ) AS LineTotal

FROM dbo.tblCart c

INNER JOIN dbo.tblProduct p
    ON p.ProductID = c.ProductID

LEFT JOIN dbo.tblProductVariants v
    ON v.VariantID = c.VariantID
   AND v.ProductID = c.ProductID

OUTER APPLY
(
    SELECT
        STUFF((
            SELECT
                N', ' + g.OptionName + N': ' + ov.ValueName

            FROM dbo.tblProductVariantOptions vo

            INNER JOIN dbo.tblProductOptionGroups g
                ON vo.OptionGroupID = g.OptionGroupID

            INNER JOIN dbo.tblProductOptionValues ov
                ON vo.OptionValueID = ov.OptionValueID

            WHERE vo.VariantID = c.VariantID
              AND vo.ProductID = c.ProductID

            ORDER BY g.DisplayOrder, g.OptionGroupID

            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
        AS VariantDescription
) AS variantInfo

WHERE c.UserID = @UserID

ORDER BY c.ProductID, c.VariantID;";
                        

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        rptCheckoutItems.DataSource = dt;
                        rptCheckoutItems.DataBind();

                        decimal subtotal = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            subtotal += Convert.ToDecimal(row["LineTotal"]);
                        }

                        decimal shipping = 0;
                        decimal total = subtotal + shipping;

                        lblSubtotal.Text = subtotal.ToString("N2");
                        lblShipping.Text = shipping.ToString("N2");
                        lblTotal.Text = total.ToString("N2");

                        btnPlaceOrder.Enabled = dt.Rows.Count > 0;

                        if (dt.Rows.Count == 0)
                        {
                            ShowMessage(
                                "Your cart is empty. Please add products before checkout.",
                                false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load order summary: " + ex.Message,
                    false);
            }
        }

        private int SaveNewAddress()
        {
            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                using (SqlCommand cmd =
                    new SqlCommand("dbo.sp_AddUserAddress", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = CurrentUserID;

                    cmd.Parameters.Add("@AddressName", SqlDbType.VarChar, 50)
                        .Value = txtAddressName.Text.Trim();

                    cmd.Parameters.Add("@FullName", SqlDbType.VarChar, 100)
                        .Value = txtFullName.Text.Trim();

                    cmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 50)
                        .Value = txtMobile.Text.Trim();

                    cmd.Parameters.Add("@Address", SqlDbType.VarChar, 250)
                        .Value = txtAddress.Text.Trim();

                    cmd.Parameters.Add("@Country", SqlDbType.VarChar, 100)
                        .Value = txtCountry.Text.Trim();

                    cmd.Parameters.Add("@City", SqlDbType.VarChar, 100)
                        .Value = txtCity.Text.Trim();

                    cmd.Parameters.Add("@State", SqlDbType.VarChar, 100)
                        .Value = string.IsNullOrWhiteSpace(txtState.Text)
                            ? (object)DBNull.Value
                            : txtState.Text.Trim();

                    cmd.Parameters.Add("@PostCode", SqlDbType.VarChar, 20)
                        .Value = string.IsNullOrWhiteSpace(txtPostCode.Text)
                            ? (object)DBNull.Value
                            : txtPostCode.Text.Trim();

                    cmd.Parameters.Add("@IsDefault", SqlDbType.Bit)
                        .Value = false;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return Convert.ToInt32(dr["UserAddressID"]);
                        }
                    }
                }
            }

            throw new Exception("New address could not be saved.");
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            ConfigureAddressForm();

            Page.Validate();

            if (!Page.IsValid)
                return;

            if (CurrentUserID == 0)
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            string paymentMode;

            if (rbCashOnDelivery.Checked)
            {
                paymentMode = "Cash on Delivery";
            }
            else if (rbBankTransfer.Checked)
            {
                paymentMode = "Bank Transfer";
            }
            else
            {
                ShowMessage("Please select a valid payment method.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text.Trim()))
            {
                ShowMessage("Please enter your email address.", false);
                return;
            }

            try
            {
                int userAddressId;

                if (chkUseNewAddress.Checked)
                {
                    // Save new address first.
                    userAddressId = SaveNewAddress();
                }
                else
                {
                    // Use selected saved address.
                    if (!int.TryParse(
                        rblSavedAddresses.SelectedValue,
                        out userAddressId))
                    {
                        ShowMessage(
                            "Please select a delivery address.",
                            false);
                        return;
                    }
                }

                string orderNo = "";

                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                {
                    using (SqlCommand cmd =
                        new SqlCommand("dbo.sp_Checkout", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        cmd.Parameters.Add("@UserAddressID", SqlDbType.Int)
                            .Value = userAddressId;

                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, -1)
                            .Value = txtEmail.Text.Trim();

                        cmd.Parameters.Add("@PaymentMode", SqlDbType.VarChar, 50)
                            .Value = paymentMode;

                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                orderNo = dr["OrderNo"].ToString();
                            }
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(orderNo))
                {
                    ShowMessage("Order could not be created.", false);
                    return;
                }

                string targetPage;

                if (paymentMode == "Cash on Delivery")
                {
                    targetPage = "OrderConfirmation.aspx";
                }
                else
                {
                    targetPage = "PaymentPending.aspx";
                }

                Response.Redirect(
                    ResolveUrl("~/User/" + targetPage) +
                    "?OrderNo=" + Server.UrlEncode(orderNo),
                    false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                ShowMessage(
                    "Unable to place your order: " + ex.Message,
                    false);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "An unexpected error occurred: " + ex.Message,
                    false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "d-block text-center mt-3 text-success"
                : "d-block text-center mt-3 text-danger";
        }
    }
}
