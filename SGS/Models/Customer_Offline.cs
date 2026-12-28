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
    public class Customer_Offline
    {
        #region declare objects
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public float? debtFirst { get; set; }
        public string bankAccount { get; set; }
        public string note { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; } 
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
        public bool OperatingEntity { get; set; }
        #endregion

        #region method updateCustomer
        public string updateCustomer()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblCustomer WHERE Id = @Id) ";
            SQL += "BEGIN INSERT INTO tblCustomer(Code,Name,Address,Phone,Email,DebtFirst,BankAccount,Note,CreateBy,OperatingEntity) VALUES(@Code,@Name,@Address,@Phone,@Email,@DebtFirst,@BankAccount,@Note,@CreateBy, @OperatingEntity) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblCustomer SET Code = @Code, Name = @Name, Address = @Address, Phone = @Phone, Email = @Email, DebtFirst = @DebtFirst, BankAccount = @BankAccount, Note = @Note, UpdateDay = getdate(), UpdateBy = @UpdateBy, OperatingEntity=@OperatingEntity WHERE Id = @Id END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("Code", SqlDbType.NVarChar).Value = this.code;
                Cmd.Parameters.Add("Name", SqlDbType.NVarChar).Value = this.name;
                Cmd.Parameters.Add("Address", SqlDbType.NVarChar).Value = this.address;
                Cmd.Parameters.Add("Phone", SqlDbType.NVarChar).Value = this.phone;
                Cmd.Parameters.Add("Email", SqlDbType.NVarChar).Value = this.email;
                Cmd.Parameters.Add("DebtFirst", SqlDbType.Float).Value = this.debtFirst;
                Cmd.Parameters.Add("BankAccount", SqlDbType.NVarChar).Value = this.bankAccount;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = this.note;
                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = (object)this.createdBy ?? DBNull.Value;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = (object)this.createdBy ?? DBNull.Value;
                Cmd.Parameters.Add("OperatingEntity", SqlDbType.Bit).Value = this.OperatingEntity;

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

        #region method getCustomer
        public DataTable getCustomer(bool IsDVKT = false)
        {
            string sSQL = "SELECT * FROM tblCustomer ORDER BY Name";

            if(IsDVKT) sSQL = "SELECT * FROM tblCustomer Where OperatingEntity = 1 ORDER BY Name";

            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = sSQL;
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
        #region method updateCustomer
        public string deleteCustomer()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;

            // Câu lệnh SQL thực hiện xóa khách hàng theo Id
            SQL = "DELETE FROM tblCustomer WHERE Id = @Id";

            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;

                // Chỉ cần truyền tham số Id để xác định khách hàng cần xóa
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;

                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
                }
                else
                {
                    msg = "Xóa khách hàng thất bại hoặc không tìm thấy khách hàng";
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
