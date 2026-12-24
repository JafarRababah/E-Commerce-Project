//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Data;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.IO;

//namespace EcommerceSite.Admin
//{
//    public partial class Product : System.Web.UI.Page
//    {
//        SqlConnection con;
//        SqlCommand cmd;
//        SqlDataAdapter adapter;
//        DataTable tbl;
//        string[] imagePath;
//        ProductObj productObj;
//        ProductDAL productDAL;
//        List<ProductImageObj> productImages = new List<ProductImageObj>();
//        int defaultImgAfterEdit = 0;
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            Session["breakCumbTitle"] = "Manage Product";
//            Session["breakCumbPage"] = "Product";
//            if (!IsPostBack)
//            {
//                GetCategories();
//                if (Request.QueryString["id"] != null)
//                {
//                    GetProductDetails();
//                }
//            }
//            lblMsg.Visible = false;
//        }
//        void GetCategories()
//        {
//            con = new SqlConnection(clsUtils.GetConnection());
//            cmd = new SqlCommand("sp_Category", con);
//            cmd.Parameters.AddWithValue("@Action", "GetAll");
//            cmd.CommandType = CommandType.StoredProcedure;
//            adapter = new SqlDataAdapter(cmd);
//            tbl = new DataTable();
//            adapter.Fill(tbl);
//            ddlCategory.DataSource = tbl;
//            ddlCategory.DataTextField = "CategoryName";
//            ddlCategory.DataValueField = "CategoryID";
//            ddlCategory.DataBind();
//        }
//        void GetSubCategories(int CategoryId)
//        {
//            con = new SqlConnection(clsUtils.GetConnection());
//            cmd = new SqlCommand("sp_SubCategory", con);
//            cmd.Parameters.AddWithValue("@Action", "SubCategoryByID");
//            cmd.Parameters.AddWithValue("@CategoryID", CategoryId);
//            cmd.CommandType = CommandType.StoredProcedure;
//            adapter = new SqlDataAdapter(cmd);
//            tbl = new DataTable();
//            adapter.Fill(tbl);
//            ddlSubCategory.Items.Clear();
//            ddlSubCategory.DataSource = tbl;
//            ddlSubCategory.DataTextField = "SubCategoryName";
//            ddlSubCategory.DataValueField = "SubCategoryID";
//            ddlSubCategory.DataBind();
//            ddlSubCategory.Items.Insert(0, "Select SubCategory");
//        }

