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
    class Account_Offline
    {
        #region method testConnection
        public static string testConnection(string strCon)
        {
            string message = "";
            SqlConnection sqlCon = new SqlConnection(strCon);
            try
            {
                sqlCon.Open();
                message = "OK";
            }
            catch (Exception Ex)
            {
                message = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return message;
        }
        #endregion

        #region method login
        public string login(string UserName, string PassWord, ref string FullName, ref string Permisstion)
        {
            string message = "";
            var test = Function_Offline.CryptographyMD5(PassWord);
            bool tmpValue = false;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT UserName, FullName FROM tblAcccount WHERE UserName = @UserName AND Password = @Password AND Status = 1";
                Cmd.Parameters.Add("UserName", SqlDbType.NVarChar).Value = UserName;
                Cmd.Parameters.Add("PassWord", SqlDbType.NVarChar).Value = Function_Offline.CryptographyMD5(PassWord);
                SqlDataReader Rd = Cmd.ExecuteReader();
                while (Rd.Read())
                {
                    tmpValue = true;
                    UserName = Rd["UserName"].ToString();
                    FullName = Rd["FullName"].ToString();
                }
                Rd.Close();
                if (tmpValue)
                {
                    message = "OK";
                }
                else
                {
                    message = "Lỗi: Tài khoản không hợp lệ!";
                }
            }
            catch (Exception Ex)
            {
                message = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return message;
        }
        #endregion

        #region method changePassword
        public string changePassword(string UserName, string PassWordOld, string PassWordNew)
        {
            string message = "";
            bool tmpValue = false;
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT UserName, FullName FROM tblAcccount WHERE UserName = @UserName AND Password = @PassWordOld";
                Cmd.Parameters.Add("UserName", SqlDbType.NVarChar).Value = UserName;
                Cmd.Parameters.Add("PassWordOld", SqlDbType.NVarChar).Value = Function_Offline.CryptographyMD5(PassWordOld);
                SqlDataReader Rd = Cmd.ExecuteReader();
                while (Rd.Read())
                {
                    tmpValue = true;
                }
                Rd.Close();
                if (!tmpValue)
                {
                    message = "Lỗi: Mật khẩu hiện tại không chính xác!";
                    return message;
                }
                else
                {
                    SqlConnection sqlCon1 = new SqlConnection(Function_Offline.SQL_CON);
                    try
                    {
                        int tmpValueAct = 0;
                        sqlCon1.Open();
                        SqlCommand Cmd1 = sqlCon1.CreateCommand();
                        Cmd1.CommandText = "UPDATE tblAcccount SET PassWord = @PassWord, UpdateDay = getdate(), UpdateBy = @UserName WHERE UserName = @UserName";
                        Cmd1.Parameters.Add("UserName", SqlDbType.NVarChar).Value = UserName;
                        Cmd1.Parameters.Add("PassWord", SqlDbType.NVarChar).Value = Function_Offline.CryptographyMD5(PassWordNew);
                        tmpValueAct = Cmd1.ExecuteNonQuery();
                        if (tmpValueAct > 0)
                        {
                            message = "OK";
                        }
                        else
                        {
                            message = "Thay đổi mật khẩu thất bại!";
                        }
                    }
                    catch (Exception Ex)
                    {
                        message = Ex.Message;
                    }
                    finally
                    {
                        sqlCon1.Close();
                        sqlCon1.Dispose();
                    }
                }
            }
            catch (Exception Ex)
            {
                message = Ex.Message;
            }
            finally
            {
                sqlCon.Close();
                sqlCon.Dispose();
            }
            return message;
        }
        #endregion

        #region method getCompanyInfo
        public DataTable getCompanyInfo()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblCompany WHERE Id = 1";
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

        #region method updateCompanyInfo
        public string updateCompanyInfo(string Name, string Address, string Phone, string Email)
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "UPDATE tblCompany SET Name = @Name, Address = @Address, Phone = @Phone, Email = @Email, UpdateDay = getdate() WHERE Id = 1";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Name", SqlDbType.NVarChar).Value = Name;
                Cmd.Parameters.Add("Address", SqlDbType.NVarChar).Value = Address;
                Cmd.Parameters.Add("Phone", SqlDbType.NVarChar).Value = Phone;
                Cmd.Parameters.Add("Email", SqlDbType.NVarChar).Value = Email;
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

        #region method updateCompanyInfo
        public static string updateCompanyInfo(string AccOnline, string PassOnline)
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "UPDATE tblCompany SET AccOnline = @AccOnline, PassOnline = @PassOnline, UpdateDay = getdate() WHERE Id = 1";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("AccOnline", SqlDbType.NVarChar).Value = AccOnline;
                Cmd.Parameters.Add("PassOnline", SqlDbType.NVarChar).Value = PassOnline;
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
        public static string updateCompanyInfoGSKS(string GsksUsername, string GsksPass, int gsksEnterpriseId, int gsksMineId)
        {
            string msg = "", SQL = "";
            int tmpValue = 0;

            // Cập nhật thêm 4 cột mới vào câu lệnh SQL
            SQL = "UPDATE tblCompany SET   GsksUsername = @GsksUsername, GsksPass = @GsksPass, GsksEnterpriseId = @GsksEnterpriseId, GsksMineId = @GsksMineId, UpdateDay = getdate() WHERE Id = 1";

            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                  
                Cmd.Parameters.Add("@GsksUsername", SqlDbType.NVarChar).Value = GsksUsername;
                Cmd.Parameters.Add("@GsksPass", SqlDbType.NVarChar).Value = GsksPass;
                Cmd.Parameters.Add("@GsksEnterpriseId", SqlDbType.Int).Value = gsksEnterpriseId;
                Cmd.Parameters.Add("@GsksMineId", SqlDbType.Int).Value = gsksMineId;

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

        #region method getAccountInfo
        public DataTable getAccountInfo(string UserName)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblAcccount WHERE UserName = @UserName";
                Cmd.Parameters.Add("UserName",SqlDbType.NVarChar).Value = UserName;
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

        #region method checkDatabaseField
        public void checkDatabaseField(string fieldName)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = $@"IF NOT EXISTS (
                  SELECT * 
                  FROM   sys.columns 
                  WHERE  object_id = OBJECT_ID(N'[dbo].[tblScale]') 
                         AND name = '{fieldName}'
                )
                BEGIN
                    ALTER TABLE tblScale
                    ADD [{fieldName}] INT
                END";
                Cmd.ExecuteNonQuery();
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
        #endregion

        public void ALTERTABLE(string fieldName)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = $@"  ALTER TABLE [dbo].tblScale
                        ALTER COLUMN {fieldName} DECIMAL(18, 2) NULL";
                Cmd.ExecuteNonQuery();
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
        public void EXEQUERY_ALTERTABLE(string sTable, string sColumn, string sType)
        {
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            sqlCon.Open();
            try
            {
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "   IF NOT EXISTS (SELECT [column_name] FROM information_schema.columns WHERE [table_name] = '" + sTable + "' and column_name = '" + sColumn + "') " +
                        "   BEGIN   " +
                        "       ALTER TABLE " + sTable + " ADD " + sColumn + " " + sType + " " +
                        "   END     ";
                Cmd.ExecuteNonQuery();
                sqlCon.Close();
                sqlCon.Dispose();

            }
            catch (Exception ex)
            {
                sqlCon.Close();
                sqlCon.Dispose();
                MessageBox.Show("Có lỗi khi thao tác: " + ex.Message.ToString(), "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
