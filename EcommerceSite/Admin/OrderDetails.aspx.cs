
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EcommerceSite.Admin
{
    public partial class OrderDetails : System.Web.UI.Page
    {
        private bool IsAdmin()
        {
            int roleID;

            if (Session["UserID"] == null ||
                Session["RoleID"] == null)
                return false;

            if (!int.TryParse(Convert.ToString(Session["RoleID"]), out roleID))
                return false;

            return roleID == 1 || roleID == 3;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            Session["breakCumbTitle"] = "Order Details";
            Session["breakCumbPage"] = "Order Details";

            if (!IsPostBack)
            {
                string orderNo = Request.QueryString["OrderNo"];

                if (string.IsNullOrWhiteSpace(orderNo))
                {
                    ShowError("Invalid order number.");
                    return;
                }

                LoadOrderDetails(orderNo);
            }
        }

        private void LoadOrderDetails(string orderNo)
        {
            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                con.Open();

                // Load order and customer information
                string headerQuery = @"
                    SELECT TOP 1
                        o.OrderNo,
                        o.OrderDate,
                        o.Status,
                        u.FullName,
                        u.Email,
                        u.Mobile,
                        u.Address,
                        u.PostCode,
                        pay.PaymentMode,
                        pay.PaymentStatus
                    FROM dbo.tblOrders o
                    INNER JOIN dbo.tblUsers u
                        ON u.UserID = o.UserID
                    INNER JOIN dbo.tblPayment pay
                        ON pay.PaymentID = o.PaymentID
                    WHERE o.OrderNo = @OrderNo
                    ORDER BY o.OrderDetailID;";

                using (SqlCommand cmd =
                    new SqlCommand(headerQuery, con))
                {
                    cmd.Parameters.Add("@OrderNo",
                        SqlDbType.VarChar, 50).Value = orderNo;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            ShowError("Order not found.");
                            return;
                        }

                        lblOrderNo.Text = Server.HtmlEncode(
                            Convert.ToString(dr["OrderNo"]));

                        lblOrderDate.Text =
                            Convert.ToDateTime(dr["OrderDate"])
                                .ToString("dd/MM/yyyy hh:mm tt");

                        lblOrderStatus.Text = Server.HtmlEncode(
                            Convert.ToString(dr["Status"]));

                        lblCustomerName.Text = Server.HtmlEncode(
                            Convert.ToString(dr["FullName"]));

                        lblEmail.Text = Server.HtmlEncode(
                            Convert.ToString(dr["Email"]));

                        lblMobile.Text = Server.HtmlEncode(
                            Convert.ToString(dr["Mobile"]));

                        lblAddress.Text = Server.HtmlEncode(
                            Convert.ToString(dr["Address"]));

                        lblPostCode.Text = Server.HtmlEncode(
                            Convert.ToString(dr["PostCode"]));

                        lblPaymentMode.Text = Server.HtmlEncode(
                            Convert.ToString(dr["PaymentMode"]));

                        lblPaymentStatus.Text = Server.HtmlEncode(
                            Convert.ToString(dr["PaymentStatus"]));
                    }
                }

                // Load ordered products
                DataTable dt = new DataTable();

                string itemsQuery = @"
                    SELECT
                        o.ProductID,
                        MAX(p.ProductName) AS ProductName,
                        SUM(o.Quantity) AS Quantity,
                        MAX(ISNULL(o.UnitPrice, 0)) AS UnitPrice,
                        SUM(o.Quantity * ISNULL(o.UnitPrice, 0)) AS LineTotal
                    FROM dbo.tblOrders o
                    INNER JOIN dbo.tblProduct p
                        ON p.ProductID = o.ProductID
                    WHERE o.OrderNo = @OrderNo
                    GROUP BY o.ProductID
                    ORDER BY o.ProductID;";

                using (SqlCommand cmd =
                    new SqlCommand(itemsQuery, con))
                {
                    cmd.Parameters.Add("@OrderNo",
                        SqlDbType.VarChar, 50).Value = orderNo;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                gvOrderItems.DataSource = dt;
                gvOrderItems.DataBind();

                decimal grandTotal = 0;

                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["LineTotal"]);
                }

                lblGrandTotal.Text = grandTotal.ToString("N2");
                pnlOrder.Visible = true;
            }
        }

        private void ShowError(string message)
        {
            pnlOrder.Visible = false;

            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-danger d-block";
        }
    }
}
