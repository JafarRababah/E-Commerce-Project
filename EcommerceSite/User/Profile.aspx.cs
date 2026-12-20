
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EcommerceSite.User
{
    public partial class Profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect(
                    ResolveUrl("~/User/Login.aspx"));
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT FullName, UserName, Email,
                       Mobile, Address, PostCode
                FROM dbo.tblUsers
                WHERE UserID = @UserID", con))
            {
                cmd.Parameters.Add("@UserID",
                    SqlDbType.Int).Value = userId;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFullName.Text =
                            Convert.ToString(reader["FullName"]);

                        txtUserName.Text =
                            Convert.ToString(reader["UserName"]);

                        txtEmail.Text =
                            Convert.ToString(reader["Email"]);

                        txtMobile.Text =
                            Convert.ToString(reader["Mobile"]);

                        txtAddress.Text =
                            Convert.ToString(reader["Address"]);

                        txtPostCode.Text =
                            Convert.ToString(reader["PostCode"]);
                    }
                    else
                    {
                        lblMessage.Text = "User account not found.";
                        lblMessage.CssClass = "text-danger";
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect(
                    ResolveUrl("~/User/Login.aspx"));
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.tblUsers
                    SET FullName = @FullName,
                        Email = @Email,
                        Mobile = @Mobile,
                        Address = @Address,
                        PostCode = @PostCode
                    WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@FullName",
                        SqlDbType.VarChar, 100).Value =
                        txtFullName.Text.Trim();

                    cmd.Parameters.Add("@Email",
                        SqlDbType.VarChar, -1).Value =
                        txtEmail.Text.Trim();

                    cmd.Parameters.Add("@Mobile",
                        SqlDbType.VarChar, 50).Value =
                        txtMobile.Text.Trim();

                    cmd.Parameters.Add("@Address",
                        SqlDbType.VarChar, 100).Value =
                        txtAddress.Text.Trim();

                    cmd.Parameters.Add("@PostCode",
                        SqlDbType.VarChar, 10).Value =
                        txtPostCode.Text.Trim();

                    cmd.Parameters.Add("@UserID",
                        SqlDbType.Int).Value = userId;

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        lblMessage.Text =
                            "Profile updated successfully!";

                        lblMessage.CssClass =
                            "text-success d-block mb-3";
                    }
                    else
                    {
                        lblMessage.Text =
                            "No changes were saved.";

                        lblMessage.CssClass =
                            "text-danger d-block mb-3";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Profile Update Error: " + ex);

                lblMessage.Text =
                    "Unable to update profile. Please try again.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";
            }
        }
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Login.aspx");
                return;
            }

            if (!Page.IsValid)
                return;

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                lblPasswordMessage.Text = "Please enter your current password.";
                lblPasswordMessage.CssClass = "text-danger";
                return;
            }

            if (newPassword.Length < 8)
            {
                lblPasswordMessage.Text =
                    "New password must be at least 8 characters.";
                lblPasswordMessage.CssClass = "text-danger";
                return;
            }

            if (newPassword != confirmPassword)
            {
                lblPasswordMessage.Text = "Passwords do not match.";
                lblPasswordMessage.CssClass = "text-danger";
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
            {
                con.Open();

                string storedPassword = "";

                // Get current password
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Password FROM dbo.tblUsers WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        lblPasswordMessage.Text = "User account not found.";
                        lblPasswordMessage.CssClass = "text-danger";
                        return;
                    }

                    storedPassword = Convert.ToString(result);
                }

                // Verify current password
                bool isPasswordValid = false;

                if (storedPassword.StartsWith("$2a$") ||
                    storedPassword.StartsWith("$2b$") ||
                    storedPassword.StartsWith("$2y$"))
                {
                    isPasswordValid =
                        BCrypt.Net.BCrypt.Verify(currentPassword, storedPassword);
                }
                else
                {
                    // Support old plain-text passwords
                    isPasswordValid = currentPassword == storedPassword;
                }

                if (!isPasswordValid)
                {
                    lblPasswordMessage.Text = "Current password is incorrect.";
                    lblPasswordMessage.CssClass = "text-danger";
                    return;
                }

                // Hash new password
                string hashedPassword =
                    BCrypt.Net.BCrypt.HashPassword(newPassword);

                // Update database
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE dbo.tblUsers
              SET Password = @Password
              WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100)
                        .Value = hashedPassword;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userId;

                    cmd.ExecuteNonQuery();
                }
            }

            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            lblPasswordMessage.Text =
                "Your password has been changed successfully.";

            lblPasswordMessage.CssClass = "text-success";
        }
    }
}
