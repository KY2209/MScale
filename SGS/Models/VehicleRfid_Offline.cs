using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;

namespace SGS.Models
{
    public class VehicleRfid_Offline
    {
        public int id { get; set; }
        public int? vehicleId { get; set; }
        public string vehicleCode { get; set; }
        public string rfidCode { get; set; }
        public int? productId { get; set; }
        public string productName { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }

        #region method updateVehicle
        public string update()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblVehicleRfid WHERE Id = @Id ) ";
            SQL += "BEGIN INSERT INTO tblVehicleRfid(VehicleId,VehicleCode,RfidCode,ProductId,ProductName,CreatedOn,ModifiedOn,CreatedBy,ModifiedBy) VALUES(@VehicleId,@VehicleCode,@RfidCode,@ProductId,@ProductName,@CreatedOn,@ModifiedOn,@CreatedBy,@ModifiedBy) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblVehicleRfid SET RfidCode = @RfidCode, ProductId = @ProductId, ProductName = @ProductName , ModifiedOn = getdate(), ModifiedBy = @ModifiedBy WHERE Id = @Id  END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("VehicleId", SqlDbType.Int).Value = this.vehicleId;
                Cmd.Parameters.Add("VehicleCode", SqlDbType.NVarChar).Value = this.vehicleCode;
                Cmd.Parameters.Add("RfidCode", SqlDbType.NVarChar).Value = this.rfidCode;
                Cmd.Parameters.Add("ProductId", SqlDbType.Int).Value = this.productId;
                Cmd.Parameters.Add("ProductName", SqlDbType.NVarChar).Value = this.productName;
                Cmd.Parameters.Add("CreatedOn", SqlDbType.DateTime).Value = this.createdOn;
                Cmd.Parameters.Add("ModifiedOn", SqlDbType.DateTime).Value = this.modifiedOn;
                Cmd.Parameters.Add("CreatedBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("ModifiedBy", SqlDbType.NVarChar).Value = this.modifiedBy;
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

        #region method getAll
        public DataTable getByVehicleId(int vehicleId)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblVehicleRfid where VehicleId = @VehicleId ORDER BY VehicleCode";
                Cmd.Parameters.Add("VehicleId", SqlDbType.Int).Value = vehicleId;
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
    }
}
