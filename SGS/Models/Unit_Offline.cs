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
    class Unit_Offline
    {
        #region declare objects
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
        #endregion

        #region method updateUnit
        public string updateUnit()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblUnit WHERE Id = @Id OR Name = @Name) ";
            SQL += "BEGIN INSERT INTO tblUnit(Code,Name,CreateBy) VALUES(@Code,@Name,@CreateBy) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblUnit SET Code = @Code, Name = @Name, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id OR Name = @Name END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("Code", SqlDbType.NVarChar).Value = this.code;
                Cmd.Parameters.Add("Name", SqlDbType.NVarChar).Value = this.name;
                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;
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

        #region method getUnit
        public DataTable getUnit()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT Id, Name FROM tblUnit ORDER BY Name";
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
