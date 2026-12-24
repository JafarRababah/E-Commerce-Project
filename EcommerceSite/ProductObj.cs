//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Web;

//namespace EcommerceSite
//{
//	public class ProductObj
//	{
//		public int ProductID { get; set; }
//		public string ProductName { get; set; }
//		public string ShortDescription { get; set; }
//		public string LongDescription { get; set; }
//		public string AdditionalDescription { get; set; }
//		public decimal Price { get; set; }
//		public int Quantity { get; set; }
//		public string Size { get; set; }
//		public string Color { get; set; }
//		public string CompanyName { get; set; }
//		public int CategoryID { get; set; }
//		public int SubCategoryID { get; set; }
//		public bool IsCustomized { get; set; }
//		public bool IsActive { get; set; }
//		public DateTime CreateDate { get; set; }
//		public List<ProductImageObj> ProductImages { get; set; }=new List<ProductImageObj>();
//		public int DefaultImagePosition { get; set; }
//	}
//	public class ProductImageObj
//	{
//		public int ImageID { get; set; }
//		public string ImageURL { get; set; }
//		public int ProductID { get; set; }
//		public bool DefaultImage { get; set; }

//    }
//	public class ProductDAL
//	{
//		SqlConnection con;
//		SqlCommand cmd;
//		SqlDataReader reader;
//		DataTable tbl;
//		SqlTransaction transaction;
//		SqlDataAdapter adapter;
//		public int AddUpdateProduct(ProductObj productBo)
//		{
//			int result = 0;
//			int productID = 0;
//			string type = "Insert";
//			using (con=new SqlConnection(clsUtils.GetConnection()))
//			{
//				try
//				{
//					var productImages = productBo.ProductImages;
//                    #region insert product
//					con.Open();
//					transaction = con.BeginTransaction();
//					productID=productBo.ProductID;
//					cmd=new SqlCommand("sp_Product",con,transaction);
//					cmd.Parameters.AddWithValue("@Action", productID==0?type="Insert":type="Update");
//					cmd.Parameters.AddWithValue("@ProductName", productBo.ProductName);
//					cmd.Parameters.AddWithValue("@ShortDescription", productBo.ShortDescription);
//					cmd.Parameters.AddWithValue("@LongDescription", productBo.LongDescription);
//					cmd.Parameters.AddWithValue("@AdditionalDescription", productBo.AdditionalDescription);
//					cmd.Parameters.AddWithValue("@Price", productBo.Price);
//					cmd.Parameters.AddWithValue("@Quantity", productBo.Quantity);
//					cmd.Parameters.AddWithValue("@Size", productBo.Size);
//					cmd.Parameters.AddWithValue("@Color", productBo.Color);
//					cmd.Parameters.AddWithValue("@CompanyName", productBo.CompanyName);
//					cmd.Parameters.AddWithValue("@CategoryID", productBo.CategoryID);
//					cmd.Parameters.AddWithValue("@SubCategoryID", productBo.SubCategoryID);
//					cmd.Parameters.AddWithValue("@Sold",0);
//					cmd.Parameters.AddWithValue("@IsCustomized", productBo.IsCustomized);
//					cmd.Parameters.AddWithValue("@IsActive", productBo.IsActive);
//					if (productID > 0)
//					{
//						cmd.Parameters.AddWithValue("@ProductID",productBo.ProductID);
//					}

//					cmd.CommandType = CommandType.StoredProcedure;
//					cmd.ExecuteNonQuery();
//					if(productID ==0)
//					{
//						cmd=new SqlCommand("sp_Product",con,transaction);
//						cmd.Parameters.AddWithValue("@Action", "RecentProduct");
//						cmd.CommandType=CommandType.StoredProcedure;
//                        reader=cmd.ExecuteReader();
//						while (reader.Read())
//						{
//							productID = (int)reader["ProductID"];
//						}
//						reader.Close();
//					}
//					#endregion
//					#region insert Images
//					if (productID > 0)
//					{
//						if (type == "Insert")
//						{


