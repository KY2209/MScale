using SGS.Models;
using SGS.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Scale
{
    public partial class frmScaleRepSync : Form
    {
        #region declare objects
        private int scaleId = 0, currIndex = 0, CustomerId = -1;
        private SGS.Models.Scale_Offline objScale = new Models.Scale_Offline();
        private SGS.Models.Customer_Offline objCustomer = new Models.Customer_Offline();
        private DataTable objTableCustomer = new DataTable();
        #endregion

        #region method frmScaleRepHistoryOffline
        public frmScaleRepSync()
        {
            InitializeComponent();
            dgvScale.CellFormatting += dgvScale_CellFormatting;
            dgvScale.CellContentClick += dgvScale_CellContentClick;
        }
        #endregion

        #region method frmScaleRepHistoryOffline_Load
        private void frmScaleRepHistoryOffline_Load(object sender, EventArgs e)
        {
            this.cbbTypeIdSearch.SelectedIndex = 5;
            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day,0,0,0).AddDays(-10);
            this.dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            this.setDataToCustomerCollection();
            this.getScaleData(this.txtKeyword.Text.Trim(), this.CustomerId, this.txtVehicleSearch.Text);            
        }
        #endregion

        #region method getScaleData
        private void getScaleData(string Keyword, int customerId, string VehicleSearch)
        {
            try
            {
                if (Keyword.Trim() == "")
                {
                    this.CustomerId = -1;
                }
                int TypeScale = -1;

                if (this.cbbTypeIdSearch.SelectedIndex == 5)
                {
                    TypeScale = -1;
                }
                else
                {
                    TypeScale = this.cbbTypeIdSearch.SelectedIndex;
                }

                DataTable objTableScale = this.objScale.getScaleSync(TypeScale, Keyword, this.dtpFrom.Value, this.dtpTo.Value, customerId, VehicleSearch,-1);
               
                double tmpTotalNumber = 0, tmpTotalMoney = 0;
                for (int i = 0; i < objTableScale.Rows.Count; i++)
                {
                    objTableScale.Rows[i]["CreateDay"] = DateTime.Parse(DateTime.Parse(objTableScale.Rows[i]["CreateDay"].ToString()).ToString("dd/MM/yyyy 00:00:00"));
                    tmpTotalNumber += double.Parse(objTableScale.Rows[i]["productNumber"].ToString());
                    tmpTotalMoney += double.Parse(objTableScale.Rows[i]["totalMoney"].ToString());
                }

                objTableScale.DefaultView.Sort = "CreateDay DESC, IndexInDay ASC";

                this.dgvScale.AutoGenerateColumns = false;
                this.dgvScale.AllowUserToAddRows = false;
                if (objTableScale != null)
                {
                    this.dgvScale.DataSource = objTableScale;
                }

               
            }
            catch
            {

            }
        }
        #endregion

        #region sync

        // 1. Tùy chỉnh text/biểu tượng hiển thị cho từng dòng
        private void dgvScale_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvScale.Rows[e.RowIndex];
            var statusValue = row.Cells["colSyncStatus"].Value;
            int status = statusValue != null ? Convert.ToInt32(statusValue) : 0;

            // Xử lý cột Trạng thái (colSyncStatus)
            if (dgvScale.Columns[e.ColumnIndex].Name == "colSyncStatus")
            {
                if (status == 2)
                {
                    e.Value = "Đã đồng bộ";
                    e.CellStyle.ForeColor = Color.Green;
                }
                else
                {
                    e.Value = "Chưa đồng bộ";
                    e.CellStyle.ForeColor = Color.Red;
                }
                e.FormattingApplied = true;
            }

            // Xử lý cột Thao tác/Button (colSyncAction)
            if (dgvScale.Columns[e.ColumnIndex].Name == "colSyncAction")
            {
                if (status == 2)
                {
                    // Đã đồng bộ -> Chữ xám / Nền nhạt (để chìm xuống, tạo cảm giác đã hoàn thành)
                    e.Value = "Đã đồng bộ";
                    e.CellStyle.ForeColor = Color.Gray;
                    e.CellStyle.BackColor = Color.LightGray;
                    e.CellStyle.SelectionBackColor = Color.LightGray; // Giữ màu khi click/chọn dòng
                }
                else
                {
                    // Chưa đồng bộ -> Chữ xanh / Nền trắng (hoặc xanh nhạt để nổi bật)
                    e.Value = "🔄 Đồng bộ";
                    e.CellStyle.ForeColor = Color.DarkBlue;
                    e.CellStyle.BackColor = Color.LightCyan;
                    e.CellStyle.SelectionBackColor = Color.LightCyan;
                }
                e.FormattingApplied = true;
            }
        }

        // 2. Chỉ cho phép click khi chưa đồng bộ
        private void dgvScale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvScale.Columns[e.ColumnIndex].Name == "colSyncAction")
            {
                var row = dgvScale.Rows[e.RowIndex];
                var statusValue = row.Cells["colSyncStatus"].Value;
                var TypeId = row.Cells["dgvScaleTypeId"].Value.ToString();
                int status = statusValue != null ? Convert.ToInt32(statusValue) : 0;

                // Nếu đã đồng bộ (status == 2) thì bỏ qua, không làm gì cả
                if (status == 2 || TypeId != "1") return;

                // Lấy ID bản ghi để đồng bộ
                int recordId = Convert.ToInt32(row.Cells["dgvScaleId"].Value);

                // Gọi hàm Update DB
                bool isSuccess = SyncToDatabase(recordId);

                if (isSuccess)
                {
                    // Đổi trạng thái trong ô thành 2
                    row.Cells["colSyncStatus"].Value = 2;

                    // Vẽ lại dòng để tự động ẩn nút đồng bộ vừa nhấn
                    dgvScale.InvalidateRow(e.RowIndex);

                    MessageBox.Show("Đồng bộ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // 3. Hàm giả lập xử lý DB (Thay thế bằng code SQL/API thực tế của bạn)
        private bool SyncToDatabase(int scaleId)
        {
            try
            { 
                 var trace = this.objScale.SyncToServer(scaleId);
                if (trace != "OK")
                {
                    MessageBox.Show(trace, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                // UPDATE TenBang SET SyncStatus = 2 WHERE Id = id
                return true;
            }
    catch (Exception ex)
            {
                MessageBox.Show("Lỗi đồng bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region method dgvScale_CellEnter
        private void dgvScale_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.scaleId = int.Parse(this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleId"].Value.ToString());
            //if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleProductNumber"].Value.ToString() != "0")
            //{
            //    this.btnPrintBill.Enabled = true;
            //}
            //else
            //{
            //    this.btnPrintBill.Enabled = false;
            //}

            if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleTypeId"].Value.ToString() == "0" || this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleTypeId"].Value.ToString() == "1")
            {
                if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleProductNumber"].Value.ToString() != "0")
                {
                    this.btnPrintBill.Enabled = true;
                }
                else
                {
                    this.btnPrintBill.Enabled = false;
                }
            }
            else
            {
                this.btnPrintBill.Enabled = true;
            }

        }
        #endregion

        #region method setDataToCustomerCollection
        private void setDataToCustomerCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            this.txtKeyword.AutoCompleteMode = AutoCompleteMode.Suggest;
            this.txtKeyword.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.objTableCustomer = this.objCustomer.getCustomer();
            for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
            {
                auto1.Add(this.objTableCustomer.Rows[i]["name"].ToString());
            }

            this.txtKeyword.AutoCompleteCustomSource = auto1;
        }
        #endregion

        #region method frmScaleRepHistoryOffline_KeyDown
        private void frmScaleRepHistoryOffline_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnSearch_Click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.getScaleData(this.txtKeyword.Text.Trim(),this.CustomerId, this.txtVehicleSearch.Text);
        }
        #endregion

        #region method btnPrintReport_Click
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            string TypeScale = "Hình thức cân: Tất cả";

            if (this.cbbTypeIdSearch.SelectedIndex == 5)
            {
                TypeScale = "Hình thức cân: Tất cả";
            }
            else
            {
                TypeScale = "Hình thức cân: "+this.cbbTypeIdSearch.SelectedIndex.ToString().Replace("0","Nhập hàng").Replace("1", "Xuất hàng").Replace("2", "Dịch vụ").Replace("3", "Trung chuyển").Replace("4", "Khác");
            }

            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.TypeScale = TypeScale;
            objfrmReportsView.ReportName = "ReportsScaleRepHistory";
            objfrmReportsView.objTableReportsGatRepInOut = (DataTable)this.dgvScale.DataSource;
            objfrmReportsView.ThoiGian = "Từ ngày " + this.dtpFrom.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpTo.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ShowDialog();
        }
        #endregion

        #region method cbbTypeIdSearch_SelectedIndexChanged
        private void cbbTypeIdSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.getScaleData(this.txtKeyword.Text.Trim(),this.CustomerId, this.txtVehicleSearch.Text);
        }
        #endregion

        #region method btnClose_Click_1
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnFindPartner_Click
        private void btnFindPartner_Click(object sender, EventArgs e)
        {
            frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            objfrmSelectPartner.ShowDialog();
            if (objfrmSelectPartner.objCustomerOffline.id > 0)
            {
                this.CustomerId = objfrmSelectPartner.objCustomerOffline.id;
                this.txtKeyword.Text = objfrmSelectPartner.objCustomerOffline.name;
                this.getScaleData(this.txtKeyword.Text.Trim(), this.CustomerId, this.txtVehicleSearch.Text);
            }
        }
        #endregion

        #region method txtVehicleSearch_KeyDown
        private void txtVehicleSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnSearch.PerformClick();
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            var objTableScale = (DataTable)this.dgvScale.DataSource;
            for (int i = 0; i < objTableScale.Rows.Count; i++)
            {
                btnSync.Enabled = false;
                try
                {
                    if(objTableScale.Rows[i]["SyncStatus"].ToString() == "2" || objTableScale.Rows[i]["TypeId"].ToString() != "1")
                    {
                        continue; // Bỏ qua các bản ghi đã đồng bộ
                    }
                    var scaleId = Int32.Parse(objTableScale.Rows[i]["id"]?.ToString());
                    this.objScale.SyncToServer(scaleId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đồng bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSync.Enabled = false;
                    return;
                }

            }
            this.getScaleData(this.txtKeyword.Text.Trim(), this.CustomerId, this.txtVehicleSearch.Text);
            MessageBox.Show("Đồng bộ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSync.Enabled = true;
            Cursor.Current = Cursors.Default;
        }
        #endregion

        #region method txtKeyword_KeyDown
        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtKeyword.Text.Trim() != "")
            {
                for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
                {
                    if (this.objTableCustomer.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtKeyword.Text.Trim().ToUpper())
                    {
                        this.CustomerId = int.Parse(this.objTableCustomer.Rows[i]["id"].ToString().Trim());
                        this.getScaleData(this.txtKeyword.Text.Trim(), this.CustomerId, this.txtVehicleSearch.Text);
                    }
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                this.btnSearch.PerformClick();
            }    
        }
        #endregion

        #region method btnPrintBill_Click
        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.ReportName = Common.getScaleBillType(Common.ScaleBillType);// Common.ScaleBillType.ToString().Replace("0", "ScaleBillA5").Replace("1", "ScaleBillA5_P").Replace("2", "ScaleBillA4").Replace("3", "ScaleBillA4NoImg").Replace("3", "ScaleBillA4NoImg").Replace("5", "ScaleBillA5_PService").Replace("4", "ScaleBillA5Service");
            objfrmReportsView.SoPhieu = this.scaleId.ToString();
            if (this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString() != "")
            {
                objfrmReportsView.SoPhieuTheoNgay = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString();
            }
            objfrmReportsView.ThoiGianCanLan1 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            objfrmReportsView.ThoiGianCanLan2 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeOut"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            objfrmReportsView.TenKhachHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmReportsView.DiaChi = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmReportsView.SoDienThoai = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();
            objfrmReportsView.BienSoXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            objfrmReportsView.LaiXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();
            objfrmReportsView.HangHoa = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            objfrmReportsView.DonViTinh = "Kg";
            objfrmReportsView.TrongLuongCanLan1 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString();
            objfrmReportsView.TrongLuongCanLan2 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString();
            objfrmReportsView.KhoiLuongHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString();
            objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            objfrmReportsView.DonGia = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString();
            objfrmReportsView.ThanhTien = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString();
            objfrmReportsView.ShowDialog();
        }
        #endregion
    }
}
