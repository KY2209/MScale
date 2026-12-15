using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace SGS.Models
{
    public class Bill_Offline
    {
        #region declare objects
        public int id { get; set; }
        public string code { get; set; }
        public int scaleId { get; set; }
        public int typeId { get; set; }
        public int typeCate { get; set; }
        public int customerId { get; set; }
        public string customerName { get; set; }
        public string customerAddress { get; set; }
        public string customerPhone { get; set; }
        public float money { get; set; }
        public string note { get; set; }
        public string createBy { get; set; }
        public string updateBy { get; set; }
        #endregion

        #region method updateBill
        public string updateBill()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblBillMoney WHERE Id = @Id ) ";
            SQL += "BEGIN INSERT INTO tblBillMoney(Code,ScaleId,TypeId,TypeCate,CustomerId,CustomerName,CustomerAddress,CustomerPhone,Money,Note,CreateBy) VALUES(@Code,@ScaleId,@TypeId,@TypeCate,@CustomerId,@CustomerName,@CustomerAddress,@CustomerPhone,@Money,@Note,@CreateBy) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblBillMoney SET TypeId = @TypeId, TypeCate = @TypeCate, CustomerId = @CustomerId, CustomerName = @CustomerName, CustomerAddress = @CustomerAddress, CustomerPhone = @CustomerPhone, Money = @Money, Note = @Note, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("Code", SqlDbType.NVarChar).Value = this.code;
                Cmd.Parameters.Add("ScaleId", SqlDbType.Int).Value = this.scaleId;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = this.typeId;
                Cmd.Parameters.Add("TypeCate", SqlDbType.Int).Value = this.typeCate;
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = this.customerId;
                Cmd.Parameters.Add("CustomerName", SqlDbType.NVarChar).Value = this.customerName;
                Cmd.Parameters.Add("CustomerAddress", SqlDbType.NVarChar).Value = this.customerAddress;
                Cmd.Parameters.Add("CustomerPhone", SqlDbType.NVarChar).Value = this.customerPhone;
                Cmd.Parameters.Add("Money", SqlDbType.Float).Value = this.money;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createBy;
                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
                    #region Cập nhật tiền thanh toán của phiếu cân
                    if (this.typeId == 1 && this.scaleId > 0)
                    {
                        SqlConnection sqlCon1 = new SqlConnection(Function_Offline.SQL_CON);
                        try
                        {
                            sqlCon1.Open();
                            SqlCommand Cmd1 = sqlCon1.CreateCommand();
                            Cmd1.CommandText = "UPDATE tblScale SET MoneyPayment = ISNULL((SELECT SUM([Money]) FROM tblBillMoney WHERE ScaleId = @ScaleId AND TypeId = 1),0) WHERE Id = @ScaleId";
                            Cmd1.Parameters.Add("ScaleId", SqlDbType.Int).Value = this.scaleId;
                            Cmd1.ExecuteNonQuery();

                            Cmd1.CommandText = "UPDATE tblScale SET MoneyDebt = TotalMoney - MoneyPayment WHERE Id = @ScaleId";
                            Cmd1.ExecuteNonQuery();
                        }
                        catch (Exception Ex)
                        {
                            //
                        }
                        finally
                        {
                            sqlCon1.Close();
                            sqlCon1.Dispose();
                        }
                    }
                    #endregion
                }
                else
                {
                    msg = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                msg = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return msg;
        }
        #endregion

        #region method delBill
        public string delBill(int id, int scaleId)
        {
            string msg = "";
            int tmpValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "DELETE tblBillMoney WHERE Id = @Id";
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = id;
                Cmd.Parameters.Add("ScaleId", SqlDbType.Int).Value = scaleId;
                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
                    #region Cập nhật tiền thanh toán của phiếu cân
                    if (scaleId > 0)
                    {
                        SqlConnection sqlCon1 = new SqlConnection(Function_Offline.SQL_CON);
                        try
                        {
                            sqlCon1.Open();
                            SqlCommand Cmd1 = sqlCon1.CreateCommand();
                            Cmd1.CommandText = "UPDATE tblScale SET MoneyPayment = ISNULL((SELECT SUM([Money]) FROM tblBillMoney WHERE ScaleId = @ScaleId AND TypeId = 1),0) WHERE Id = @ScaleId";
                            Cmd1.Parameters.Add("ScaleId", SqlDbType.Int).Value = this.scaleId;
                            Cmd1.ExecuteNonQuery();

                            Cmd1.CommandText = "UPDATE tblScale SET MoneyDebt = TotalMoney - MoneyPayment WHERE Id = @ScaleId";
                            Cmd1.ExecuteNonQuery();
                        }
                        catch (Exception Ex)
                        {
                            //
                        }
                        finally
                        {
                            sqlCon1.Close();
                            sqlCon1.Dispose();
                        }
                    }
                    #endregion
                }
                else
                {
                    msg = "Cập nhật thông tin thất bại";
                }
            }
            catch (Exception Ex)
            {
                msg = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return msg;
        }
        #endregion

        #region method getBill
        public DataTable getBill(int customerId)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);

            string SQL = "", SQL_CustomerId = "";

            if (customerId > 0)
            {
                SQL_CustomerId = " AND A.CustomerId = @CustomerId ";
            }

            SQL = "SELECT A.Id, A.Code, ";
            SQL += "CASE WHEN ScaleId = 0 THEN N'' ELSE CAST(ScaleId AS Nvarchar) END AS 'ScaleId', ";
            SQL += "A.TypeId, A.TypeCate, A.CustomerId, A.CustomerName, A.CustomerAddress, A.CustomerPhone, A.[Money], A.Note, A.CreateDay,	";
            SQL += "B.[Name] AS 'categoryPaymentName' ";
            SQL += "FROM tblBillMoney A, tblCategoryPayment B ";
            SQL += "WHERE A.TypeCate = B.Id ";
            SQL += SQL_CustomerId;
            SQL += "ORDER BY A.Id DESC";

            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.Parameters.Add("CustomerId",SqlDbType.Int).Value = customerId;
                Cmd.CommandText = SQL;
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

        #region method getDebtDirect
        public double getDebtDirect(int customerId)
        {
            double tmmValue = 0;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);

            string SQL = "";

            SQL = "SELECT ISNULL(SUM(TotalMoney),0) AS TotalMoney FROM tblScale WHERE CustomerId = @CustomerId";

            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = customerId;
                Cmd.CommandText = SQL;
                SqlDataReader Rd = Cmd.ExecuteReader();
                while (Rd.Read())
                {
                    tmmValue = double.Parse(Rd["TotalMoney"].ToString());
                }
                Rd.Close();
            }
            catch (Exception Ex)
            {
                return 0;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return tmmValue;
        }
        #endregion
    }
}