//        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            GetSubCategories(Convert.ToInt32(ddlCategory.SelectedValue));
//        }
//        void GetProductDetails()
//        {
//            if (Request.QueryString["id"] != null)
//            {
//                int productID=Convert.ToInt32(Request.QueryString["id"]);
//                productDAL = new ProductDAL();
//                DataTable dt=productDAL.ProductByIdWithImages(productID);
//                if(dt.Rows.Count > 0)
//                {
//                    txtProductName.Text = dt.Rows[0]["ProductName"].ToString();
//                    txtProductPrice.Text = dt.Rows[0]["Price"].ToString();
//                    txtQuantity.Text = dt.Rows[0]["Quantity"].ToString();
//                    txtShortdescription.Text = dt.Rows[0]["ShortDescription"].ToString();
//                    txtLongDescription.Text = dt.Rows[0]["LongDescription"].ToString();
//                    txtAdditionalDescription.Text = dt.Rows[0]["AdditionalDescription"].ToString();
//                    string[] color = dt.Rows[0]["Color"].ToString().Split('\u002c');
//                    string[] size = dt.Rows[0]["Size"].ToString().Split('\u002c');
//                    for(int i = 0; i < color.Length - 1; i++)
//                    {
//                        lboxColor.Items.FindByText(color[i]).Selected=true;
//                    }
//                    for(int i=0;i<size.Length - 1; i++)
//                    {
//                        lboxSize.Items.FindByText(size[i]).Selected=true;
//                    }
//                    txtCompanyName.Text = dt.Rows[0]["CompanyName"].ToString() ;
//                    ddlCategory.SelectedValue = dt.Rows[0]["CategoryID"].ToString();
//                    GetSubCategories(Convert.ToInt32(dt.Rows[0]["CategoryID"]));
//                    ddlSubCategory.SelectedValue = dt.Rows[0]["SubCategoryID"].ToString();
//                    cbIsCustomized.Checked = Convert.ToBoolean(dt.Rows[0]["IsCustomized"]);
//                    cbIsActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"]);
//                    rblDefaultImage.SelectedIndex = Convert.ToInt32(dt.Rows[0]["DefaultImage"]);
//                    hfDefImagePos.Value = (Convert.ToInt32(dt.Rows[0]["DefaultImage"]) + 1).ToString();
//                    imageProduct1.ImageUrl = "../" + dt.Rows[0]["Image1"].ToString().Substring(0, dt.Rows[0]["Image1"].ToString().IndexOf(":"));
//                    imageProduct2.ImageUrl = "../" + dt.Rows[0]["Image2"].ToString().Substring(0, dt.Rows[0]["Image2"].ToString().IndexOf(":"));
//                    imageProduct3.ImageUrl = "../" + dt.Rows[0]["Image3"].ToString().Substring(0, dt.Rows[0]["Image3"].ToString().IndexOf(":"));
//                    imageProduct4.ImageUrl = "../" + dt.Rows[0]["Image4"].ToString().Substring(0, dt.Rows[0]["Image4"].ToString().IndexOf(":"));
//                    imageProduct1.Width = 200;
//                    imageProduct2.Width = 200;
//                    imageProduct3.Width = 200;
//                    imageProduct4.Width = 200;
//                    imageProduct1.Style.Remove("display");
//                    imageProduct2.Style.Remove("display");
//                    imageProduct3.Style.Remove("display");
//                    imageProduct4.Style.Remove("display");
//                    btnAddOrUpdate.Text = "Update";
//                }
//            }
//        }
//        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
//        {

//            try
//            {
//                string selectedColor = string.Empty;
//                string selectedSize = string.Empty;
//                bool isValid = false;
//                bool isValidToExcute = false;
//                List<string> list = new List<string>();
//                bool isImageSaved = false;
//                if (Request.QueryString["id"] == null)
//                {
//                    if (fuFirstImage.HasFile && fuSecondImage.HasFile && fuThirdImage.HasFile && fuFourthImage.HasFile)
//                    {
//                        list.Add(fuFirstImage.FileName);
//                        list.Add(fuSecondImage.FileName);
//                        list.Add(fuThirdImage.FileName);
//                        list.Add(fuFourthImage.FileName);
//                        string[] fu = list.ToArray();
//                        #region validate images
//                        for (int i = 0; i <= fu.Length - 1; i++)
//                        {
//                            if (clsUtils.IsValidExtention(fu[i]))
//                            {
//                                isValid = true;
//                            }
//                            else
//                            {
//                                isValid = false; break;
//                            }
//                        }
//                        #endregion
//                        #region after image validation proceeding to add product
//                        if (isValid)
//                        {
//                            imagePath = clsUtils.getImagePath(fu);
//                            for (int i = 0; i < imagePath.Length; i++)
//                            {

//                                for (int j = i; i < rblDefaultImage.Items.Count;)
//                                {
//                                    productImages.Add
//                                        (
//                                        new ProductImageObj()
//                                        {
//                                            ImageURL = imagePath[i],
//                                            DefaultImage = Convert.ToBoolean(rblDefaultImage.Items[j].Selected)
//                                        }
//                                        );
//                                    break;

