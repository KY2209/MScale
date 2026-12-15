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
    public class CategoryPayment_Offline
    {
        #region declare objects
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public int companyId { get; set; }
        public string note { get; set; }
        public int typeId { get; set; } //1: Thu, 2: Chi
        #endregion

        #region method updateCategoryPayment
        public string updateCategoryPayment()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblCategoryPayment WHERE Id = @Id) ";
            SQL += "BEGIN INSERT INTO tblCategoryPayment(Code,Name,TypeId,Note,CreateBy) VALUES(@Code,@Name,@TypeId,@Note,@CreateBy) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblCategoryPayment SET Code = @Code, Name = @Name, TypeId = @TypeId, Note = @Note, UpdateDay = getdate(), UpdateBy = @UpdateBy WHERE Id = @Id END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("Code", SqlDbType.NVarChar).Value = this.code;
                Cmd.Parameters.Add("Name", SqlDbType.NVarChar).Value = this.name;
                Cmd.Parameters.Add("TypeId", SqlDbType.Int).Value = this.typeId;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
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

        #region method getCategoryPayment
        public DataTable getCategoryPayment(int TypeId)
        {
            DataTable objTable = new DataTable();
            string SQL_TypeId = "";
            if (TypeId > 0)
            {
                SQL_TypeId = " AND TypeId = "+ TypeId.ToString();
            }
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblCategoryPayment WHERE 1 = 1 "+SQL_TypeId+" ORDER BY Name";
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
