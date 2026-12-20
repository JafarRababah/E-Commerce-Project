
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.Admin
{
    public partial class Orders : System.Web.UI.Page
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

            Session["breakCumbTitle"] = "Orders Management";
            Session["breakCumbPage"] = "Orders";

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadOrders();
            }
        }

        private void LoadStatistics()
        {
            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                string query = @"
                    SELECT
                        COUNT(DISTINCT CASE
                            WHEN o.Iscancel = 0 THEN o.OrderNo
                        END) AS TotalOrders,

                        COUNT(DISTINCT CASE
                            WHEN o.Iscancel = 0 AND o.Status = 'Complete'
                            THEN o.OrderNo
                        END) AS CompletedOrders,

                        COUNT(DISTINCT CASE
                            WHEN o.Iscancel = 0 AND o.Status = 'Pending'
                            THEN o.OrderNo
                        END) AS PendingOrders,

                        ISNULL(SUM(CASE
                            WHEN o.Iscancel = 0 AND o.Status = 'Complete'
                            THEN o.Quantity * ISNULL(o.UnitPrice, 0)
                            ELSE 0
                        END), 0) AS TotalSales

                    FROM dbo.tblOrders o;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblTotalOrders.Text =
                                Convert.ToString(dr["TotalOrders"]);

                            lblCompletedOrders.Text =
                                Convert.ToString(dr["CompletedOrders"]);

                            lblPendingOrders.Text =
                                Convert.ToString(dr["PendingOrders"]);

                            lblTotalSales.Text =
                                Convert.ToDecimal(dr["TotalSales"]).ToString("N2");
                        }
                    }
                }
            }
        }

        private void LoadOrders()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            {
                string query = @"
                    SELECT
                        o.OrderNo,
                        MAX(u.FullName) AS CustomerName,
                        MAX(o.OrderDate) AS OrderDate,
                        SUM(o.Quantity * ISNULL(o.UnitPrice, 0)) AS TotalAmount,
                        MAX(pay.PaymentMode) AS PaymentMode,
                        MAX(pay.PaymentStatus) AS PaymentStatus,
                        MAX(o.Status) AS Status
                    FROM dbo.tblOrders o
                    INNER JOIN dbo.tblUsers u
                        ON u.UserID = o.UserID
                    INNER JOIN dbo.tblPayment pay
                        ON pay.PaymentID = o.PaymentID
                    WHERE o.Iscancel = 0
                      AND
                      (
                          @Search = ''
                          OR o.OrderNo LIKE '%' + @Search + '%'
                          OR u.FullName LIKE '%' + @Search + '%'
                      )
                      AND
                      (
                          @Status = ''
                          OR o.Status = @Status
                      )
                    GROUP BY o.OrderNo
                    ORDER BY MAX(o.OrderDate) DESC;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.VarChar, 100)
                        .Value = txtSearch.Text.Trim();

                    cmd.Parameters.Add("@Status", SqlDbType.VarChar, 50)
                        .Value = ddlStatus.SelectedValue;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;

            LoadOrders();
            LoadStatistics();

            lblMessage.Text = "";
        }

        protected void gvOrders_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!IsAdmin())
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            if (e.CommandName == "CompleteOrder")
            {
                string orderNo = Convert.ToString(e.CommandArgument);

                if (string.IsNullOrWhiteSpace(orderNo))
                    return;

                CompleteOrder(orderNo);
            }
        }

        private void CompleteOrder(string orderNo)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd =
                    new SqlCommand("dbo.sp_CompleteOrder", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@OrderNo",
                        SqlDbType.VarChar, 50).Value = orderNo;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage(
                    "Order delivered successfully. Payment and inventory updated.",
                    true);
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (Exception)
            {
                ShowMessage(
                    "An unexpected error occurred while completing the order.",
                    false);
            }

            LoadStatistics();
            LoadOrders();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