//                                }
//                                #region saving all images
//                                if (i == 0)
//                                {
//                                    fuFirstImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 1)
//                                {
//                                    fuSecondImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 2)
//                                {
//                                    fuThirdImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 3)
//                                {
//                                    fuFourthImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                #endregion
//                            }
//                            #region saving new product
//                            if (isImageSaved)
//                            {
//                                selectedColor = clsUtils.getItemWithCommaSeparater(lboxColor);
//                                selectedSize = clsUtils.getItemWithCommaSeparater(lboxSize);
//                                productDAL = new ProductDAL();
//                                productObj = new ProductObj()
//                                {
//                                    ProductID =Request.QueryString["id"]==null?0: Convert.ToInt32(Request.QueryString["id"]),
//                                    ProductName = txtProductName.Text.Trim(),
//                                    ShortDescription = txtShortdescription.Text.Trim(),
//                                    LongDescription = txtLongDescription.Text.Trim(),
//                                    AdditionalDescription = txtAdditionalDescription.Text.Trim(),
//                                    Price = Convert.ToDecimal(txtProductPrice.Text.Trim()),
//                                    Quantity = Convert.ToInt32(txtQuantity.Text.Trim()),
//                                    Size = selectedSize,
//                                    Color = selectedColor,
//                                    CompanyName = txtCompanyName.Text.Trim(),
//                                    CategoryID = Convert.ToInt32(ddlCategory.SelectedValue),
//                                    SubCategoryID = Convert.ToInt32(ddlSubCategory.SelectedValue),
//                                    IsCustomized = cbIsCustomized.Checked,
//                                    IsActive = cbIsActive.Checked,
//                                    ProductImages = productImages
//                                };
//                                int r = productDAL.AddUpdateProduct(productObj);
//                                if (r > 0)
//                                {
//                                    DisplayMessage("Product Saved Successful", "success");
//                                    Response.AddHeader("REFRESH", "2;URL=ProductList.aspx");
//                                }
//                                else
//                                {
//                                    DeleteFile(imagePath);
//                                    DisplayMessage("Product Cannot Save", "warning");
//                                }
//                            }
//                            else
//                            {
//                                DeleteFile(imagePath);
//                            }
//                            #endregion
//                        }

//                        else
//                        {
//                            DisplayMessage("Please Select .jpg, jpeg, png file for images", "warning");
//                        }

//                        #endregion

//                    }


//                    else
//                    {
//                        DisplayMessage("Please Select all product images", "warning");
//                    }
//                }
//                else
//                {
//                    if (fuFirstImage.HasFile && fuSecondImage.HasFile && fuThirdImage.HasFile && fuFourthImage.HasFile)
//                    {
//                        list.Add(fuFirstImage.FileName);
//                        list.Add(fuSecondImage.FileName);
//                        list.Add(fuThirdImage.FileName);
//                        list.Add(fuFourthImage.FileName);
//                        string[] fu = list.ToArray();
//                        #region validate images
//                        for (int i = 0; i < fu.Length; i++)
//                        {
//                            if (clsUtils.IsValidExtention(fu[i]))
//                            {
//                                isValid = true;
//                            }
//                            else
//                            {
//                                isValid = false; break;
//                            }
//                        }
//                        #endregion

//                        #region after image validation proceeding to add product
//                        if (isValid)
//                        {
//                            imagePath = clsUtils.getImagePath(fu);
//                            for (int i = 0; i < imagePath.Length ; i++)
//                            {

//                                for (int j = i; i < rblDefaultImage.Items.Count;)
//                                {
//                                    productImages.Add
//                                        (
//                                        new ProductImageObj()
//                                        {
//                                            ImageURL = imagePath[i],
//                                            DefaultImage = Convert.ToBoolean(rblDefaultImage.Items[j].Selected)
//                                        }
//                                        );
//                                    break;

//                                }
//                                #region saving all images
//                                if (i == 0)
//                                {
//                                    fuFirstImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 1)
//                                {
//                                    fuSecondImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 2)
//                                {
//                                    fuThirdImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                if (i == 3)
//                                {
//                                    fuFourthImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("Images/Product/", ""));
//                                    isImageSaved = true;
//                                }
//                                #endregion
//                            }

//                            if (isImageSaved)
//                            {
//                                isValidToExcute = true;
//                            }
//                            else
//                            {
//                                DeleteFile(imagePath);
//                            }

//                        }

//                        else
//                        {
//                            DisplayMessage("Please Select .jpg, jpeg, png file for images", "warning");
//                        }

//                        #endregion
//                    }
//                    else if (fuFirstImage.HasFile || fuSecondImage.HasFile || fuThirdImage.HasFile || fuFourthImage.HasFile)
//                    {
//                        DisplayMessage("Please add all 4 product images if yoou want to update it", "warning");
//                    }
//                    else
//                    {
//                        // update product without image
//                        if (Convert.ToInt32(hfDefImagePos.Value) != Convert.ToInt32(rblDefaultImage.SelectedValue))
//                        {
//                            defaultImgAfterEdit=Convert.ToInt32(rblDefaultImage.SelectedValue);
//                        }
//                        isValidToExcute=true;
//                    }

