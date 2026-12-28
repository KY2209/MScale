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
    public class Product_Offline
    {
        #region declare objects
        public int id { get; set; }
        public string code { get; set; } 
        public string name { get; set; }
        public int unitId { get; set; }
        public string unitName { get; set; }
        public float priceInput { get; set; }
        public float priceOutput { get; set; }
        public float proportion { get; set; }
        public string typeProduct { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
        public string MineralCode { get; set; }
        #endregion

        #region method updateProduct
        public string updateProduct()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;
            SQL = "IF NOT EXISTS (SELECT * FROM tblProduct WHERE Id = @Id) ";
            SQL += "BEGIN INSERT INTO tblProduct(Code,Name,UnitId,UnitName,Proportion,PriceInput,PriceOutput,TypeProduct,CreateBy,MineralCode) VALUES(@Code,@Name,@UnitId,@UnitName,@Proportion,@PriceInput,@PriceOutput,@TypeProduct,@CreateBy,@MineralCode) END ";
            SQL += "ELSE ";
            SQL += "BEGIN UPDATE tblProduct SET Code = @Code, Name = @Name, UnitId = @UnitId, UnitName = @UnitName, Proportion = @Proportion, PriceInput = @PriceInput, PriceOutput = @PriceOutput, TypeProduct = @TypeProduct, UpdateDay = getdate(), UpdateBy = @UpdateBy, MineralCode = @MineralCode WHERE Id = @Id END ";
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;
                Cmd.Parameters.Add("Code", SqlDbType.NVarChar).Value = this.code;
                Cmd.Parameters.Add("Name", SqlDbType.NVarChar).Value = this.name;
                Cmd.Parameters.Add("UnitId", SqlDbType.Int).Value = this.unitId;
                Cmd.Parameters.Add("UnitName", SqlDbType.NVarChar).Value = this.unitName;
                Cmd.Parameters.Add("Proportion", SqlDbType.Decimal).Value = this.proportion;
                Cmd.Parameters.Add("PriceInput", SqlDbType.Float).Value = this.priceInput;
                Cmd.Parameters.Add("PriceOutput", SqlDbType.Float).Value = this.priceOutput;
                Cmd.Parameters.Add("TypeProduct", SqlDbType.Int).Value = this.typeProduct;
                Cmd.Parameters.Add("CreateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("UpdateBy", SqlDbType.NVarChar).Value = this.createdBy;
                Cmd.Parameters.Add("MineralCode", SqlDbType.NVarChar).Value = this.MineralCode;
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

        #region method getProduct
        public DataTable getProduct()
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblProduct ORDER BY Name";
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
        #region method updateProduct
        public string deleteProduct()
        {
            string msg = "", SQL = "";
            int tmpValue = 0;

            // Câu lệnh SQL thực hiện xóa sản phẩm theo Id
            SQL = "DELETE FROM tblProduct WHERE Id = @Id";

            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = SQL;

                // Chỉ cần truyền tham số Id để xác định sản phẩm cần xóa
                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = this.id;

                tmpValue = Cmd.ExecuteNonQuery();
                if (tmpValue > 0)
                {
                    msg = "OK";
                }
                else
                {
                    msg = "Xóa sản phẩm thất bại hoặc không tìm thấy sản phẩm";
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
