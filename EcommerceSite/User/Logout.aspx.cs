using System;
using System.Web.UI;

namespace EcommerceSite.User
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/User/Login.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}