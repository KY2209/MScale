using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace SGS.Models
{
    public class Scale_Offline
    {
    
       
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        
        #region declare objects
        public int id { get; set; }
        public int customerId { get; set; }
        public string customerName { get; set; }
        public string customerAddress { get; set; }
        public string customerPhone { get; set; }
        public int productId { get; set; }
        public string productName { get; set; }
        public float productNumber { get; set; }
        public float productPrice { get; set; }
        public float productMoney { get; set; }
        public string driverName { get; set; }
        public string vehicle { get; set; }
        public DateTime? timeIn { get; set; }
        public float weightIn { get; set; }
        public DateTime? timeOut { get; set; }
        public float weightOut { get; set; }
        public float proportion { get; set; }
        public float exchange { get; set; }
        public string note { get; set; }
        public int typeId { get; set; }
        public string topSeal { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
        public float totalMoney { get; set; }
        public float moneyPayment { get; set; }
        public float moneyDiscount { get; set; }
        public float moneyDebt { get; set; }
        public string statusPayment { get; set; }
        public float weightImpurity { get; set; }
        public int WeightImpurityPercent { get; set; }
        #endregion


        #region method getScale
        public DataTable getScale_bak(int TypeId, string SearchKey, DateTime FromDay, DateTime Today, int CustomerId, string Vehicle, int StatusScale)
        {
            string SQL_TypeId = "", SQL_SEARCHKEY = "", SQL_CustomerId = "", SQL_Vehicle = "";

            if (TypeId >= 0)
            {
                SQL_TypeId = " AND TypeId = @TypeId ";
            }

            if (SearchKey.Trim() != "")
            {
                SQL_SEARCHKEY = " AND (CustomerName LIKE N'%'+@SearchKey+'%' OR ProductName LIKE N'%'+@SearchKey+'%' OR Note LIKE N'%'+@SearchKey+'%')";
            }

            if (CustomerId > 0)
            {
                SQL_CustomerId = " AND CustomerId = @CustomerId ";
            }

            if (Vehicle.Trim() != "")
            {
                SQL_Vehicle = " AND Vehicle = @Vehicle ";
            }
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT *, (WeightIn - WeightOut) as ProductNumberKg FROM tblScale WHERE IsActive = 1 AND CreateDay BETWEEN @objDate1 AND @objDate2 "+ SQL_TypeId + SQL_CustomerId + SQL_SEARCHKEY + SQL_Vehicle + " ORDER BY CreateDay DESC";
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = TypeId;
                Cmd.Parameters.Add("objDate1", SqlDbType.DateTime).Value = FromDay;
                Cmd.Parameters.Add("objDate2", SqlDbType.DateTime).Value = Today;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = CustomerId;
                Cmd.Parameters.Add("SearchKey", SqlDbType.NVarChar).Value = SearchKey;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = Vehicle;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        public DataTable getScale(int TypeId, string SearchKey, DateTime FromDay, DateTime Today, int CustomerId, string Vehicle, int StatusScale)
        {
            string SQL_TypeId = "", SQL_SEARCHKEY = "", SQL_CustomerId = "", SQL_Vehicle = "", SQL_WeightCondition = "", SQLMain = "";

            if (TypeId >= 0)
            {
                SQL_TypeId = " AND TypeId = @TypeId ";
            }

            if (SearchKey.Trim() != "")
            {
                SQL_SEARCHKEY = " AND (CustomerName LIKE N'%'+@SearchKey+'%' OR ProductName LIKE N'%'+@SearchKey+'%' OR Vehicle LIKE N'%'+@SearchKey+'%')";
            }

            if (CustomerId > 0)
            {
                SQL_CustomerId = " AND CustomerId = @CustomerId ";
            }

            if (Vehicle.Trim() != "")
            {
                SQL_Vehicle = " AND Vehicle = @Vehicle ";
            }

            // --- LỌC DỰA TRÊN WEIGHTIN VÀ WEIGHTOUT THAY CHO CỘT StatusScale ---
            if (StatusScale == 1)
            {
                // Cân lần 1: Một trong hai bằng 0
                SQL_WeightCondition = " AND (WeightIn = 0 OR WeightOut = 0) ";
            }
            else if (StatusScale == 2)
            {
                // Cân lần 2: Cả hai đều lớn hơn 0
                SQL_WeightCondition = " AND (WeightIn > 0 AND WeightOut > 0) ";
            }
            // Nếu StatusScale = -1 thì SQL_WeightCondition để trống (không lọc)

            SQLMain = @"SELECT 
                        s.*, 
                        ABS(ISNULL(s.WeightIn, 0) - ISNULL(s.WeightOut, 0)) AS ProductNumberKg,
                        CASE
                            WHEN ProductNumber = Exchange THEN 0
                            ELSE Exchange
                            END AS Exchange1,
                        CASE 
                            WHEN ISNULL(s.WeightOut, 0) = 0 THEN ISNULL(s.WeightIn, 0)
                            WHEN ISNULL(s.WeightIn, 0) > 0 AND ISNULL(s.WeightOut, 0) > 0 THEN 
                                CASE 
                                    WHEN ISNULL(s.TypeId, 1) = 0 THEN 
                                        CASE WHEN s.WeightIn > s.WeightOut THEN s.WeightIn ELSE s.WeightOut END -- Nhập hàng: KL1 = số lớn
                                    ELSE 
                                        CASE WHEN s.WeightIn < s.WeightOut THEN s.WeightIn ELSE s.WeightOut END -- Xuất hàng: KL1 = số nhỏ
                                END
                            ELSE ISNULL(s.WeightIn, 0)
                        END AS KL1,
                        CASE 
                            WHEN ISNULL(s.WeightOut, 0) = 0 THEN 0
                            WHEN ISNULL(s.WeightIn, 0) > 0 AND ISNULL(s.WeightOut, 0) > 0 THEN 
                                CASE 
                                    WHEN ISNULL(s.TypeId, 1) = 0 THEN 
                                        CASE WHEN s.WeightIn < s.WeightOut THEN s.WeightIn ELSE s.WeightOut END -- Nhập hàng: KL2 = số nhỏ
                                    ELSE 
                                        CASE WHEN s.WeightIn > s.WeightOut THEN s.WeightIn ELSE s.WeightOut END -- Xuất hàng: KL2 = số lớn
                                END
                            ELSE ISNULL(s.WeightOut, 0)
                        END AS KL2
                    FROM [SGSOFFLINE2026].[dbo].[tblScale] s
                    WHERE s.IsActive = 1 ";

            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();

                //Cmd.CommandText = " SELECT *, ABS(WeightIn - WeightOut) AS ProductNumberKg, " +
                //                  " CASE " +
                //                  " WHEN ProductNumber = Exchange THEN 0" +
                //                  " ELSE Exchange" +
                //                  " END AS Exchange1 " +
                //                  " FROM tblScale WHERE IsActive = 1 AND CreateDay BETWEEN @objDate1 AND @objDate2 "
                //                  + SQL_TypeId + SQL_CustomerId + SQL_SEARCHKEY + SQL_Vehicle + SQL_WeightCondition + " ORDER BY CreateDay DESC";

                Cmd.CommandText = SQLMain + " AND CreateDay BETWEEN @objDate1 AND @objDate2 "
                                 + SQL_TypeId + SQL_CustomerId + SQL_SEARCHKEY + SQL_Vehicle + SQL_WeightCondition + " ORDER BY CreateDay DESC";

                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = TypeId;
                Cmd.Parameters.Add("objDate1", SqlDbType.DateTime).Value = FromDay;
                Cmd.Parameters.Add("objDate2", SqlDbType.DateTime).Value = Today;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = CustomerId;
                Cmd.Parameters.Add("SearchKey", SqlDbType.NVarChar).Value = SearchKey;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = Vehicle;

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        #endregion

        #region method getScaleSync
        public DataTable getScaleSync(int TypeId, string SearchKey, DateTime FromDay, DateTime Today, int CustomerId, string Vehicle, int StatusScale)
        {
            string SQL_TypeId = "", SQL_SEARCHKEY = "", SQL_CustomerId = "", SQL_Vehicle = "";

            if (TypeId >= 0)
            {
                SQL_TypeId = " AND TypeId = @TypeId ";
            }

            if (SearchKey.Trim() != "")
            {
                SQL_SEARCHKEY = " AND (CustomerName LIKE N'%'+@SearchKey+'%' OR ProductName LIKE N'%'+@SearchKey+'%' OR Note LIKE N'%'+@SearchKey+'%')";
            }

            if (CustomerId > 0)
            {
                SQL_CustomerId = " AND CustomerId = @CustomerId ";
            }

            if (Vehicle.Trim() != "")
            {
                SQL_Vehicle = " AND Vehicle = @Vehicle ";
            }
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblScale WHERE IsActive = 1   AND CreateDay BETWEEN @objDate1 AND @objDate2 " + SQL_TypeId + SQL_CustomerId + SQL_SEARCHKEY + SQL_Vehicle + " ORDER BY CreateDay DESC";
               // Cmd.CommandText = "SELECT * FROM tblScale WHERE IsActive = 1 AND ISNULL(SyncStatus, 0) != 2 AND CreateDay BETWEEN @objDate1 AND @objDate2 " + SQL_TypeId + SQL_CustomerId + SQL_SEARCHKEY + SQL_Vehicle + " ORDER BY CreateDay DESC";
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = TypeId;
                Cmd.Parameters.Add("objDate1", SqlDbType.DateTime).Value = FromDay;
                Cmd.Parameters.Add("objDate2", SqlDbType.DateTime).Value = Today;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = CustomerId;
                Cmd.Parameters.Add("SearchKey", SqlDbType.NVarChar).Value = SearchKey;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = Vehicle;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        #endregion

        #region method Create
        public int Create(ref string statusCode)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "usp_addScale";
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters["Id"].Direction = ParameterDirection.InputOutput;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = this.customerId;
                Cmd.Parameters.Add("CustomerName", SqlDbType.NVarChar).Value = this.customerName;
                Cmd.Parameters.Add("CustomerAddress", SqlDbType.NVarChar).Value = this.customerAddress;
                Cmd.Parameters.Add("CustomerPhone", SqlDbType.NVarChar).Value = this.customerPhone;
                Cmd.Parameters.Add("ProductId", SqlDbType.Int).Value = this.productId;
                Cmd.Parameters.Add("ProductName", SqlDbType.NVarChar).Value = this.productName;

                Cmd.Parameters.Add("ProductNumber", SqlDbType.Float).Value = this.productNumber;
                Cmd.Parameters.Add("ProductPrice", SqlDbType.Float).Value = this.productPrice;
                Cmd.Parameters.Add("ProductMoney", SqlDbType.Float).Value = this.productMoney;

                Cmd.Parameters.Add("DriverName", SqlDbType.NVarChar).Value = this.driverName;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = this.vehicle;

                if (this.timeIn != null)
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = this.timeIn;
                }
                else
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightIn", SqlDbType.Float).Value = this.weightIn;

                if (this.timeOut != null)
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = this.timeOut;
                }
                else
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightOut", SqlDbType.Float).Value = this.weightOut;

                Cmd.Parameters.Add("Proportion", SqlDbType.Float).Value = this.proportion;
                Cmd.Parameters.Add("Exchange", SqlDbType.Float).Value = this.exchange;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = this.typeId;
                
                Cmd.Parameters.Add("TopSeal", SqlDbType.NVarChar).Value = this.topSeal;
                Cmd.Parameters.Add("TotalMoney", SqlDbType.Float).Value = this.totalMoney;
                Cmd.Parameters.Add("MoneyPayment", SqlDbType.Float).Value = this.moneyPayment;
                Cmd.Parameters.Add("MoneyDiscount", SqlDbType.Float).Value = this.moneyDiscount;
                Cmd.Parameters.Add("MoneyDebt", SqlDbType.Float).Value = this.moneyDebt;
                Cmd.Parameters.Add("WeightImpurity", SqlDbType.Float).Value = this.weightImpurity;

                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;

                Cmd.ExecuteNonQuery();
                tmpValue = (int)Cmd.Parameters["Id"].Value;

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
        }
        #endregion

        #region method Update
        public int Update(ref string statusCode)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = @"UPDATE tblScale SET 
            CustomerId = @CustomerId,
            CustomerName = @CustomerName,
            CustomerAddress = @CustomerAddress,
            CustomerPhone = @CustomerPhone,
            ProductId = @ProductId,
            ProductName = @ProductName,
            ProductNumber = @ProductNumber,
            ProductPrice = @ProductPrice,
            ProductMoney = @ProductMoney,
            DriverName = @DriverName,
            Vehicle = @Vehicle,
            TimeIn = @TimeIn,
            WeightIn = @WeightIn,
            TimeOut = @TimeOut,
            WeightOut = @WeightOut,
            Proportion = @Proportion,
            Exchange = @Exchange,
            Note = @Note,
            TypeId = @TypeId,
            TopSeal = @TopSeal,
            TotalMoney = @TotalMoney,
            MoneyPayment = @MoneyPayment,
            MoneyDiscount = @MoneyDiscount,
            MoneyDebt = @MoneyDebt,
            WeightImpurity = @WeightImpurity,
            WeightImpurityPercent = @WeightImpurityPercent,
            CreateBy = @CreateBy,
            UpdateDay = getdate(),
            UpdateBy = @UpdateBy
            WHERE Id = @Id";

                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = this.customerId;
                Cmd.Parameters.Add("CustomerName", SqlDbType.NVarChar).Value = this.customerName;
                Cmd.Parameters.Add("CustomerAddress", SqlDbType.NVarChar).Value = this.customerAddress;
                Cmd.Parameters.Add("CustomerPhone", SqlDbType.NVarChar).Value = this.customerPhone;
                Cmd.Parameters.Add("ProductId", SqlDbType.Int).Value = this.productId;
                Cmd.Parameters.Add("ProductName", SqlDbType.NVarChar).Value = this.productName;

                Cmd.Parameters.Add("ProductNumber", SqlDbType.Float).Value = this.productNumber;
                Cmd.Parameters.Add("ProductPrice", SqlDbType.Float).Value = this.productPrice;
                Cmd.Parameters.Add("ProductMoney", SqlDbType.Float).Value = this.productMoney;

                Cmd.Parameters.Add("DriverName", SqlDbType.NVarChar).Value = this.driverName;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = this.vehicle;

                if (this.timeIn != null)
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = this.timeIn;
                }
                else
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightIn", SqlDbType.Float).Value = this.weightIn;

                if (this.timeOut != null)
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = this.timeOut;
                }
                else
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightOut", SqlDbType.Float).Value = this.weightOut;

                Cmd.Parameters.Add("Proportion", SqlDbType.Float).Value = this.proportion;
                Cmd.Parameters.Add("Exchange", SqlDbType.Float).Value = this.exchange;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = this.typeId;

                Cmd.Parameters.Add("TopSeal", SqlDbType.NVarChar).Value = this.topSeal;
                Cmd.Parameters.Add("TotalMoney", SqlDbType.Float).Value = this.totalMoney;
                Cmd.Parameters.Add("MoneyPayment", SqlDbType.Float).Value = this.moneyPayment;
                Cmd.Parameters.Add("MoneyDiscount", SqlDbType.Float).Value = this.moneyDiscount;
                Cmd.Parameters.Add("MoneyDebt", SqlDbType.Float).Value = this.moneyDebt;
                Cmd.Parameters.Add("WeightImpurity", SqlDbType.Float).Value = this.weightImpurity;
                Cmd.Parameters.Add("WeightImpurityPercent", SqlDbType.Int).Value = this.WeightImpurityPercent;

                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;

                tmpValue = Cmd.ExecuteNonQuery();

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
            
        }
        public int Update_BAK(ref string statusCode)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "UPDATE tblScale SET ProductNumber = @ProductNumber, WeightOut = @WeightOut, TimeOut = @TimeOut, ProductPrice = @ProductPrice, ProductMoney = @ProductMoney, Proportion = @Proportion, Exchange = @Exchange, Note = @Note, TopSeal = @TopSeal, TotalMoney = @TotalMoney, MoneyPayment = @MoneyPayment, MoneyDiscount = @MoneyDiscount, MoneyDebt = @MoneyDebt, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = this.customerId;
                Cmd.Parameters.Add("CustomerName", SqlDbType.NVarChar).Value = this.customerName;
                Cmd.Parameters.Add("CustomerAddress", SqlDbType.NVarChar).Value = this.customerAddress;
                Cmd.Parameters.Add("CustomerPhone", SqlDbType.NVarChar).Value = this.customerPhone;
                Cmd.Parameters.Add("ProductId", SqlDbType.Int).Value = this.productId;
                Cmd.Parameters.Add("ProductName", SqlDbType.NVarChar).Value = this.productName;

                Cmd.Parameters.Add("ProductNumber", SqlDbType.Float).Value = this.productNumber;
                Cmd.Parameters.Add("ProductPrice", SqlDbType.Float).Value = this.productPrice;
                Cmd.Parameters.Add("ProductMoney", SqlDbType.Float).Value = this.productMoney;

                Cmd.Parameters.Add("DriverName", SqlDbType.NVarChar).Value = this.driverName;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = this.vehicle;

                if (this.timeIn != null)
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = this.timeIn;
                }
                else
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightIn", SqlDbType.Float).Value = this.weightIn;

                if (this.timeOut != null)
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = this.timeOut;
                }
                else
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightOut", SqlDbType.Float).Value = this.weightOut;

                Cmd.Parameters.Add("Proportion", SqlDbType.Float).Value = this.proportion;
                Cmd.Parameters.Add("Exchange", SqlDbType.Float).Value = this.exchange;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = this.typeId;

                Cmd.Parameters.Add("TopSeal", SqlDbType.NVarChar).Value = this.topSeal;
                Cmd.Parameters.Add("TotalMoney", SqlDbType.Float).Value = this.totalMoney;
                Cmd.Parameters.Add("MoneyPayment", SqlDbType.Float).Value = this.moneyPayment;
                Cmd.Parameters.Add("MoneyDiscount", SqlDbType.Float).Value = this.moneyDiscount;
                Cmd.Parameters.Add("MoneyDebt", SqlDbType.Float).Value = this.moneyDebt;
                Cmd.Parameters.Add("WeightImpurity", SqlDbType.Float).Value = this.weightImpurity;

                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;

                tmpValue = Cmd.ExecuteNonQuery();

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
        }
        #endregion

        #region method Delete
        public int Delete(ref string statusCode)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "UPDATE tblScale SET IsActive = 0, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;

                tmpValue = Cmd.ExecuteNonQuery();

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
        }
        #endregion

        #region method UpdateScaleChange
        public int UpdateScaleChange(Scale_Offline scale, ref string statusCode)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = @"UPDATE tblScale 
                    SET CustomerId = @CustomerId,
                        CustomerName = @CustomerName, 
                        CustomerAddress = @CustomerAddress, 
                        CustomerPhone = @CustomerPhone, 
                        ProductId = @ProductId,
                        ProductName = @ProductName,
                        DriverName = @DriverName,
                        Vehicle = @Vehicle,
                        TimeIn = @TimeIn,
                        WeightIn = @WeightIn, 
                        TimeOut = @TimeOut,
                        WeightOut = @WeightOut, 
                        ProductPrice = @ProductPrice, 
                        ProductMoney = @ProductMoney, 
                        ProductNumber = @ProductNumber, 
                        Proportion = @Proportion, 
                        Exchange = @Exchange, 
                        Note = @Note, 
                        TypeId = @TypeId,
                        TopSeal = @TopSeal, 
                        TotalMoney = @TotalMoney, 
                        MoneyPayment = @MoneyPayment, 
                        MoneyDiscount = @MoneyDiscount, 
                        MoneyDebt = @MoneyDebt, 
                        WeightImpurity = @WeightImpurity,
                        WeightImpurityPercent = @WeightImpurityPercent,
                        UpdateDay = GETDATE(), 
                        UpdateBy = @UpdateBy 
                    WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = scale.id;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = scale.customerId;
                Cmd.Parameters.Add("CustomerName", SqlDbType.NVarChar).Value = scale.customerName;
                Cmd.Parameters.Add("CustomerAddress", SqlDbType.NVarChar).Value = scale.customerAddress;
                Cmd.Parameters.Add("CustomerPhone", SqlDbType.NVarChar).Value = scale.customerPhone;
                Cmd.Parameters.Add("ProductId", SqlDbType.Int).Value = scale.productId;
                Cmd.Parameters.Add("ProductName", SqlDbType.NVarChar).Value = scale.productName;

                Cmd.Parameters.Add("ProductNumber", SqlDbType.Float).Value = scale.productNumber;
                Cmd.Parameters.Add("ProductPrice", SqlDbType.Float).Value = scale.productPrice;
                Cmd.Parameters.Add("ProductMoney", SqlDbType.Float).Value = scale.productMoney;

                Cmd.Parameters.Add("DriverName", SqlDbType.NVarChar).Value = scale.driverName;
                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = scale.vehicle;

                if (scale.timeIn != null)
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = scale.timeIn;
                }
                else
                {
                    Cmd.Parameters.Add("TimeIn", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightIn", SqlDbType.Float).Value = scale.weightIn;

                if (scale.timeOut != null)
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = scale.timeOut;
                }
                else
                {
                    Cmd.Parameters.Add("TimeOut", SqlDbType.DateTime).Value = DBNull.Value;
                }
                Cmd.Parameters.Add("WeightOut", SqlDbType.Float).Value = scale.weightOut;

                Cmd.Parameters.Add("Proportion", SqlDbType.Float).Value = scale.proportion;
                Cmd.Parameters.Add("Exchange", SqlDbType.Float).Value = scale.exchange;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = scale.note;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = scale.typeId;

                Cmd.Parameters.Add("TopSeal", SqlDbType.NVarChar).Value = scale.topSeal;
                Cmd.Parameters.Add("TotalMoney", SqlDbType.Float).Value = scale.totalMoney;
                Cmd.Parameters.Add("MoneyPayment", SqlDbType.Float).Value = scale.moneyPayment;
                Cmd.Parameters.Add("MoneyDiscount", SqlDbType.Float).Value = scale.moneyDiscount;
                Cmd.Parameters.Add("MoneyDebt", SqlDbType.Float).Value = scale.moneyDebt;
                Cmd.Parameters.Add("WeightImpurity", SqlDbType.Float).Value = scale.weightImpurity;
                Cmd.Parameters.Add("WeightImpurityPercent", SqlDbType.Float).Value = scale.WeightImpurityPercent;

                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = scale.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = scale.createdBy;

                tmpValue = Cmd.ExecuteNonQuery();

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
        }
        #endregion

        #region method scaleImageCreate
        public string scaleImageCreate(int scaleId, string Img11, string Img12, string Img13, string Img21, string Img22, string Img23)
        {
            int tmpValue = 0;
            string statusCode = "", SQL = "";

            if (Img11 != "")
            {
                SQL = "UPDATE tblScale SET Img11 = @Img11 WHERE Id = @Id";
            }
            else if (Img12 != "")
            {
                SQL = "UPDATE tblScale SET Img12 = @Img12 WHERE Id = @Id";
            }
            else if (Img13 != "")
            {
                SQL = "UPDATE tblScale SET Img13 = @Img13 WHERE Id = @Id";
            }
            else if (Img21 != "")
            {
                SQL = "UPDATE tblScale SET Img21 = @Img21 WHERE Id = @Id";
            }
            else if (Img22 != "")
            {
                SQL = "UPDATE tblScale SET Img22 = @Img22 WHERE Id = @Id";
            }
            else if (Img23 != "")
            {
                SQL = "UPDATE tblScale SET Img23 = @Img23 WHERE Id = @Id";
            }
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = scaleId;
                Cmd.Parameters.Add("Img11", SqlDbType.NVarChar).Value = Img11;
                Cmd.Parameters.Add("Img12", SqlDbType.NVarChar).Value = Img12;
                Cmd.Parameters.Add("Img13", SqlDbType.NVarChar).Value = Img13;
                Cmd.Parameters.Add("Img21", SqlDbType.NVarChar).Value = Img21;
                Cmd.Parameters.Add("Img22", SqlDbType.NVarChar).Value = Img22;
                Cmd.Parameters.Add("Img23", SqlDbType.NVarChar).Value = Img23;
                tmpValue = Cmd.ExecuteNonQuery();

                if (tmpValue > 0)
                {
                    statusCode = "OK";
                }
                else
                {
                    statusCode = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                statusCode = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return statusCode;
        }
        #endregion

        #region method getImages
        public DataTable getImages(int Id)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT [Img11],[Img12],[Img13],[Img21],[Img22],[Img23] FROM tblScale WHERE IsActive = 1 AND Id = @Id";
                Cmd.Parameters.Add("Id",SqlDbType.Int).Value = Id;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        #endregion
        #region method sync to server
        public void SyncToServer_BAK(int Id)
        { 
            try
            {
                var sync = false;
                bool.TryParse(this.objConfigXMLSystem.GetKey("autoSync"), out sync);
                if (!sync) return;

                //check internet 
                var checkInternet = CheckInternet();
                if (!checkInternet) return;

                //get token 

                var token = GetToken();
                if (String.IsNullOrEmpty(token)) return;

                // đồng bộ scale
                var scaleItem = getScaleById(Id);
                if (scaleItem == null) return;

                var bodyData = new {
                    CustomerId = scaleItem.Rows[0]["CustomerId"]?.ToString(),
                    CustomerName = scaleItem.Rows[0]["CustomerName"]?.ToString(),
                    CustomerAddress = scaleItem.Rows[0]["CustomerAddress"]?.ToString(),
                    CustomerPhone = scaleItem.Rows[0]["CustomerPhone"]?.ToString(),
                    ProductId = scaleItem.Rows[0]["ProductId"]?.ToString(),
                    ProductName = scaleItem.Rows[0]["ProductName"]?.ToString(),
                    ProductNumber = scaleItem.Rows[0]["ProductNumber"]?.ToString(),
                    ProductPrice = scaleItem.Rows[0]["ProductPrice"]?.ToString(),
                    ProductMoney = scaleItem.Rows[0]["ProductMoney"]?.ToString(),
                    DriverName = scaleItem.Rows[0]["DriverName"]?.ToString(),
                    Vehicle = scaleItem.Rows[0]["Vehicle"]?.ToString(),
                    TimeIn = DateTime.Parse(scaleItem.Rows[0]["TimeIn"]?.ToString()),
                    WeightIn = scaleItem.Rows[0]["WeightIn"]?.ToString(),
                    TimeOut = DateTime.Parse(scaleItem.Rows[0]["TimeOut"]?.ToString()),
                    WeightOut = scaleItem.Rows[0]["WeightOut"]?.ToString(),
                    Proportion = scaleItem.Rows[0]["Proportion"]?.ToString(),
                    Exchange = scaleItem.Rows[0]["Exchange"]?.ToString(),
                    Note = scaleItem.Rows[0]["Note"]?.ToString(),
                    TypeId = scaleItem.Rows[0]["TypeId"]?.ToString(),
                    TopSeal = scaleItem.Rows[0]["TopSeal"]?.ToString(),
                    CreatedOn = DateTime.Parse(scaleItem.Rows[0]["TimeIn"]?.ToString()),
                };
                int tmpValue = 0;

                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/Create-By-Admin", Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");

                 
                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = int.Parse(jo["id"].ToString());
                var statusCode = jo["statusCode"].ToString();
                if (tmpValue < 1) return;
                // update vào db local
                UpdateServerScaleId(Id, tmpValue);

                // đẩy ảnh lên cdn
                var image11 = scaleItem.Rows[0]["Img11"]?.ToString(); PushImageCDN(tmpValue, image11, "Trước");
                var image12 = scaleItem.Rows[0]["Img12"]?.ToString(); PushImageCDN(tmpValue, image12, "Trước");
                var image13 = scaleItem.Rows[0]["Img13"]?.ToString(); PushImageCDN(tmpValue, image13, "Trước");
                var image21 = scaleItem.Rows[0]["Img21"]?.ToString(); PushImageCDN(tmpValue, image21, "Sau");
                var image22 = scaleItem.Rows[0]["Img22"]?.ToString(); PushImageCDN(tmpValue, image22, "Sau");
                var image23 = scaleItem.Rows[0]["Img23"]?.ToString(); PushImageCDN(tmpValue, image23, "Sau");



            }
            catch (Exception Ex)
            { 

            }
            finally
            {
            }
        }
        public bool CloneScaleIn(int idScale)
        {
            int tmpValue = 0;

            try
            {
                var scaleItem = getScaleById(idScale);
                if (scaleItem == null) return false;

                string sqlQuery = @"
    INSERT INTO [tblScale]
    (
          [Code], [Vehicle], [DriverName], [TimeIn], [WeightIn], [TimeOut], [WeightOut],
          [WeightImpurity], [ProductNumber], [ProductName], [CustomerId], [CustomerName],
          [CustomerAddress], [CustomerPhone], [ProductId], [ProductPrice], [ProductMoney],
          [Proportion], [Exchange], [Note], [TypeId], [TopSeal], [IsActive], [TotalMoney],
          [MoneyPayment], [MoneyDiscount], [MoneyDebt], [StatusPayment], [Img11], [Img12],
          [Img13], [Img21], [Img22], [Img23], [IndexInDay], [CreateDay], [CreateBy],
          [UpdateDay], [UpdateBy], [SyncStatus], [ServerScaleId], [TimeBlock]
    )
    SELECT 
          [Code], [Vehicle], [DriverName], GETDATE(), [WeightIn], [TimeOut], [WeightOut],
          [WeightImpurity], [ProductNumber], [ProductName], [CustomerId], [CustomerName],
          [CustomerAddress], [CustomerPhone], [ProductId], [ProductPrice], [ProductMoney],
          [Proportion], [Exchange], [Note], [TypeId], [TopSeal], [IsActive], [TotalMoney],
          [MoneyPayment], [MoneyDiscount], [MoneyDebt], [StatusPayment], [Img11], [Img12],
          [Img13], [Img21], [Img22], [Img23], [IndexInDay], GETDATE(), @UpdateBy,
          NULL, @UpdateBy, 0, NULL, [TimeBlock]
    FROM [tblScale]
    WHERE [Id] = @Id;";

                using (SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON))
                using (SqlCommand cmd = new SqlCommand(sqlQuery, sqlCon))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idScale;
                    cmd.Parameters.Add("@UpdateBy", SqlDbType.NVarChar, 100).Value =
                        (object)this.createdBy ?? DBNull.Value;

                    sqlCon.Open();
                    tmpValue = cmd.ExecuteNonQuery();
                }

                return tmpValue > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CloneScaleIn error: " + ex.Message);
                return false;
            }
        }
        public bool CheckInternet()
        {
            try
            {
                Ping myPing = new Ping();
                String host = "103.107.182.150";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                return (reply.Status == IPStatus.Success);
            }
            catch (Exception)
            {
                return false;
            }
        }
        public string GetToken()
        {
            string tmp_Token = "";
            try
            {
                var username =  "";
                var password = "";
                Account_Offline objAccount_Offline = new Account_Offline();
                DataTable objTableCompanyInfo = new DataTable();
                objTableCompanyInfo = objAccount_Offline.getCompanyInfo();
                if (objTableCompanyInfo.Rows.Count > 0)
                {
                    username = objTableCompanyInfo.Rows[0]["AccOnline"].ToString().Trim();
                    password = objTableCompanyInfo.Rows[0]["PassOnline"].ToString().Trim();
                }

                
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Account/Login", Method.Post);
                request.AddHeader("Content-Type", "application/json");

                string body = "";

                body = "{";
                body += "\n";
                body += "\"username\": \"" + username + "\",";
                body += "\n";
                body += "\"password\": \"" + password + "\"";
                body += "\n";
                body += "}";

                request.AddStringBody(body, DataFormat.Json);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                if (jo["access_token"].ToString() != "")
                {
                    tmp_Token = jo["access_token"].ToString();
                    Common.access_token = tmp_Token;
                }
            }
            catch (Exception Ex)
            {
                
            }
            return tmp_Token;
        }
        public DataTable getScaleById(int scaleId)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT S.*, P.MineralCode FROM tblScale S INNER JOIN tblProduct P ON S.ProductId = P.Id WHERE S.IsActive = 1 AND ISNULL(S.SyncStatus, 0) !=2 AND S.Id =  @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = scaleId;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }

        public void UpdateServerScaleId(int scaleId, int serverScaleId)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "UPDATE tblScale SET SyncStatus = @SyncStatus, ServerScaleId = @ServerScaleId WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = scaleId;
                Cmd.Parameters.Add("SyncStatus", SqlDbType.Int).Value = 2;
                Cmd.Parameters.Add("ServerScaleId", SqlDbType.Int).Value = serverScaleId;
                

                tmpValue = Cmd.ExecuteNonQuery();

            }
            catch (Exception Ex)
            {

            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
        }
        public void PushImageCDN(int scaleId, string imagePath, string direction = "Trước")
        {
            try
            {
                if (String.IsNullOrEmpty(imagePath)) return;

                Byte[] bytes = File.ReadAllBytes(imagePath);
                var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(bytes));
                System.IO.MemoryStream ms2 = new MemoryStream();
                bitmap.Save(ms2, ImageFormat.Jpeg);
                byte[] byteImage2 = ms2.ToArray();
                var imgSigBase64 = Convert.ToBase64String(byteImage2);

                if (String.IsNullOrEmpty(imgSigBase64)) return;
                var objImages = new Images();
                objImages.companyCode = "tvs";
                objImages.base64 = imgSigBase64;
                
                var pathUrl = objImages.uploadImage();
                if (pathUrl.Trim() != "")
                {
                    new Scale().scaleImageCreate(scaleId, pathUrl, "", direction);
                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion
        #region upload sở
        public string SyncToServer(int Id)
        {
            try
            {
                var sync = false;
                bool.TryParse(this.objConfigXMLSystem.GetKey("autoSync"), out sync);
                if (!sync) return "Đang tắt đồng bộ";

                //check internet 
                var checkInternet = CheckInternet();
                if (!checkInternet) return "Không có kết nối internet";

                //get token 

                var token = GetToken2();
                if (String.IsNullOrEmpty(token)) return "Không lấy được token";

                // đồng bộ scale
                var scaleItem = getScaleById(Id);
                if (scaleItem == null) return "Không tìm thấy bản ghi";

                var row = scaleItem.Rows[0];
                var apiPath = "https://gsks.nghean.gov.vn";
                var options = new RestClientOptions(apiPath)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/api/MiningProductionDailySalesReport", Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);


                // Đặt kiểu gửi là Form Data (Multipart)
                request.AlwaysMultipartFormData = true;

                // Parse thời gian từ DB
                DateTime weighIn = DateTime.TryParse(row["TimeIn"]?.ToString(), out var parsedIn) ? parsedIn : DateTime.Now;
                DateTime weighOut = DateTime.TryParse(row["TimeOut"]?.ToString(), out var parsedOut) ? parsedOut : DateTime.Now;
                var proportion = 0.0;double.TryParse(row["Proportion"]?.ToString(), out proportion);
                var exchangeRate = 0.0; double.TryParse(row["Exchange"]?.ToString(), out exchangeRate);
                // Parse giá trị cân ra kiểu double (hoặc decimal) để so sánh số lớn / bé
                double.TryParse(row["WeightIn"]?.ToString(), out double weightIn);
                double.TryParse(row["WeightOut"]?.ToString(), out double weightOut);

                // Nếu WeightIn lớn hơn WeightOut thì gán ngược lại
                string grossQuantity = (weightIn > weightOut ? weightIn : weightOut).ToString();
                string vehicleQuantity = (weightIn > weightOut ? weightOut : weightIn).ToString(); 
                // --- Chỉ map đúng 10 trường được yêu cầu ---
                request.AddParameter("id", "0");
                request.AddParameter("mineId", Common.GsksMineId.ToString());
                int? mineralId = GetMineralIdByCode(row["MineralCode"]?.ToString());
                request.AddParameter("mineralId", mineralId.ToString());
                request.AddParameter("reportDate", DateTime.Now.ToString("yyyy-MM-dd"));
                request.AddParameter("weighInOn", weighIn.ToString("yyyy-MM-ddTHH:mm"));
                request.AddParameter("weighOutOn", weighOut.ToString("yyyy-MM-ddTHH:mm"));
                request.AddParameter("vehicleNumber", row["Vehicle"]?.ToString() ?? "");
                request.AddParameter("grossQuantity", grossQuantity);
                request.AddParameter("vehicleQuantity", vehicleQuantity);
                request.AddParameter("netQuantity", row["ProductNumber"]?.ToString() ?? "0");
                request.AddParameter("volumeQuantity", exchangeRate);
                request.AddParameter("density", proportion);

                // --- BỔ SUNG GỬI ẢNH DẠNG BINARY ---
                //// Nhóm 1: Img11, Img12, Img13
                //AddImageFileIfExists(request, "Image11", row["Img11"]?.ToString());
                //AddImageFileIfExists(request, "Image12", row["Img12"]?.ToString());
                //AddImageFileIfExists(request, "Image13", row["Img13"]?.ToString());

                //// Nhóm 2: Img21, Img22, Img23
                //AddImageFileIfExists(request, "Image21", row["Img21"]?.ToString());
                //AddImageFileIfExists(request, "Image22", row["Img22"]?.ToString());
                //AddImageFileIfExists(request, "Image23", row["Img23"]?.ToString());

                // Thay thế hàm AddImageFileIfExists cũ bằng cách nén byte rồi add vào request:
                AddCompressedImageToRequest(request, "Image11", row["Img11"]?.ToString());
                AddCompressedImageToRequest(request, "Image12", row["Img12"]?.ToString());
                AddCompressedImageToRequest(request, "Image13", row["Img13"]?.ToString());

                AddCompressedImageToRequest(request, "Image21", row["Img21"]?.ToString());
                AddCompressedImageToRequest(request, "Image22", row["Img22"]?.ToString());
                AddCompressedImageToRequest(request, "Image23", row["Img23"]?.ToString());


                RestResponse response = client.Execute(request);
                if (string.IsNullOrEmpty(response.Content)) return "Không nhận được phản hồi từ máy chủ";

                //var jo = JObject.Parse(response.Content);
                //int tmpValue = int.Parse(jo["id"]?.ToString() ?? "0");
                //var statusCode = jo["statusCode"]?.ToString();

                //if (tmpValue < 1) return "Không thể đồng bộ dữ liệu";

                //// Update vào DB local
                //UpdateServerScaleId(Id, tmpValue); 
                string responseContent = response.Content.Trim();
                try
                {
                    var jo = JObject.Parse(responseContent);
                    int tmpValue = int.Parse(jo["id"]?.ToString() ?? "0");
                    var statusCode = jo["statusCode"]?.ToString();

                    // Nếu id < 1, trả về nguyên văn nội dung JSON/phản hồi của server để debug
                    if (tmpValue < 1)
                    {
                        return $"Không thể đồng bộ dữ liệu. API Response: {responseContent}";
                    }

                    // Update vào DB local
                    UpdateServerScaleId(Id, tmpValue);
                }
                catch (Exception ex)
                {
                    return "Lỗi Parse JSON: " + ex.Message + " | Response gốc: " + responseContent;
                }



            }
            catch (Exception Ex)
            {
                return $"ERR: {Ex.Message}";
            }
            finally
            {
            }
            return $"OK";
        }
        private void AddCompressedImageToRequest(RestRequest request, string fieldName, string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;

            // Nén ảnh xuống dung lượng nhẹ (< 300KB)
            byte[] compressedBytes = ResizeAndCompressImage(filePath);
            if (compressedBytes != null && compressedBytes.Length > 0)
            {
                string fileName = Path.GetFileName(filePath);
                request.AddFile(fieldName, compressedBytes, fileName, "image/jpeg");
            }
        }
        private byte[] ResizeAndCompressImage(string imagePath, int maxWidth = 1280, int maxHeight = 720, long quality = 75)
        {
            if (!File.Exists(imagePath)) return null;

            try
            {
                using (var originalImage = Image.FromFile(imagePath))
                {
                    // Tính toán tỉ lệ để resize không bị méo ảnh
                    int originalWidth = originalImage.Width;
                    int originalHeight = originalImage.Height;

                    if (originalWidth <= maxWidth && originalHeight <= maxHeight && new FileInfo(imagePath).Length < 300 * 1024)
                    {
                        // Nếu ảnh đã nhỏ sẵn (< 300KB) thì giữ nguyên gửi đi luôn
                        return File.ReadAllBytes(imagePath);
                    }

                    double ratioX = (double)maxWidth / originalWidth;
                    double ratioY = (double)maxHeight / originalHeight;
                    double ratio = Math.Min(ratioX, ratioY);

                    int newWidth = (int)(originalWidth * ratio);
                    int newHeight = (int)(originalHeight * ratio);

                    using (var newImage = new Bitmap(newWidth, newHeight))
                    {
                        using (var graphics = Graphics.FromImage(newImage))
                        {
                            graphics.CompositingQuality = CompositingQuality.HighQuality;
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.SmoothingMode = SmoothingMode.HighQuality;
                            graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                        }

                        using (var ms = new MemoryStream())
                        {
                            // Lấy encoder cho định dạng JPEG
                            EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                            ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");

                            if (jpegCodec != null)
                            {
                                EncoderParameters encoderParams = new EncoderParameters(1);
                                encoderParams.Param[0] = qualityParam;
                                newImage.Save(ms, jpegCodec, encoderParams);
                            }
                            else
                            {
                                newImage.Save(ms, ImageFormat.Jpeg);
                            }

                            return ms.ToArray();
                        }
                    }
                }
            }
            catch
            {
                // Nếu lỗi xử lý ảnh, fallback trả về file gốc
                return File.Exists(imagePath) ? File.ReadAllBytes(imagePath) : null;
            }
        }

        private ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.MimeType == mimeType) return codec;
            }
            return null;
        }
        private void AddImageFileIfExists(RestSharp.RestRequest request, string paramName, string filePath)
        {
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                // RestSharp sẽ tự động đọc file từ đường dẫn và gửi lên API dưới dạng binary
                request.AddFile(paramName, filePath);
            }
        }
        public string GetToken2()
        {
            string tmp_Token = "";
            try
            {
                var username = "";
                var password = "";
                Account_Offline objAccount_Offline = new Account_Offline();
                DataTable objTableCompanyInfo = new DataTable();
                objTableCompanyInfo = objAccount_Offline.getCompanyInfo();
                if (objTableCompanyInfo.Rows.Count > 0)
                {
                    username =  objTableCompanyInfo.Rows[0]["GsksUsername"].ToString().Trim();
                    password =  objTableCompanyInfo.Rows[0]["GsksPass"].ToString().Trim();
                    int.TryParse(objTableCompanyInfo.Rows[0]["GsksMineId"].ToString().Trim(), out Common.GsksMineId);
                }

                var apiPath = "https://gsks.nghean.gov.vn";
                var options = new RestClientOptions(apiPath)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/api/Auth/login", Method.Post);
                request.AddHeader("Content-Type", "application/json");

                string body = "";

                body = "{";
                body += "\n";
                body += "\"username\": \"" + username + "\",";
                body += "\n";
                body += "\"password\": \"" + password + "\"";
                body += "\n";
                body += "}";

                request.AddStringBody(body, DataFormat.Json);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                if (jo["token"].ToString() != "")
                {
                    tmp_Token = jo["token"].ToString();
                    Common.access_token = tmp_Token;
                }
            }
            catch (Exception Ex)
            {

            }
            return tmp_Token;
        }
        #endregion

        public DataTable getCustomerByBSX(string Vehicle)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "Select Top 1 A.CustomerId, isnull(B.Name,A.CustomerName) as CustomerName, isnull(B.Address,A.CustomerAddress) as CustomerAddress, isnull(B.Phone,CustomerPhone) as CustomerPhone, DriverName, C.Id as ProductId, C.Name As PName, C.priceInput ,  C.priceOutput, C.proportion " +
                    " From tblScale A inner join tblCustomer B ON A.CustomerId = B.Id " +
                    " Left Join tblProduct C ON A.ProductId = C.Id\r\nWhere REPLACE(REPLACE(A.Vehicle, ' ', ''), '-', '') = @Vehicle order by A.id desc";

                Cmd.Parameters.Add("Vehicle", SqlDbType.NVarChar).Value = Vehicle.Trim().Replace(" ", "").Replace("-", "");
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        public DataTable getCus()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblCustomer";
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }

        #region method checkMineralCode
        public DataTable checkMineralCode()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "select * from tblProduct Where isnull(MineralCode,'') = ''";
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                objTable = ds.Tables[0];
            }
            catch (Exception Ex)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return objTable;
        }
        #endregion

        private static readonly Dictionary<string, int> MineralMap =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "DAT", 1 },
            { "DA", 2 },
            { "CAT", 3 },
            { "SOI", 4 },
            { "SAT", 5 },
            { "THIEC", 6 },
            { "DONG", 7 }
        };

        public static int? GetMineralIdByCode(string mineralCode)
        {
            if (string.IsNullOrWhiteSpace(mineralCode))
                return null;

            return MineralMap.TryGetValue(mineralCode.Trim(), out int id)
                ? id
                : (int?)null;
        }

        public int UpdateOperatingEntity(int id, int OperatingEntityId, string OperatingEntityName)
        {
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();  
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "UPDATE tblScale SET OperatingEntityId = @OperatingEntityId, OperatingEntityName = @OperatingEntityName WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = id;
                Cmd.Parameters.Add("OperatingEntityId", SqlDbType.Int).Value = OperatingEntityId;
                Cmd.Parameters.Add("OperatingEntityName", SqlDbType.NVarChar).Value = OperatingEntityName;

                tmpValue = Cmd.ExecuteNonQuery();
                
            }
            catch (Exception Ex)
            {
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmpValue;
        }
    }
}
