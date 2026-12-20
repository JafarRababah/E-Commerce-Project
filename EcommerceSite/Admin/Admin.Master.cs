using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.Admin
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["UserID"] == null ||
                Session["UserName"] == null)
            {
                Response.Redirect("~/User/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            int roleID;
            if (!int.TryParse(
                Convert.ToString(Session["RoleID"]), out roleID) ||
                (roleID != 1 && roleID != 3))
            {
                Response.Redirect("~/User/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            lblAdminName.Text =
                Server.HtmlEncode(Convert.ToString(Session["UserName"]));
        }
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/User/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}