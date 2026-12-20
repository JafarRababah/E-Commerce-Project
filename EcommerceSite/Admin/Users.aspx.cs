
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EcommerceSite.Admin
{
    public partial class Users : Page
    {
        // Only SuperAdmin can manage administrator privileges.
        private bool IsSuperAdmin()
        {
            int roleID;

            if (Session["UserID"] == null ||
                Session["RoleID"] == null)
                return false;

            if (!int.TryParse(
                Convert.ToString(Session["RoleID"]), out roleID))
                return false;

            return roleID == 3;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsSuperAdmin())
            {
                Response.Redirect("~/User/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadUsers();
            }
        }

        private void LoadStatistics()
        {
            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    COUNT(*) AS TotalUsers,
                    SUM(CASE WHEN RoleID = 1 THEN 1 ELSE 0 END) AS AdminUsers,
                    SUM(CASE WHEN RoleID = 2 THEN 1 ELSE 0 END) AS CustomerUsers,
                    SUM(CASE WHEN RoleID = 3 THEN 1 ELSE 0 END) AS SuperAdminUsers
                FROM dbo.tblUsers;", con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalUsers.Text =
                            Convert.ToString(reader["TotalUsers"]);

                        lblAdminUsers.Text =
                            Convert.ToString(reader["AdminUsers"]);

                        lblCustomerUsers.Text =
                            Convert.ToString(reader["CustomerUsers"]);

                        lblSuperAdminUsers.Text =
                            Convert.ToString(reader["SuperAdminUsers"]);
                    }
                }
            }
        }

        private void LoadUsers()
        {
            string search = txtSearch.Text.Trim();
            string role = ddlStatus.SelectedValue;

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    UserID,
                    FullName,
                    UserName,
                    Email,
                    Mobile,
                    CreateDate,
                    RoleID,
                    CASE RoleID
                        WHEN 1 THEN 'Admin'
                        WHEN 2 THEN 'Customer'
                        WHEN 3 THEN 'SuperAdmin'
                        ELSE 'Unknown'
                    END AS RoleName
                FROM dbo.tblUsers
                WHERE
                    (
                        @Search = ''
                        OR ISNULL(FullName, '') LIKE '%' + @Search + '%'
                        OR ISNULL(UserName, '') LIKE '%' + @Search + '%'
                        OR ISNULL(Email, '') LIKE '%' + @Search + '%'
                        OR ISNULL(Mobile, '') LIKE '%' + @Search + '%'
                    )
                    AND
                    (
                        @Role = ''
                        OR RoleID = @RoleID
                    )
                ORDER BY CreateDate DESC;", con))
            {
                cmd.Parameters.Add("@Search",
                    SqlDbType.VarChar, 100).Value = search;

                int roleID;
                if (!int.TryParse(role, out roleID))
                    roleID = 0;

                cmd.Parameters.Add("@RoleID",
                    SqlDbType.Int).Value = roleID;

                cmd.Parameters.Add("@Role",
                    SqlDbType.VarChar, 10).Value = role;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;

            LoadUsers();
        }

        protected void gvUsers_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "PromoteToAdmin")
                return;

            if (!IsSuperAdmin())
            {
                lblMessage.Text =
                    "<span class='text-danger'>You are not authorized to perform this action.</span>";
                return;
            }

            int userID;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument), out userID))
            {
                lblMessage.Text =
                    "<span class='text-danger'>Invalid User ID.</span>";
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.tblUsers
                    SET RoleID = 1
                    WHERE UserID = @UserID
                      AND RoleID = 2;", con))
                {
                    cmd.Parameters.Add("@UserID",
                        SqlDbType.Int).Value = userID;

                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 1)
                    {
                        lblMessage.Text =
                            "<span class='text-success'>User successfully promoted to Admin.</span>";
                    }
                    else
                    {
                        lblMessage.Text =
                            "<span class='text-warning'>User was not found or is not a Customer.</span>";
                    }
                }

                LoadStatistics();
                LoadUsers();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Promote User Error: " + ex);

                lblMessage.Text =
                    "<span class='text-danger'>An error occurred while updating the user role.</span>";
            }
        }
    }
}
