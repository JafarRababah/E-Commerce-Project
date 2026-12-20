
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EcommerceSite.User
{
    public partial class Login : Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT UserID, UserName, Password, RoleID
                    FROM dbo.tblUsers
                    WHERE UserName = @UserName", con))
                {
                    cmd.Parameters.Add("@UserName",
                        SqlDbType.VarChar, 100).Value = userName;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            lblMessage.Text = "Invalid username or password.";
                            return;
                        }

                        int userId = Convert.ToInt32(reader["UserID"]);
                        string storedPassword =
                            Convert.ToString(reader["Password"]);

                        string actualUserName =
                            Convert.ToString(reader["UserName"]);

                        int roleId = Convert.ToInt32(reader["RoleID"]);

                        bool validPassword = false;

                        // Check BCrypt password or legacy plain text
                        if (storedPassword.StartsWith("$2a$") ||
                            storedPassword.StartsWith("$2b$") ||
                            storedPassword.StartsWith("$2y$"))
                        {
                            validPassword =
                                BCrypt.Net.BCrypt.Verify(
                                    password, storedPassword);
                        }
                        else
                        {
                            validPassword =
                                string.Equals(
                                    password,
                                    storedPassword,
                                    StringComparison.Ordinal);
                        }

                        if (!validPassword)
                        {
                            lblMessage.Text =
                                "Invalid username or password.";
                            return;
                        }

                        reader.Close();

                        // Upgrade legacy password to BCrypt
                        if (!storedPassword.StartsWith("$2a$") &&
                            !storedPassword.StartsWith("$2b$") &&
                            !storedPassword.StartsWith("$2y$"))
                        {
                            string newHash =
                                BCrypt.Net.BCrypt.HashPassword(password);

                            using (SqlCommand updateCmd =
                                new SqlCommand(@"
                                    UPDATE dbo.tblUsers
                                    SET Password = @Password
                                    WHERE UserID = @UserID", con))
                            {
                                updateCmd.Parameters.Add(
                                    "@Password", SqlDbType.VarChar, 100)
                                    .Value = newHash;

                                updateCmd.Parameters.Add(
                                    "@UserID", SqlDbType.Int)
                                    .Value = userId;

                                updateCmd.ExecuteNonQuery();
                            }
                           
                        }
                        else
                        {
                            validPassword =
                                string.Equals(
                                    password,
                                    storedPassword,
                                    StringComparison.Ordinal);
                        }
                        // Start a fresh authenticated session
                        Session.Clear();
                        Session["UserID"] = userId;
                        Session["UserName"] = actualUserName;
                        Session["RoleID"] = roleId;

                        Session.Timeout = 30;
                        // Redirect user according to role
                        if (roleId == 1 || roleId == 3)
                        {
                            Response.Redirect("~/Admin/Orders.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }

                        if (roleId == 2)
                        {
                            Response.Redirect("~/User/Default.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }

                        // Unknown role
                        Session.Clear();
                        lblMessage.Text = "Your account does not have a valid role.";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Login Error: " + ex);

                lblMessage.Text =
                    "An error occurred during login. Please try again.";
            }
        }
    }
}
