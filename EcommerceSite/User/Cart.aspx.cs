
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace EcommerceSite.User
{
    public partial class Cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCart();
            }
        }

        private void LoadCart()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            DataTable dt = new DataTable();

            using (SqlConnection con =new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand("sp_Cart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Action", SqlDbType.VarChar, 15)
                    .Value = "Select";

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = userId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                pnlEmptyCart.Visible = false;
                pnlCartContent.Visible = true;

                rCart.DataSource = dt;
                rCart.DataBind();

                decimal subtotal = Convert.ToDecimal(
                    dt.Compute("SUM(LineTotal)", ""));

                lblSubtotal.Text = subtotal.ToString("N2") + " QAR";
                lblTotal.Text = subtotal.ToString("N2") + " QAR";
            }
            else
            {
                pnlEmptyCart.Visible = true;
                pnlCartContent.Visible = false;

                rCart.DataSource = null;
                rCart.DataBind();

                lblSubtotal.Text = "0.00 QAR";
                lblTotal.Text = "0.00 QAR";
            }
        }
    }
}
