using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace EcommerceSite
{
    /// <summary>
    /// Manages the options (Size, Color, Volume ...) and the variants of a product.
    /// Every variant is a separate sellable item that belongs to one main product.
    ///
    /// Tables used (already in your database):
    ///   tblProductOptionGroups   - one row per option of a product (Volume, Concentration)
    ///   tblProductOptionValues   - the values of an option (50ml, 100ml)
    ///   tblProductVariants       - the sellable items (SKU, price, quantity)
    ///   tblProductVariantOptions - which value of each option a variant has
    ///
    /// Template tables (created by 01_VariantTemplates.sql):
    ///   tblCategoryOptionTemplates / tblCategoryOptionTemplateValues
    ///
    /// Business rules (messages are returned through the "message" out parameter,
    /// technical errors are thrown to the caller):
    ///   - an option cannot be added or deleted once the product has variants
    ///   - a value cannot be deleted while a variant uses it
    ///   - every variant must pick one value of every option
    ///   - the same combination cannot be created twice
    /// </summary>
    public class ProductVariantDAL
    {
        private const int MaxNameLength = 50;
        private const int MaxSkuLength = 50;
        private const int MaxCombinations = 200;

        // =====================================================
        // Low level helpers
        // =====================================================

        private static SqlConnection NewConnection()
        {
            return new SqlConnection(clsUtils.GetConnection());
        }

        private static SqlParameter IntParam(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter BitParam(string name, bool value)
        {
            return new SqlParameter(name, SqlDbType.Bit) { Value = value };
        }

        private static SqlParameter TextParam(string name, string value, int size)
        {
            return new SqlParameter(name, SqlDbType.NVarChar, size)
            {
                Value = (object)value ?? DBNull.Value
            };
        }

        // Decimal parameters must declare precision and scale,
        // otherwise SQL Server rounds 12.75 to 13.
        private static SqlParameter MoneyParam(string name, decimal? value)
        {
            SqlParameter p = new SqlParameter(name, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 2;
            p.Value = value.HasValue ? (object)value.Value : DBNull.Value;
            return p;
        }

        private static DataTable Fill(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = NewConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private static int Count(SqlConnection con, SqlTransaction tx,
            string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddRange(parameters);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static int Execute(SqlConnection con, SqlTransaction tx,
            string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        // The SQL must end with: SELECT CAST(SCOPE_IDENTITY() AS INT);
        private static int InsertAndGetId(SqlConnection con, SqlTransaction tx,
            string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddRange(parameters);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static bool HasVariants(SqlConnection con, SqlTransaction tx, int productId)
        {
            return Count(con, tx,
                "SELECT COUNT(*) FROM dbo.tblProductVariants WHERE ProductID = @P",
                IntParam("@P", productId)) > 0;
        }

        private static bool GroupBelongsToProduct(SqlConnection con, SqlTransaction tx,
            int productId, int groupId)
        {
            return Count(con, tx,
                @"SELECT COUNT(*) FROM dbo.tblProductOptionGroups
                  WHERE OptionGroupID = @G AND ProductID = @P",
                IntParam("@G", groupId), IntParam("@P", productId)) > 0;
        }

        private static bool SkuExists(SqlConnection con, SqlTransaction tx,
            string sku, int excludeVariantId)
        {
            return Count(con, tx,
                @"SELECT COUNT(*) FROM dbo.tblProductVariants
                  WHERE SKU = @S AND VariantID <> @V",
                TextParam("@S", sku, MaxSkuLength),
                IntParam("@V", excludeVariantId)) > 0;
        }

        // =====================================================
        // Reading
        // =====================================================

        public DataTable GetProduct(int productId)
        {
            return Fill(@"
                SELECT
                    p.ProductID,
                    p.ProductName,
                    p.Price,
                    p.CategoryID,
                    c.CategoryName,
                    (SELECT TOP 1 i.ImageURL
                     FROM dbo.tblProductImages i
                     WHERE i.ProductID = p.ProductID
                     ORDER BY ISNULL(i.DefaultImage, 0) DESC, i.ImageID) AS ImageURL
                FROM dbo.tblProduct p
                INNER JOIN dbo.tblCategory c ON c.CategoryID = p.CategoryID
                WHERE p.ProductID = @ProductID;",
                IntParam("@ProductID", productId));
        }

        public DataTable GetOptionGroups(int productId)
        {
            return Fill(@"
                SELECT OptionGroupID, OptionName, IsRequired, DisplayOrder
                FROM dbo.tblProductOptionGroups
                WHERE ProductID = @ProductID
                  AND IsActive = 1
                ORDER BY DisplayOrder, OptionGroupID;",
                IntParam("@ProductID", productId));
        }

        public DataTable GetOptionValues(int productId)
        {
            return Fill(@"
                SELECT ov.OptionValueID, ov.OptionGroupID, ov.ValueName, ov.DisplayOrder
                FROM dbo.tblProductOptionValues ov
                INNER JOIN dbo.tblProductOptionGroups g
                        ON g.OptionGroupID = ov.OptionGroupID
                WHERE g.ProductID = @ProductID
                  AND g.IsActive = 1
                  AND ov.IsActive = 1
                ORDER BY ov.DisplayOrder, ov.OptionValueID;",
                IntParam("@ProductID", productId));
        }

        public DataTable GetVariants(int productId)
        {
            return Fill(@"
                SELECT
                    v.VariantID,
                    v.SKU,
                    v.PriceOverride,
                    v.Quantity,
                    v.IsActive,
                    STUFF((
                        SELECT ' / ' + ov.ValueName
                        FROM dbo.tblProductVariantOptions vo
                        INNER JOIN dbo.tblProductOptionValues ov
                                ON ov.OptionValueID = vo.OptionValueID
                        INNER JOIN dbo.tblProductOptionGroups g
                                ON g.OptionGroupID = vo.OptionGroupID
                        WHERE vo.VariantID = v.VariantID
                        ORDER BY g.DisplayOrder, g.OptionGroupID
                        FOR XML PATH(''), TYPE
                    ).value('.', 'NVARCHAR(MAX)'), 1, 3, '') AS Description
                FROM dbo.tblProductVariants v
                WHERE v.ProductID = @ProductID
                ORDER BY v.VariantID;",
                IntParam("@ProductID", productId));
        }

        // =====================================================
        // Options (groups and values)
        // =====================================================

        /// <summary>Returns the new group id, or 0 when nothing was added.</summary>
        public int AddGroup(int productId, string name, out string message)
        {
            message = "";
            name = (name ?? "").Trim();

            if (name.Length == 0)
            {
                message = "Enter the option name (for example: Size).";
                return 0;
            }

            if (name.Length > MaxNameLength)
            {
                message = "The option name is too long (maximum " + MaxNameLength + " characters).";
                return 0;
            }

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                if (HasVariants(con, null, productId))
                {
                    message = "This product already has variants. Delete its variants before adding a new option.";
                    return 0;
                }

                int duplicates = Count(con, null,
                    @"SELECT COUNT(*) FROM dbo.tblProductOptionGroups
                      WHERE ProductID = @P AND IsActive = 1 AND OptionName = @N",
                    IntParam("@P", productId), TextParam("@N", name, MaxNameLength));

                if (duplicates > 0)
                {
                    message = "An option named \"" + name + "\" already exists.";
                    return 0;
                }

                int id = InsertAndGetId(con, null, @"
                    INSERT INTO dbo.tblProductOptionGroups
                        (ProductID, OptionName, IsRequired, DisplayOrder, IsActive)
                    VALUES
                        (@P, @N, 1,
                         (SELECT ISNULL(MAX(DisplayOrder), 0) + 1
                          FROM dbo.tblProductOptionGroups WHERE ProductID = @P),
                         1);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    IntParam("@P", productId), TextParam("@N", name, MaxNameLength));

                message = "Option \"" + name + "\" added. Now add its values.";
                return id;
            }
        }

        public bool DeleteGroup(int productId, int groupId, out string message)
        {
            message = "";

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                if (!GroupBelongsToProduct(con, null, productId, groupId))
                {
                    message = "Option not found.";
                    return false;
                }

                if (HasVariants(con, null, productId))
                {
                    message = "This product has variants. Delete its variants before deleting an option.";
                    return false;
                }

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        Execute(con, tx,
                            "DELETE FROM dbo.tblProductOptionValues WHERE OptionGroupID = @G",
                            IntParam("@G", groupId));

                        Execute(con, tx,
                            "DELETE FROM dbo.tblProductOptionGroups WHERE OptionGroupID = @G AND ProductID = @P",
                            IntParam("@G", groupId), IntParam("@P", productId));

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            message = "Option deleted.";
            return true;
        }

        public bool AddValue(int productId, int groupId, string valueName, out string message)
        {
            message = "";
            valueName = (valueName ?? "").Trim();

            if (valueName.Length == 0)
            {
                message = "Enter a value first (for example: 50ml).";
                return false;
            }

            if (valueName.Length > MaxNameLength)
            {
                message = "The value is too long (maximum " + MaxNameLength + " characters).";
                return false;
            }

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                if (!GroupBelongsToProduct(con, null, productId, groupId))
                {
                    message = "Option not found.";
                    return false;
                }

                int duplicates = Count(con, null,
                    @"SELECT COUNT(*) FROM dbo.tblProductOptionValues
                      WHERE OptionGroupID = @G AND IsActive = 1 AND ValueName = @V",
                    IntParam("@G", groupId), TextParam("@V", valueName, MaxNameLength));

                if (duplicates > 0)
                {
                    message = "The value \"" + valueName + "\" already exists in this option.";
                    return false;
                }

                Execute(con, null, @"
                    INSERT INTO dbo.tblProductOptionValues
                        (OptionGroupID, ValueName, DisplayOrder, IsActive)
                    VALUES
                        (@G, @V,
                         (SELECT ISNULL(MAX(DisplayOrder), 0) + 1
                          FROM dbo.tblProductOptionValues WHERE OptionGroupID = @G),
                         1);",
                    IntParam("@G", groupId), TextParam("@V", valueName, MaxNameLength));
            }

            message = "Value \"" + valueName + "\" added.";
            return true;
        }

        public bool DeleteValue(int productId, int valueId, out string message)
        {
            message = "";

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                int owned = Count(con, null,
                    @"SELECT COUNT(*)
                      FROM dbo.tblProductOptionValues ov
                      INNER JOIN dbo.tblProductOptionGroups g
                              ON g.OptionGroupID = ov.OptionGroupID
                      WHERE ov.OptionValueID = @V AND g.ProductID = @P",
                    IntParam("@V", valueId), IntParam("@P", productId));

                if (owned == 0)
                {
                    message = "Value not found.";
                    return false;
                }

                int used = Count(con, null,
                    "SELECT COUNT(*) FROM dbo.tblProductVariantOptions WHERE OptionValueID = @V",
                    IntParam("@V", valueId));

                if (used > 0)
                {
                    message = "This value is used by existing variants. Delete those variants first.";
                    return false;
                }

                Execute(con, null,
                    "DELETE FROM dbo.tblProductOptionValues WHERE OptionValueID = @V",
                    IntParam("@V", valueId));
            }

            message = "Value deleted.";
            return true;
        }

        /// <summary>
        /// Copies the options defined for the product's category into the product.
        /// Only works while the product has no options.
        /// </summary>
        public int LoadTemplate(int productId, int categoryId, out string message)
        {
            message = "";

            DataTable templates;
            DataTable templateValues;

            try
            {
                templates = Fill(@"
                    SELECT TemplateID, OptionName, DisplayOrder, IsRequired
                    FROM dbo.tblCategoryOptionTemplates
                    WHERE CategoryID = @C
                    ORDER BY DisplayOrder, TemplateID;",
                    IntParam("@C", categoryId));

                templateValues = Fill(@"
                    SELECT v.TemplateID, v.ValueName, v.DisplayOrder
                    FROM dbo.tblCategoryOptionTemplateValues v
                    INNER JOIN dbo.tblCategoryOptionTemplates t
                            ON t.TemplateID = v.TemplateID
                    WHERE t.CategoryID = @C
                    ORDER BY v.DisplayOrder, v.TemplateValueID;",
                    IntParam("@C", categoryId));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 208) // invalid object name
                {
                    message = "The template tables do not exist. Run 01_VariantTemplates.sql first.";
                    return 0;
                }

                throw;
            }

            if (templates.Rows.Count == 0)
            {
                message = "No option template is defined for this category. Add the options manually.";
                return 0;
            }

            int created = 0;

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                int existing = Count(con, null,
                    "SELECT COUNT(*) FROM dbo.tblProductOptionGroups WHERE ProductID = @P AND IsActive = 1",
                    IntParam("@P", productId));

                if (existing > 0)
                {
                    message = "This product already has options.";
                    return 0;
                }

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow t in templates.Rows)
                        {
                            int groupId = InsertAndGetId(con, tx, @"
                                INSERT INTO dbo.tblProductOptionGroups
                                    (ProductID, OptionName, IsRequired, DisplayOrder, IsActive)
                                VALUES (@P, @N, @R, @D, 1);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                                IntParam("@P", productId),
                                TextParam("@N", Convert.ToString(t["OptionName"]), MaxNameLength),
                                BitParam("@R", Convert.ToBoolean(t["IsRequired"])),
                                IntParam("@D", Convert.ToInt32(t["DisplayOrder"])));

                            created++;

                            int templateId = Convert.ToInt32(t["TemplateID"]);

                            foreach (DataRow v in templateValues.Select(
                                "TemplateID = " + templateId, "DisplayOrder"))
                            {
                                Execute(con, tx, @"
                                    INSERT INTO dbo.tblProductOptionValues
                                        (OptionGroupID, ValueName, DisplayOrder, IsActive)
                                    VALUES (@G, @V, @D, 1);",
                                    IntParam("@G", groupId),
                                    TextParam("@V", Convert.ToString(v["ValueName"]), MaxNameLength),
                                    IntParam("@D", Convert.ToInt32(v["DisplayOrder"])));
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            message = created + " option(s) loaded from the category template.";
            return created;
        }

        // =====================================================
        // Variants
        // =====================================================

        private static string Signature(IEnumerable<KeyValuePair<int, int>> pairs)
        {
            return string.Join("|",
                pairs.OrderBy(p => p.Key).Select(p => p.Key + ":" + p.Value));
        }

        // One signature per existing variant, like "5:11|6:14" (group:value)
        private static HashSet<string> LoadExistingSignatures(
            SqlConnection con, SqlTransaction tx, int productId)
        {
            Dictionary<int, List<KeyValuePair<int, int>>> map =
                new Dictionary<int, List<KeyValuePair<int, int>>>();

            using (SqlCommand cmd = new SqlCommand(@"
                SELECT VariantID, OptionGroupID, OptionValueID
                FROM dbo.tblProductVariantOptions
                WHERE ProductID = @P", con, tx))
            {
                cmd.Parameters.Add(IntParam("@P", productId));

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        int variantId = Convert.ToInt32(rd[0]);
                        List<KeyValuePair<int, int>> list;

                        if (!map.TryGetValue(variantId, out list))
                        {
                            list = new List<KeyValuePair<int, int>>();
                            map[variantId] = list;
                        }

                        list.Add(new KeyValuePair<int, int>(
                            Convert.ToInt32(rd[1]), Convert.ToInt32(rd[2])));
                    }
                }
            }

            HashSet<string> result = new HashSet<string>();

            foreach (List<KeyValuePair<int, int>> list in map.Values)
            {
                result.Add(Signature(list));
            }

            return result;
        }

        // Returns an error message, or null when the selection is valid.
        private static string ValidateSelection(DataTable groups, DataTable values,
            Dictionary<int, int> selection)
        {
            if (groups.Rows.Count == 0)
                return "Add at least one option first.";

            if (selection == null || selection.Count != groups.Rows.Count)
                return "Please select a value for every option.";

            foreach (DataRow g in groups.Rows)
            {
                int groupId = Convert.ToInt32(g["OptionGroupID"]);
                int valueId;

                if (!selection.TryGetValue(groupId, out valueId))
                    return "Please select a value for every option.";

                DataRow[] match = values.Select(
                    "OptionValueID = " + valueId + " AND OptionGroupID = " + groupId);

                if (match.Length == 0)
                    return "One of the selected values is not valid.";
            }

            return null;
        }

        private static string CleanForSku(string text)
        {
            string cleaned = new string(
                (text ?? "").ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());

            return cleaned.Length == 0 ? "X" : cleaned;
        }

        // Example: P2002-50ML-EDP
        private static string BuildSku(int productId, DataTable groups, DataTable values,
            Dictionary<int, int> selection)
        {
            StringBuilder sb = new StringBuilder("P" + productId);

            foreach (DataRow g in groups.Rows)
            {
                int groupId = Convert.ToInt32(g["OptionGroupID"]);
                DataRow[] match = values.Select("OptionValueID = " + selection[groupId]);

                string name = match.Length > 0
                    ? Convert.ToString(match[0]["ValueName"])
                    : "";

                sb.Append('-').Append(CleanForSku(name));
            }

            string sku = sb.ToString();

            return sku.Length > MaxSkuLength ? sku.Substring(0, MaxSkuLength) : sku;
        }

        // Adds -2, -3 ... when the generated SKU is already taken
        private static string UniqueSku(SqlConnection con, SqlTransaction tx, string baseSku)
        {
            string sku = baseSku;
            int n = 2;

            while (SkuExists(con, tx, sku, 0))
            {
                string suffix = "-" + n;
                int keep = Math.Min(baseSku.Length, MaxSkuLength - suffix.Length);
                sku = baseSku.Substring(0, keep) + suffix;
                n++;
            }

            return sku;
        }

        private static int InsertVariant(SqlConnection con, SqlTransaction tx, int productId,
            string sku, decimal? price, int quantity, bool isActive,
            Dictionary<int, int> selection)
        {
            int variantId = InsertAndGetId(con, tx, @"
                INSERT INTO dbo.tblProductVariants
                    (ProductID, SKU, PriceOverride, Quantity, IsActive, CreateDate)
                VALUES
                    (@P, @S, @Pr, @Q, @A, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                IntParam("@P", productId),
                TextParam("@S", sku, MaxSkuLength),
                MoneyParam("@Pr", price),
                IntParam("@Q", quantity),
                BitParam("@A", isActive));

            foreach (KeyValuePair<int, int> pair in selection)
            {
                Execute(con, tx, @"
                    INSERT INTO dbo.tblProductVariantOptions
                        (ProductID, VariantID, OptionGroupID, OptionValueID)
                    VALUES (@P, @V, @G, @O);",
                    IntParam("@P", productId),
                    IntParam("@V", variantId),
                    IntParam("@G", pair.Key),
                    IntParam("@O", pair.Value));
            }

            return variantId;
        }

        /// <summary>selection = OptionGroupID -> OptionValueID</summary>
        public bool AddVariant(int productId, Dictionary<int, int> selection, string sku,
            decimal? price, int quantity, bool isActive, out string message)
        {
            message = "";
            sku = (sku ?? "").Trim();

            if (sku.Length > MaxSkuLength)
            {
                message = "The SKU is too long (maximum " + MaxSkuLength + " characters).";
                return false;
            }

            if (quantity < 0 || (price.HasValue && price.Value < 0))
            {
                message = "Price and quantity cannot be negative.";
                return false;
            }

            DataTable groups = GetOptionGroups(productId);
            DataTable values = GetOptionValues(productId);

            string error = ValidateSelection(groups, values, selection);

            if (error != null)
            {
                message = error;
                return false;
            }

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        HashSet<string> existing = LoadExistingSignatures(con, tx, productId);

                        if (existing.Contains(Signature(selection)))
                        {
                            tx.Rollback();
                            message = "This combination already exists.";
                            return false;
                        }

                        if (sku.Length == 0)
                        {
                            sku = UniqueSku(con, tx, BuildSku(productId, groups, values, selection));
                        }
                        else if (SkuExists(con, tx, sku, 0))
                        {
                            tx.Rollback();
                            message = "The SKU \"" + sku + "\" is already used by another variant.";
                            return false;
                        }

                        InsertVariant(con, tx, productId, sku, price, quantity, isActive, selection);

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            message = "Variant added.";
            return true;
        }

        /// <summary>Creates every missing combination of the product's options.</summary>
        public int GenerateCombinations(int productId, decimal? price, int quantity,
            out string message)
        {
            message = "";

            if (quantity < 0 || (price.HasValue && price.Value < 0))
            {
                message = "Price and quantity cannot be negative.";
                return 0;
            }

            DataTable groups = GetOptionGroups(productId);
            DataTable values = GetOptionValues(productId);

            if (groups.Rows.Count == 0)
            {
                message = "Add at least one option first.";
                return 0;
            }

            List<Dictionary<int, int>> combos = new List<Dictionary<int, int>>();
            combos.Add(new Dictionary<int, int>());

            foreach (DataRow g in groups.Rows)
            {
                int groupId = Convert.ToInt32(g["OptionGroupID"]);

                DataRow[] groupValues = values.Select(
                    "OptionGroupID = " + groupId, "DisplayOrder, OptionValueID");

                if (groupValues.Length == 0)
                {
                    message = "The option \"" + Convert.ToString(g["OptionName"]) + "\" has no values.";
                    return 0;
                }

                if ((long)combos.Count * groupValues.Length > MaxCombinations)
                {
                    message = "Too many combinations (maximum " + MaxCombinations + ").";
                    return 0;
                }

                List<Dictionary<int, int>> next = new List<Dictionary<int, int>>();

                foreach (Dictionary<int, int> combo in combos)
                {
                    foreach (DataRow v in groupValues)
                    {
                        Dictionary<int, int> copy = new Dictionary<int, int>(combo);
                        copy[groupId] = Convert.ToInt32(v["OptionValueID"]);
                        next.Add(copy);
                    }
                }

                combos = next;
            }

            int created = 0;

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        HashSet<string> existing = LoadExistingSignatures(con, tx, productId);

                        foreach (Dictionary<int, int> combo in combos)
                        {
                            string signature = Signature(combo);

                            if (existing.Contains(signature))
                                continue;

                            string sku = UniqueSku(con, tx,
                                BuildSku(productId, groups, values, combo));

                            InsertVariant(con, tx, productId, sku, price, quantity, true, combo);

                            existing.Add(signature);
                            created++;
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            message = created == 0
                ? "All combinations already exist."
                : created + " variant(s) created.";

            return created;
        }

        public bool UpdateVariant(int productId, int variantId, string sku, decimal? price,
            int quantity, bool isActive, out string message)
        {
            message = "";
            sku = (sku ?? "").Trim();

            if (sku.Length == 0)
            {
                message = "The SKU cannot be empty.";
                return false;
            }

            if (sku.Length > MaxSkuLength)
            {
                message = "The SKU is too long (maximum " + MaxSkuLength + " characters).";
                return false;
            }

            if (quantity < 0 || (price.HasValue && price.Value < 0))
            {
                message = "Price and quantity cannot be negative.";
                return false;
            }

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                if (SkuExists(con, null, sku, variantId))
                {
                    message = "The SKU \"" + sku + "\" is already used by another variant.";
                    return false;
                }

                int rows = Execute(con, null, @"
                    UPDATE dbo.tblProductVariants
                    SET SKU = @S,
                        PriceOverride = @Pr,
                        Quantity = @Q,
                        IsActive = @A
                    WHERE VariantID = @V AND ProductID = @P;",
                    TextParam("@S", sku, MaxSkuLength),
                    MoneyParam("@Pr", price),
                    IntParam("@Q", quantity),
                    BitParam("@A", isActive),
                    IntParam("@V", variantId),
                    IntParam("@P", productId));

                if (rows == 0)
                {
                    message = "Variant not found.";
                    return false;
                }
            }

            message = "Variant updated.";
            return true;
        }

        /// <summary>
        /// Deletes the variant. If cart or order rows still reference it
        /// (foreign key error 547) the variant is deactivated instead.
        /// </summary>
        public bool DeleteVariant(int productId, int variantId, out string message)
        {
            message = "";

            using (SqlConnection con = NewConnection())
            {
                con.Open();

                int owned = Count(con, null,
                    "SELECT COUNT(*) FROM dbo.tblProductVariants WHERE VariantID = @V AND ProductID = @P",
                    IntParam("@V", variantId), IntParam("@P", productId));

                if (owned == 0)
                {
                    message = "Variant not found.";
                    return false;
                }

                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        Execute(con, tx,
                            "DELETE FROM dbo.tblProductVariantOptions WHERE VariantID = @V AND ProductID = @P",
                            IntParam("@V", variantId), IntParam("@P", productId));

                        Execute(con, tx,
                            "DELETE FROM dbo.tblProductVariants WHERE VariantID = @V AND ProductID = @P",
                            IntParam("@V", variantId), IntParam("@P", productId));

                        tx.Commit();

                        message = "Variant deleted.";
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        tx.Rollback();

                        if (ex.Number != 547) // not a foreign key violation
                            throw;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                // The variant is referenced by carts or orders: keep it but hide it.
                Execute(con, null,
                    "UPDATE dbo.tblProductVariants SET IsActive = 0 WHERE VariantID = @V AND ProductID = @P",
                    IntParam("@V", variantId), IntParam("@P", productId));

                message = "This variant is used by carts or orders, so it was deactivated instead of deleted.";
                return true;
            }
        }
    }
}
