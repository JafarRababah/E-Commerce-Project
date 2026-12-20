
using System;
using System.Data;

namespace EcommerceSite.User
{
    public partial class OrderConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadOrder();
        }

        private void LoadOrder()
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            string orderNo = Request.QueryString["OrderNo"];

            if (string.IsNullOrWhiteSpace(orderNo))
            {
                Response.Redirect("~/User/Shop.aspx");
                return;
            }

            DataTable dt = OrderResultHelper.GetOrder(
                userId,
                orderNo,
                "Cash on Delivery",
                null);

            if (dt.Rows.Count == 0)
            {
                Response.Redirect("~/User/Shop.aspx");
                return;
            }

            DataRow row = dt.Rows[0];

            lblOrderNo.Text = Server.HtmlEncode(row["OrderNo"].ToString());
            lblOrderDate.Text =
                Convert.ToDateTime(row["OrderDate"]).ToString("dd MMM yyyy");

            lblTotal.Text =
                Convert.ToDecimal(row["TotalAmount"]).ToString("N2");
        }
    }
}
