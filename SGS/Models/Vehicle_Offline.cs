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
    public class Vehicle_Offline
    {

        #region declare objects
        public int id { get; set; }
        public string vehiceCode { get; set; }
        public string rfidCode { get; set; }
        public string rfidCode2 { get; set; }
        public string rfidCode3 { get; set; }
        public string driverName { get; set; }
        public string driverPhone { get; set; }
        public string transportationCompany { get; set; }
        public float tonnageDefault { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }

        public string keyCode { get; set; }
        public string imageBase64 { get; set; }
        #endregion

        #region method updateVehicle
        public string updateVehicle()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblVehicle WHERE Id = @Id OR VehiceCode = @VehiceCode) ";
            SQL += "BEGIN INSERT INTO tblVehicle(VehiceCode,RfidCode,DriverName,DriverPhone,TonnageDefault,TransportationCompany,CreateBy) VALUES(@VehiceCode,@RfidCode,@DriverName,@DriverPhone,@TonnageDefault,@TransportationCompany,@CreateBy) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblVehicle SET RfidCode = @RfidCode, DriverName = @DriverName, DriverPhone = @DriverPhone, TonnageDefault = @TonnageDefault, TransportationCompany = @TransportationCompany, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id OR VehiceCode = @VehiceCode END ";

            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;

                Cmd.Parameters.Add("@Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("@VehiceCode", SqlDbType.NVarChar, 50).Value = (object)(this.vehiceCode?.Trim()) ?? DBNull.Value;
                Cmd.Parameters.Add("@RfidCode", SqlDbType.NVarChar, 100).Value = (object)(this.rfidCode?.Trim()) ?? DBNull.Value;
                Cmd.Parameters.Add("@DriverName", SqlDbType.NVarChar, 150).Value = (object)(this.driverName?.Trim()) ?? DBNull.Value;
                Cmd.Parameters.Add("@DriverPhone", SqlDbType.NVarChar, 50).Value = (object)(this.driverPhone?.Trim()) ?? DBNull.Value;
                Cmd.Parameters.Add("@TonnageDefault", SqlDbType.Float).Value = this.tonnageDefault;
                Cmd.Parameters.Add("@TransportationCompany", SqlDbType.NVarChar, 200).Value = (object)(this.transportationCompany?.Trim()) ?? DBNull.Value;

                object actorValue = string.IsNullOrWhiteSpace(this.createdBy) ? (object)DBNull.Value : this.createdBy.Trim();
                Cmd.Parameters.Add("@CreateBy", SqlDbType.NVarChar, 100).Value = actorValue;
                Cmd.Parameters.Add("@UpdateBy", SqlDbType.NVarChar, 100).Value = actorValue;

                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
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

        #region method updateTonnageDefault
        public string updateTonnageDefault(string vehicleCode, double tonnageDefault)
        {
            string msg = "";
            int tmpValue = 0;

            if (string.IsNullOrWhiteSpace(vehicleCode))
            {
                return "Biển số xe (VehiceCode) không được để trống";
            }

            string sql = @"
        UPDATE tblVehicle
        SET TonnageDefault = @TonnageDefault,
            UpdateDay = GETDATE(),
            UpdateBy = @UpdateBy
        WHERE VehiceCode = @VehiceCode";

            using (SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON))
            using (SqlCommand cmd = new SqlCommand(sql, sqlCon))
            {
                try
                {
                    cmd.Parameters.Add("@VehiceCode", SqlDbType.NVarChar, 50).Value = vehicleCode.Trim();
                    cmd.Parameters.Add("@TonnageDefault", SqlDbType.Float).Value = tonnageDefault;
                    cmd.Parameters.Add("@UpdateBy", SqlDbType.NVarChar, 100).Value =
                        string.IsNullOrWhiteSpace(this.createdBy) ? (object)DBNull.Value : this.createdBy.Trim();

                    sqlCon.Open();
                    tmpValue = cmd.ExecuteNonQuery();

                    msg = tmpValue > 0 ? "OK" : "Cập nhật thông tin thất bại";
                }
                catch (Exception ex)
                {
                    msg = ex.Message;
                }
            }

            return msg;
        }
        #endregion

        #region method getVehicle
        public DataTable searchVehicle(string keyword)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    Cmd.CommandText = "SELECT * FROM tblVehicle ORDER BY VehiceCode";
                }
                else
                {
                    Cmd.CommandText = @"SELECT * FROM tblVehicle 
                                WHERE VehiceCode LIKE @Keyword 
                                ORDER BY VehiceCode";
                    Cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = "%" + keyword.Trim() + "%";
                }

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = Cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count > 0)
                {
                    objTable = ds.Tables[0];
                }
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
        public DataTable getVehicle()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblVehicle ORDER BY VehiceCode";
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
        public DataTable getVehicleById(int vehicleId)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblVehicle WHERE Id = @Id";
                Cmd.Parameters.Add("@Id", SqlDbType.Int).Value = vehicleId;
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
        #region method deleteVehicle
        public string deleteVehicle()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;

            // Câu lệnh SQL thực hiện xóa xe theo Id
            SQL = "DELETE FROM tblVehicle WHERE Id = @Id";

            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;

                // Chỉ cần truyền tham số Id để xác định xe cần xóa
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;

                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
                }
                else
                {
                    msg = "Xóa xe thất bại hoặc không tìm thấy xe";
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
    }
}
