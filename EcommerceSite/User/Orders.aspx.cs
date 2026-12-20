
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.User
{
    public partial class Orders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            int userId;

            if (!int.TryParse(
                Convert.ToString(Session["UserID"]), out userId))
            {
                Response.Redirect("~/User/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string query = @"
                SELECT
                    o.OrderNo,
                    MIN(o.OrderDate) AS OrderDate,

                    CASE
                        WHEN MAX(CASE
                            WHEN o.Iscancel = 1
                              OR o.Status = 'Cancelled'
                            THEN 1 ELSE 0
                        END) = 1
                        THEN 'Cancelled'
                        ELSE MAX(o.Status)
                    END AS OrderStatus,

                    p.PaymentMode,
                    p.PaymentStatus,

                    SUM(
                        ISNULL(o.Quantity, 0) *
                        ISNULL(o.UnitPrice, 0)
                    ) AS TotalAmount

                FROM dbo.tblOrders o

                INNER JOIN dbo.tblPayment p
                    ON o.PaymentID = p.PaymentID

                WHERE o.UserID = @UserID

                GROUP BY
                    o.OrderNo,
                    o.PaymentID,
                    p.PaymentMode,
                    p.PaymentStatus

                ORDER BY MIN(o.OrderDate) DESC;
            ";

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    rptOrders.DataSource = dt;
                    rptOrders.DataBind();

                    pnlNoOrders.Visible = dt.Rows.Count == 0;
                }
            }
        }

        protected void rptOrders_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            string orderNo = Convert.ToString(
                DataBinder.Eval(e.Item.DataItem, "OrderNo"));

            int userId = Convert.ToInt32(Session["UserID"]);

            Repeater rptItems =
                e.Item.FindControl("rptOrderItems") as Repeater;

            if (rptItems == null)
                return;

            string query = @"
                SELECT
                    p.ProductName,
                    o.Quantity,
                    o.UnitPrice,
                    ISNULL(o.Quantity, 0) *
                    ISNULL(o.UnitPrice, 0) AS LineTotal

                FROM dbo.tblOrders o

                LEFT JOIN dbo.tblProduct p
                    ON o.ProductID = p.ProductID

                WHERE o.OrderNo = @OrderNo
                  AND o.UserID = @UserID

                ORDER BY o.OrderDetailID;
            ";

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar, 50)
                    .Value = orderNo;

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = userId;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    rptItems.DataSource = dt;
                    rptItems.DataBind();
                }
            }
        }
    }
}