//                    #region updating  product
//                    if (isImageSaved)
//                    {
//                        selectedColor = clsUtils.getItemWithCommaSeparater(lboxColor);
//                        selectedSize = clsUtils.getItemWithCommaSeparater(lboxSize);
//                        productDAL = new ProductDAL();
//                        productObj = new ProductObj()
//                        {
//                            ProductID = Convert.ToInt32(Request.QueryString["id"]),
//                            ProductName = txtProductName.Text.Trim(),
//                            ShortDescription = txtShortdescription.Text.Trim(),
//                            LongDescription = txtLongDescription.Text.Trim(),
//                            AdditionalDescription = txtAdditionalDescription.Text.Trim(),
//                            Price = Convert.ToDecimal(txtProductPrice.Text.Trim()),
//                            Quantity = Convert.ToInt32(txtQuantity.Text.Trim()),
//                            Size = selectedSize,
//                            Color = selectedColor,
//                            CompanyName = txtCompanyName.Text.Trim(),
//                            CategoryID = Convert.ToInt32(ddlCategory.SelectedValue),
//                            SubCategoryID = Convert.ToInt32(ddlSubCategory.SelectedValue),
//                            IsCustomized = cbIsCustomized.Checked,
//                            IsActive = cbIsActive.Checked,
//                            ProductImages = productImages,
//                            DefaultImagePosition = defaultImgAfterEdit
//                        };
//                        int r = productDAL.AddUpdateProduct(productObj);
//                        if (r > 0)
//                        {
//                            DisplayMessage("Product updated Successful", "success");
//                            Response.AddHeader("REFRESH", "2;URL=ProductList.aspx");
//                        }
//                        else
//                        {
//                            DeleteFile(imagePath);
//                            DisplayMessage("Product Cannot update at this moment", "warning");
//                        }
//                    }
//                    else
//                    {
//                        DisplayMessage("Something wrong", "danger");
//                    }
//                    #endregion
//                }

//            }
//            catch (Exception ex)
//            {
//                Response.Write(ex.Message);
//            }

//        }

//        protected void btnClear_Click(object sender, EventArgs e)
//        {
//            Clear();
//        }
//        void DeleteFile(string[] filePath)
//        {
//            for (int i = 0; filePath.Length > i; i++)
//            {
//                if (File.Exists(Server.MapPath("_/" + filePath[i])))
//                {
//                    File.Delete(Server.MapPath("-/" + filePath[i]));
//                }

//            }
//        }
//        void DisplayMessage(string message, string cssClass)
//        {
//            lblMsg.Visible = true;
//            lblMsg.CssClass = "alert alert" + cssClass;
//            lblMsg.Text = message;
//        }
//        private void Clear()
//        {
//            txtAdditionalDescription.Text= string.Empty;
//            txtCompanyName.Text= string.Empty;
//            txtLongDescription.Text= string.Empty;
//            txtProductName.Text= string.Empty;
//            txtProductPrice.Text= string.Empty;
//            txtQuantity.Text= string.Empty;
//            txtShortdescription.Text= string.Empty;
//            txtTags.Text= string.Empty;
//            ddlCategory.ClearSelection();
//            ddlSubCategory.ClearSelection();
//            lblMsg.Text= string.Empty;
//            lboxColor.ClearSelection();
//            lboxSize.ClearSelection();
//            cbIsActive.Checked= false;
//            cbIsCustomized.Checked= false;
//            hfDefImagePos.Value = "0";
//        }
//    }
//}
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;

namespace EcommerceSite.Admin
{
    public partial class Product : System.Web.UI.Page
    {
        private const string ImagesFolder = "Images/Product/";

        private bool IsEditMode
        {
            get { return Request.QueryString["id"] != null; }
        }

        private int ProductID
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breakCumbTitle"] = "Manage Product";
            Session["breakCumbPage"] = "Product";