//						foreach(var image in productImages)
//						{
//							cmd = new SqlCommand("sp_Product", con, transaction);
//							cmd.Parameters.AddWithValue("@Action", "InsertProductImages");
//							cmd.Parameters.AddWithValue("@ImageURL", image.ImageURL);
//							cmd.Parameters.AddWithValue("@ProductID", productID);
//							cmd.Parameters.AddWithValue("@DefaultImage", image.DefaultImage);
//							cmd.CommandType= CommandType.StoredProcedure;
//							cmd.ExecuteNonQuery();
//							result = 1;
//						}
//                        }
//						else // update images
//						{
//							bool isTrue = false;
//							if(productImages.Count != 0)
//							{
//                                cmd = new SqlCommand("sp_Product", con, transaction);
//                                cmd.Parameters.AddWithValue("@Action", "DeleteImages");
//                                cmd.Parameters.AddWithValue("@ProductID", productID);
//                                cmd.CommandType = CommandType.StoredProcedure;
//                                cmd.ExecuteNonQuery();
//								isTrue= true;
//                            }
//							else
//							{
//								int defaultImagePos = productBo.DefaultImagePosition;
//								if(defaultImagePos > 0)
//								{
//                                    cmd = new SqlCommand("sp_Product", con, transaction);
//                                    cmd.Parameters.AddWithValue("@Action", "UpdateImages");
//                                    cmd.Parameters.AddWithValue("@ProductID", productID);
//                                    cmd.Parameters.AddWithValue("@DefaultImage", defaultImagePos);
//                                    cmd.CommandType = CommandType.StoredProcedure;
//                                    cmd.ExecuteNonQuery();
//                                    result = 1;
//                                }
//								else
//								{
//									result = 1;
//								}
//							}
//							if (isTrue)
//							{
//                                foreach (var image in productImages)
//                                {
//                                    cmd = new SqlCommand("sp_Product", con, transaction);
//                                    cmd.Parameters.AddWithValue("@Action", "InsertProductImages");
//                                    cmd.Parameters.AddWithValue("@ImageURL", image.ImageURL);
//                                    cmd.Parameters.AddWithValue("@ProductID", productID);
//                                    cmd.Parameters.AddWithValue("@DefaultImage", image.DefaultImage);
//                                    cmd.CommandType = CommandType.StoredProcedure;
//                                    cmd.ExecuteNonQuery();
//                                    result = 1;
//                                }
//                            }
//						}
//                    }
//                    #endregion
//					transaction.Commit();
//                }
//                catch (Exception ex)
//				{
//					try
//					{
//						transaction.Rollback();
//						result = 0;
//					}
//					catch (Exception e)
//					{
//						throw;
//					}
//				}
//			}
//			return result;
//		}
//		public DataTable ProductByIdWithImages(int productID)
//		{
//			try
//			{
//				DataTable dt=ProductById(productID);
//				dt.Columns.Add("Image2");
//                dt.Columns.Add("Image3");
//                dt.Columns.Add("Image4");
//                dt.Columns.Add("DefaultImage");
//				DataRow dr = dt.NewRow();
//				string images = dt.Rows[0]["Image1"].ToString();
//				string[] imgArr=images.Split(';');
//				string imag;
//				int rb = 0;
//				foreach(string img in imgArr)
//				{
//					imag = img.Substring(img.IndexOf(": ") + 1);
//					if (imag.Trim() == "1")
//					{
//						break;
//					}
//					else
//					{
//						rb++;
//					}
//				}
//				foreach (DataRow dataRow in dt.Rows)
//				{
//					for(int i = 0; i < 4; i++)
//					{
//						dataRow["image" + (i + 1)] = imgArr[i].Trim();
//					}
//					dataRow["DefaultImage"] = rb;
//				}
//				return dt;
//			}
//			catch (Exception ex)
//			{
//                Console.WriteLine(ex.Message);
//                return null;
//            }
//		}
//		public DataTable ProductById(int pID)
//		{
//			try
//			{
//				using(con=new SqlConnection(clsUtils.GetConnection()))
//				{
//					con.Open();
//					cmd = new SqlCommand("sp_Product", con);
//					cmd.Parameters.AddWithValue("@Action", "GetAllByID");
//					cmd.Parameters.AddWithValue("@ProductID", pID);
//					cmd.CommandType = CommandType.StoredProcedure;
//					adapter=new SqlDataAdapter(cmd);
//					tbl= new DataTable();
//					adapter.Fill(tbl);
//					return tbl;
//				}
//			}
//			catch (Exception ex)
//			{
//				Console.WriteLine(ex.Message);
//				return null;
//			}
//			//return tbl;
//		}
//        public DataTable ProductWithDefaultImg()
//        {
//            try
//            {
//                using (con = new SqlConnection(clsUtils.GetConnection()))
//                {
//                    con.Open();
//                    cmd = new SqlCommand("sp_Product", con);
//                    cmd.Parameters.AddWithValue("@Action", "Select");
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    adapter = new SqlDataAdapter(cmd);
//                    tbl = new DataTable();
//                    adapter.Fill(tbl);
//                    return tbl;
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//                return null;
//            }
//            //return tbl;
//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EcommerceSite
{
    public class ProductObj
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public string AdditionalDescription { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public string CompanyName { get; set; }
        public int CategoryID { get; set; }
        public int SubCategoryID { get; set; }
        public bool IsCustomized { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public List<ProductImageObj> ProductImages { get; set; } = new List<ProductImageObj>();

        // 1..4: position of the new default image when the product is edited
        // without uploading new images. 0 = do not change.
        public int DefaultImagePosition { get; set; }
    }

    public class ProductImageObj
    {
        public int ImageID { get; set; }
        public string ImageURL { get; set; }
        public int ProductID { get; set; }
        public bool DefaultImage { get; set; }
    }

    public class ProductDAL
    {
        private static object DbValue(string value)
        {
            return value == null ? (object)DBNull.Value : value;
        }

        /// <summary>
        /// Adds (ProductID = 0) or updates a product together with its images,
        /// in one transaction. Returns the ProductID on success, 0 on failure.
        /// The error itself is written to the trace log.
        /// </summary>
        public int AddUpdateProduct(ProductObj product)
        {
            bool isInsert = product.ProductID == 0;
            int productId = product.ProductID;

            using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
            {
                con.Open();

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // ---------- product row ----------
                        using (SqlCommand cmd = new SqlCommand("sp_Product", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@Action", isInsert ? "Insert" : "Update");
                            cmd.Parameters.AddWithValue("@ProductName", DbValue(product.ProductName));
                            cmd.Parameters.AddWithValue("@ShortDescription", DbValue(product.ShortDescription));
                            cmd.Parameters.AddWithValue("@LongDescription", DbValue(product.LongDescription));
                            cmd.Parameters.AddWithValue("@AdditionalDescription", DbValue(product.AdditionalDescription));

                            // explicit precision, otherwise 12.75 can be rounded
                            SqlParameter price = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
                            price.Precision = 18;
                            price.Scale = 2;
                            price.Value = product.Price;

                            cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                            cmd.Parameters.AddWithValue("@Size", DbValue(product.Size));
                            cmd.Parameters.AddWithValue("@Color", DbValue(product.Color));
                            cmd.Parameters.AddWithValue("@CompanyName", DbValue(product.CompanyName));
                            cmd.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                            cmd.Parameters.AddWithValue("@SubCategoryID", product.SubCategoryID);
                            cmd.Parameters.AddWithValue("@IsCustomized", product.IsCustomized);
                            cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                            if (isInsert)
                            {
                                cmd.Parameters.AddWithValue("@Sold", 0);

                                // sp_Product 'Insert' returns SCOPE_IDENTITY()
                                object created = cmd.ExecuteScalar();

                                if (created != null && created != DBNull.Value)
                                {
                                    productId = Convert.ToInt32(created);
                                }
                                else
                                {
                                    // older version of the procedure: no result set
                                    productId = ReadRecentProductId(con, tx);
                                }
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@ProductID", productId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (productId <= 0)
                        {
                            tx.Rollback();
                            return 0;
                        }

                        // ---------- images ----------
                        List<ProductImageObj> images = product.ProductImages ?? new List<ProductImageObj>();

                        if (images.Count > 0)
                        {
                            if (!isInsert)
                            {
                                ExecuteImageCommand(con, tx, "DeleteImages", productId, null, false, 0);
                            }

                            foreach (ProductImageObj image in images)
                            {
                                ExecuteImageCommand(con, tx, "InsertProductImages",
                                    productId, image.ImageURL, image.DefaultImage, 0);
                            }
                        }
                        else if (!isInsert && product.DefaultImagePosition > 0)
                        {
                            ExecuteImageCommand(con, tx, "UpdateImages",
                                productId, null, false, product.DefaultImagePosition);
                        }

                        tx.Commit();
                        return productId;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("AddUpdateProduct error: " + ex);

                        try
                        {
                            tx.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            System.Diagnostics.Trace.TraceError("Rollback error: " + rollbackEx);
                        }

                        return 0;
                    }
                }
            }
        }

        private static int ReadRecentProductId(SqlConnection con, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand("sp_Product", con, tx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "RecentProduct");

                object value = cmd.ExecuteScalar();

                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }

        private static void ExecuteImageCommand(SqlConnection con, SqlTransaction tx, string action,
            int productId, string imageUrl, bool isDefault, int defaultPosition)
        {
            using (SqlCommand cmd = new SqlCommand("sp_Product", con, tx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                if (action == "InsertProductImages")
                {
                    cmd.Parameters.AddWithValue("@ImageURL", DbValue(imageUrl));
                    cmd.Parameters.AddWithValue("@DefaultImage", isDefault);
                }
                else if (action == "UpdateImages")
                {
                    cmd.Parameters.AddWithValue("@DefaultImagePos", defaultPosition);
                }

                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Product with its images. Adds the columns Image2, Image3, Image4 and DefaultImage.
        /// Image1..Image4 hold "url: flag" (empty when the product has fewer images);
        /// DefaultImage is the zero based index of the default image.
        /// Returns null when the product cannot be loaded.
        /// </summary>
        public DataTable ProductByIdWithImages(int productID)
        {
            try
            {
                DataTable dt = ProductById(productID);

                if (dt == null || dt.Rows.Count == 0)
                    return dt;

                dt.Columns.Add("Image2");
                dt.Columns.Add("Image3");
                dt.Columns.Add("Image4");
                dt.Columns.Add("DefaultImage", typeof(int));

                DataRow row = dt.Rows[0];

                string images = Convert.ToString(row["Image1"]);

                string[] parts = string.IsNullOrWhiteSpace(images)
                    ? new string[0]
                    : images.Split(';');

                int defaultIndex = 0;

                for (int i = 0; i < parts.Length; i++)
                {
                    string part = parts[i].Trim();
                    string flag = part.Substring(part.LastIndexOf(':') + 1).Trim();

                    if (flag == "1")
                    {
                        defaultIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < 4; i++)
                {
                    row["Image" + (i + 1)] = i < parts.Length ? parts[i].Trim() : "";
                }

                row["DefaultImage"] = defaultIndex;

                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ProductByIdWithImages error: " + ex);
                return null;
            }
        }

        public DataTable ProductById(int pID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd = new SqlCommand("sp_Product", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "GetAllByID");
                    cmd.Parameters.AddWithValue("@ProductID", pID);

                    DataTable tbl = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(tbl);
                    }

                    return tbl;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ProductById error: " + ex);
                return null;
            }
        }

        public DataTable ProductWithDefaultImg()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
                using (SqlCommand cmd = new SqlCommand("sp_Product", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "Select");

                    DataTable tbl = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(tbl);
                    }

                    return tbl;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ProductWithDefaultImg error: " + ex);
                return null;
            }
        }
    }
}
