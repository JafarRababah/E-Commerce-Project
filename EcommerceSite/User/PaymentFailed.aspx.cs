
using System;
using System.Data;

namespace EcommerceSite.User
{
    public partial class PaymentFailed : System.Web.UI.Page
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
                null,
                "Failed");

            if (dt.Rows.Count == 0)
            {
                Response.Redirect("~/User/Shop.aspx");
                return;
            }

            lblOrderNo.Text = Server.HtmlEncode(
                dt.Rows[0]["OrderNo"].ToString());
        }
    }
}
