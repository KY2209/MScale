using Newtonsoft.Json;
using RestSharp;
using SGS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGS
{
    public class WeighingSyncClient
    {
        private readonly string _apiUrl;
        private readonly string _spreadsheetId;

        public WeighingSyncClient(
            string apiUrl,
            string spreadsheetId)
        {
            _apiUrl = apiUrl.TrimEnd('/');
            _spreadsheetId = spreadsheetId;
        }

        public async Task<bool> SyncScaleAsync(int scaleId)
        {
            try
            {
                // Lấy phiếu cân từ database local
                var scaleItem = getScaleById(scaleId);

                if (scaleItem == null || scaleItem.Rows.Count == 0)
                    return false;

                var row = scaleItem.Rows[0];

                var ticket = new
                {
                    Id = scaleId,
                    Vehicle = row["Vehicle"]?.ToString(),

                    TimeIn = ParseDate(row["TimeIn"]),
                    WeightIn = ParseDecimal(row["WeightIn"]),

                    TimeOut = ParseDate(row["TimeOut"]),
                    WeightOut = ParseDecimal(row["WeightOut"]),

                    ProductNumber = ParseDecimal(row["ProductNumber"]),
                    ProductName = row["ProductName"]?.ToString(),
                    CustomerName = row["CustomerName"]?.ToString(),

                    ProductPrice = ParseDecimal(row["ProductPrice"]),
                    Proportion = ParseDecimal(row["Proportion"]),
                    Exchange = ParseDecimal(row["Exchange"]),

                    Note = row["Note"]?.ToString(),
                    TotalMoney = ParseDecimal(row["TotalMoney"]),

                    CreateDay = ParseDate(row["CreateDay"])
                };

                var client = new RestClient(_apiUrl);

                var request = new RestRequest(
                    "/api/weighing/push",
                    Method.Post);

                request.AddHeader("SpreadsheetId", _spreadsheetId);
                request.AddHeader("Accept", "application/json");

                request.AddJsonBody(ticket);

                var response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Sync scale {scaleId} failed: " +
                        $"{(int)response.StatusCode} - {response.Content}");

                    return false;
                }

                dynamic result = JsonConvert.DeserializeObject(response.Content);

                bool success = result?.success == true;

                return success;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Sync scale {scaleId} exception: {ex.Message}");

                return false;
            }
        }

        private static decimal? ParseDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (decimal.TryParse(
                value.ToString(),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal result))
                return result;

            if (decimal.TryParse(
                value.ToString(),
                NumberStyles.Any,
                CultureInfo.GetCultureInfo("vi-VN"),
                out result))
                return result;

            return null;
        }

        private static DateTime? ParseDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (DateTime.TryParse(value.ToString(), out DateTime result))
                return result;

            return null;
        }

        // Thay bằng hàm getScaleById hiện có trong project của bạn.
        private DataTable getScaleById(int scaleId)
        {
            DataTable objTable = new DataTable();
            SqlConnection sqlCon = new SqlConnection(Function_Offline.SQL_CON);
            try
            {
                sqlCon.Open();
                SqlCommand Cmd = sqlCon.CreateCommand();
                Cmd.CommandText = "SELECT * FROM tblScale WHERE  Id =  @Id";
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
    }
}
