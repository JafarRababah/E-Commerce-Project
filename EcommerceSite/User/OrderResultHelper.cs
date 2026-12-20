
using System;
using System.Data;
using System.Data.SqlClient;

namespace EcommerceSite.User
{
    public static class OrderResultHelper
    {
        public static DataTable GetOrder(
            int userId,
            string orderNo,
            string expectedPaymentMode,
            string expectedPaymentStatus)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
            {
                string query = @"
                    SELECT
                        o.OrderNo,
                        MAX(p.NAme) AS CustomerName,
                        MAX(p.PaymentMode) AS PaymentMode,
                        MAX(p.PaymentStatus) AS PaymentStatus,
                        MAX(o.OrderDate) AS OrderDate,
                        SUM(o.Quantity * ISNULL(o.UnitPrice, 0)) AS TotalAmount
                    FROM dbo.tblOrders o
                    INNER JOIN dbo.tblPayment p
                        ON p.PaymentID = o.PaymentID
                    WHERE o.UserID = @UserID
                      AND o.OrderNo = @OrderNo
                      AND o.Iscancel = 0
                    GROUP BY o.OrderNo
                    HAVING
                        (
                            @PaymentMode IS NULL
                            OR MAX(p.PaymentMode) = @PaymentMode
                        )
                        AND
                        (
                            @PaymentStatus IS NULL
                            OR MAX(p.PaymentStatus) = @PaymentStatus
                        );";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userId;

                    cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar, 50)
                        .Value = orderNo;

                    cmd.Parameters.Add("@PaymentMode", SqlDbType.VarChar, 50)
                        .Value = string.IsNullOrEmpty(expectedPaymentMode)
                            ? (object)DBNull.Value
                            : expectedPaymentMode;

                    cmd.Parameters.Add("@PaymentStatus", SqlDbType.VarChar, 20)
                        .Value = string.IsNullOrEmpty(expectedPaymentStatus)
                            ? (object)DBNull.Value
                            : expectedPaymentStatus;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}