            if (!IsPostBack)
            {
                if (IsEditMode && ProductID <= 0)
                {
                    Response.Redirect("ProductList.aspx");
                    return;
                }

                GetCategories();

                if (IsEditMode)
                {
                    GetProductDetails();
                }
                else
                {
                    cbIsActive.Checked = true;
                }
            }

            lblMsg.Visible = false;
        }

        // ==========================================
        // Categories
        // ==========================================

        private void GetCategories()
        {
            DataTable tbl = new DataTable();

            using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand("sp_Category", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GetAll");

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(tbl);
                }
            }

            ddlCategory.DataSource = tbl;
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryID";
            ddlCategory.DataBind();
        }

        private void GetSubCategories(int categoryId)
        {
            DataTable tbl = new DataTable();

            using (SqlConnection con = new SqlConnection(clsUtils.GetConnection()))
            using (SqlCommand cmd = new SqlCommand("sp_SubCategory", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SubCategoryByID");
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(tbl);
                }
            }

            ddlSubCategory.Items.Clear();
            ddlSubCategory.DataSource = tbl;
            ddlSubCategory.DataTextField = "SubCategoryName";
            ddlSubCategory.DataValueField = "SubCategoryID";
            ddlSubCategory.DataBind();

            // the value must be 0 so the required validator (InitialValue="0") works
            ddlSubCategory.Items.Insert(0, new ListItem("Select Sub-Category", "0"));
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int categoryId;

            if (int.TryParse(ddlCategory.SelectedValue, out categoryId) && categoryId > 0)
            {
                GetSubCategories(categoryId);
            }
            else
            {
                ddlSubCategory.Items.Clear();
                ddlSubCategory.Items.Add(new ListItem("Select Sub-Category", "0"));
            }
        }

        // ==========================================
        // Edit mode: load the product
        // ==========================================

        // The image column looks like "Images/Product/abc.jpg: 1"
        private static string ExtractImageUrl(string value)
        {
            value = (value ?? "").Trim();

            int position = value.LastIndexOf(':');

            return position > 0 ? value.Substring(0, position).Trim() : "";
        }

        private static void SelectIfExists(DropDownList list, string value)
        {
            ListItem item = list.Items.FindByValue(value);

            if (item != null)
            {
                list.ClearSelection();
                item.Selected = true;
            }
        }

        private void GetProductDetails()
        {
            ProductDAL productDAL = new ProductDAL();
            DataTable dt = productDAL.ProductByIdWithImages(ProductID);

            if (dt == null || dt.Rows.Count == 0)
            {
                Response.Redirect("ProductList.aspx");
                return;
            }

            DataRow row = dt.Rows[0];

            txtProductName.Text = Convert.ToString(row["ProductName"]);
            txtProductPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.00", CultureInfo.InvariantCulture);
            txtQuantity.Text = Convert.ToString(row["Quantity"]);
            txtShortdescription.Text = Convert.ToString(row["ShortDescription"]);
            txtLongDescription.Text = Convert.ToString(row["LongDescription"]);
            txtAdditionalDescription.Text = Convert.ToString(row["AdditionalDescription"]);
            txtCompanyName.Text = Convert.ToString(row["CompanyName"]);

            // Size and color are managed as variants now. The old values are kept
            // untouched so editing an old product does not erase them.
            ViewState["LegacySize"] = Convert.ToString(row["Size"]);
            ViewState["LegacyColor"] = Convert.ToString(row["Color"]);

            SelectIfExists(ddlCategory, Convert.ToString(row["CategoryID"]));

            int categoryId;

            if (int.TryParse(ddlCategory.SelectedValue, out categoryId) && categoryId > 0)
            {
                GetSubCategories(categoryId);
                SelectIfExists(ddlSubCategory, Convert.ToString(row["SubCategoryID"]));
            }

            cbIsCustomized.Checked = Convert.ToBoolean(row["IsCustomized"]);
            cbIsActive.Checked = Convert.ToBoolean(row["IsActive"]);

            int defaultIndex = Convert.ToInt32(row["DefaultImage"]);

            if (defaultIndex < 0 || defaultIndex >= rblDefaultImage.Items.Count)
                defaultIndex = 0;

            rblDefaultImage.SelectedIndex = defaultIndex;
            hfDefImagePos.Value = (defaultIndex + 1).ToString();

            Image[] previews = { imageProduct1, imageProduct2, imageProduct3, imageProduct4 };

            for (int i = 0; i < previews.Length; i++)
            {
                string url = ExtractImageUrl(Convert.ToString(row["Image" + (i + 1)]));

                if (url.Length == 0)
                    continue;

                previews[i].ImageUrl = "../" + url;
                previews[i].Width = 200;
                previews[i].Style.Remove("display");
            }

            btnAddOrUpdate.Text = "Update";
        }

        // Paths of the images the product currently has (to delete them after an update)
        private List<string> GetCurrentImagePaths()
        {
            List<string> paths = new List<string>();

            DataTable dt = new ProductDAL().ProductByIdWithImages(ProductID);

            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 1; i <= 4; i++)
                {
                    string url = ExtractImageUrl(Convert.ToString(dt.Rows[0]["Image" + i]));

                    if (url.Length > 0)
                        paths.Add(url);
                }
            }

            return paths;
        }

        // ==========================================
        // Save
        // ==========================================

        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            List<string> savedFiles = new List<string>();

            try
            {
                bool isEdit = IsEditMode;

                if (isEdit && ProductID <= 0)
                {
                    DisplayMessage("Invalid product", "danger");
                    return;
                }

                // ----- numbers -----
                decimal price;

                if (!decimal.TryParse(txtProductPrice.Text.Trim(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out price) || price < 0)
                {
                    DisplayMessage("Product price is not valid", "warning");
                    return;
                }

                int quantity;

                if (!int.TryParse(txtQuantity.Text.Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out quantity) || quantity < 0)
                {
                    DisplayMessage("Quantity is not valid", "warning");
                    return;
                }

                int categoryId;

                if (!int.TryParse(ddlCategory.SelectedValue, out categoryId) || categoryId <= 0)
                {
                    DisplayMessage("Please select a category", "warning");
                    return;
                }

                int subCategoryId;

                if (!int.TryParse(ddlSubCategory.SelectedValue, out subCategoryId) || subCategoryId <= 0)
                {
                    DisplayMessage("Please select a sub-category", "warning");
                    return;
                }

                int defaultPos;

                if (!int.TryParse(rblDefaultImage.SelectedValue, out defaultPos) ||
                    defaultPos < 1 || defaultPos > 4)
                {
                    DisplayMessage("Please select the default image", "warning");
                    return;
                }

                // ----- images -----
                FileUpload[] uploads = { fuFirstImage, fuSecondImage, fuThirdImage, fuFourthImage };
                int fileCount = uploads.Count(u => u.HasFile);

                if (!isEdit && fileCount < 4)
                {
                    DisplayMessage("Please select all product images", "warning");
                    return;
                }

                if (isEdit && fileCount > 0 && fileCount < 4)
                {
                    DisplayMessage("Please add all 4 product images if you want to update them", "warning");
                    return;
                }

                bool hasNewImages = fileCount == 4;
                List<ProductImageObj> productImages = new List<ProductImageObj>();
                List<string> oldImages = new List<string>();
                int newDefaultPosition = 0;

                if (hasNewImages)
                {
                    string[] names = uploads.Select(u => u.FileName).ToArray();

                    if (!names.All(n => clsUtils.IsValidExtention(n)))
                    {
                        DisplayMessage("Please select .jpg, .jpeg or .png files for the images", "warning");
                        return;
                    }

                    string[] imagePath = clsUtils.getImagePath(names);

                    if (isEdit)
                        oldImages = GetCurrentImagePaths();

                    for (int i = 0; i < imagePath.Length; i++)
                    {
                        string diskPath = Server.MapPath("~/" + ImagesFolder) +
                            imagePath[i].Replace(ImagesFolder, "");

                        uploads[i].PostedFile.SaveAs(diskPath);
                        savedFiles.Add(imagePath[i]);

                        productImages.Add(new ProductImageObj
                        {
                            ImageURL = imagePath[i],
                            DefaultImage = (i + 1) == defaultPos
                        });
                    }
                }
                else if (isEdit)
                {
                    // no new images: only the default image may have changed
                    int currentDefault;
                    int.TryParse(hfDefImagePos.Value, out currentDefault);

                    if (defaultPos != currentDefault)
                        newDefaultPosition = defaultPos;
                }

                // ----- product -----
                string legacySize = Convert.ToString(ViewState["LegacySize"]);
                string legacyColor = Convert.ToString(ViewState["LegacyColor"]);

                ProductObj productObj = new ProductObj
                {
                    ProductID = isEdit ? ProductID : 0,
                    ProductName = txtProductName.Text.Trim(),
                    ShortDescription = txtShortdescription.Text.Trim(),
                    LongDescription = txtLongDescription.Text.Trim(),
                    AdditionalDescription = txtAdditionalDescription.Text.Trim(),
                    Price = price,
                    Quantity = quantity,
                    Size = string.IsNullOrEmpty(legacySize) ? null : legacySize,
                    Color = string.IsNullOrEmpty(legacyColor) ? null : legacyColor,
                    CompanyName = txtCompanyName.Text.Trim(),
                    CategoryID = categoryId,
                    SubCategoryID = subCategoryId,
                    IsCustomized = cbIsCustomized.Checked,
                    IsActive = cbIsActive.Checked,
                    ProductImages = productImages,
                    DefaultImagePosition = newDefaultPosition
                };

                int savedProductId = new ProductDAL().AddUpdateProduct(productObj);

                if (savedProductId > 0)
                {
                    if (isEdit)
                    {
                        if (hasNewImages)
                            DeleteFiles(oldImages);

                        DisplayMessage("Product updated successfully", "success");
                        Response.AddHeader("REFRESH", "2;URL=ProductList.aspx");
                    }
                    else
                    {
                        DisplayMessage("Product saved. Now add its variants (size, color, volume...) if it has any.", "success");
                        Response.AddHeader("REFRESH", "2;URL=ProductVariants.aspx?id=" + savedProductId);
                    }
                }
                else
                {
                    DeleteFiles(savedFiles);
                    DisplayMessage(isEdit
                        ? "The product cannot be updated at this moment"
                        : "The product cannot be saved", "warning");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Product save error: " + ex);
                DeleteFiles(savedFiles);
                DisplayMessage("Something went wrong. Please try again.", "danger");
            }
        }

        // ==========================================
        // Reset
        // ==========================================

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            if (IsEditMode)
            {
                // reload the saved values
                Response.Redirect(Request.RawUrl);
                return;
            }

            txtProductName.Text = string.Empty;
            txtProductPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtShortdescription.Text = string.Empty;
            txtLongDescription.Text = string.Empty;
            txtAdditionalDescription.Text = string.Empty;
            txtCompanyName.Text = string.Empty;
            txtTags.Text = string.Empty;

            ddlCategory.ClearSelection();
            ddlSubCategory.Items.Clear();
            ddlSubCategory.Items.Add(new ListItem("Select Sub-Category", "0"));

            rblDefaultImage.ClearSelection();
            hfDefImagePos.Value = "0";

            cbIsActive.Checked = true;
            cbIsCustomized.Checked = false;

            Image[] previews = { imageProduct1, imageProduct2, imageProduct3, imageProduct4 };

            foreach (Image preview in previews)
            {
                preview.ImageUrl = "";
                preview.Style["display"] = "none";
            }

            lblMsg.Visible = false;
        }

        // ==========================================
        // Helpers
        // ==========================================

        // filePaths are relative to the site root, e.g. Images/Product/abc.jpg
        private void DeleteFiles(IEnumerable<string> filePaths)
        {
            foreach (string path in filePaths)
            {
                try
                {
                    string relative = (path ?? "").Replace("\\", "/").TrimStart('/');

                    // only files inside the product images folder may be deleted
                    if (!relative.StartsWith(ImagesFolder, StringComparison.OrdinalIgnoreCase))
                        continue;

                    string fullPath = Server.MapPath("~/" + relative);

                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("DeleteFiles error: " + ex);
                }
            }
        }

        private void DisplayMessage(string message, string cssClass)
        {
            lblMsg.Visible = true;
            lblMsg.CssClass = "alert alert-" + cssClass;
            lblMsg.Text = message;
        }
    }
}
