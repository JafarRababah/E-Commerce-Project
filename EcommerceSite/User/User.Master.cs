using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.User
{
    public partial class User : System.Web.UI.MasterPage
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable tbl;

        protected void Page_Init(object sender, EventArgs e)
        {
            // Recreate category controls on every request
            getNestedCategory();

            // Recreate dynamic slider control when needed
            if (Request.Url.AbsolutePath.EndsWith(
                "/Default.aspx",
                StringComparison.OrdinalIgnoreCase))
            {
                Control sliderUserControl =
                    Page.LoadControl("~/User/SliderUserControl.ascx");

                pnlSliderUC.Controls.Add(sliderUserControl);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UpdateUserMenu();
        }

        private void UpdateUserMenu()
        {
            bool isLoggedIn = Session["UserID"] != null;

            phGuest.Visible = !isLoggedIn;
            phUser.Visible = isLoggedIn;

            if (isLoggedIn)
            {
                lblUserName.Text =
                    Convert.ToString(Session["UserName"]);
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/User/Login.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private void getNestedCategory()
        {
            con = new SqlConnection(clsUtils.GetConnection());
            cmd = new SqlCommand("sp_Category", con);
            cmd.Parameters.AddWithValue("@Action", "ActiveCategory");
            cmd.CommandType = CommandType.StoredProcedure;
            adapter = new SqlDataAdapter(cmd);
            tbl = new DataTable();
            adapter.Fill(tbl);
            rCategory.DataSource = tbl;
            rCategory.DataBind();
        }
        /*  protected void rCategory_ItemDataBound(object sender, RepeaterItemEventArgs e)
          {
              if(e.Item.ItemType==ListItemType.Item|| e.Item.ItemType == ListItemType.AlternatingItem)
              {
                  HiddenField categoryId = e.Item.FindControl("hfCategoryId") as HiddenField;
                  Repeater repSubCategory = e.Item.FindControl("rSubCategory") as Repeater;
                  if (repSubCategory == null)
                      return;
                  con =new SqlConnection(clsUtils.GetConnection());
                  cmd = new SqlCommand("sp_SubCategory", con);
                  cmd.Parameters.AddWithValue("@Action", "ActiveSubCategory");
                  cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(categoryId.Value));
                  cmd.CommandType = CommandType.StoredProcedure;
                  adapter=new SqlDataAdapter(cmd);
                  tbl= new DataTable();
                  adapter.Fill(tbl);
                  if (tbl.Rows.Count > 0)
                  {
                      repSubCategory.DataSource = tbl;
                      repSubCategory.DataBind();
                  }
              }
          }*/

        protected void rCategory_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            int categoryId = Convert.ToInt32(
                DataBinder.Eval(e.Item.DataItem, "CategoryID"));

            Repeater repSubCategory =
                e.Item.FindControl("rSubCategory") as Repeater;

            if (repSubCategory == null)
                return;

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd =
                new SqlCommand("sp_SubCategory", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@Action", "ActiveSubCategory");

                cmd.Parameters.AddWithValue(
                    "@CategoryID", categoryId);

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd))
                {
                    DataTable tbl = new DataTable();
                    adapter.Fill(tbl);

                    repSubCategory.DataSource = tbl;
                    repSubCategory.DataBind();
                }
            }
        }

    }
}