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
    public partial class frmScaleRepHistoryOffline : Form
    {
        #region declare objects
        private int scaleId = 0, currIndex = 0, CustomerId = -1;
        private SGS.Models.Scale_Offline objScale = new Models.Scale_Offline();
        private SGS.Models.Customer_Offline objCustomer = new Models.Customer_Offline();
        private DataTable objTableCustomer = new DataTable();
        #endregion

        #region method frmScaleRepHistoryOffline
        public frmScaleRepHistoryOffline()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmScaleRepHistoryOffline_Load
        private void frmScaleRepHistoryOffline_Load(object sender, EventArgs e)
        {
            this.cbbTypeIdSearch.SelectedIndex = 5;
            //if (Common.UseImpurity)
            //{
            //    this.dgvScale.Columns["productNumberKg"].DefaultCellStyle.Format = "N" + Common.configVal;
            //}
            //else
            //{
            //    this.dgvScale.Columns["productNumberKg"].DefaultCellStyle.Format = "N0";
            //}
            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day,0,0,0);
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

                DataTable objTableScale = this.objScale.getScale(TypeScale, Keyword, this.dtpFrom.Value, this.dtpTo.Value, customerId, VehicleSearch,2);
               
                double tmpTotalNumber = 0, tmpTotalMoney = 0, tmpTotalScale = 0, tmpTotalM3 = 0;
                for (int i = 0; i < objTableScale.Rows.Count; i++)
                {
                    objTableScale.Rows[i]["CreateDay"] = DateTime.Parse(DateTime.Parse(objTableScale.Rows[i]["CreateDay"].ToString()).ToString("dd/MM/yyyy 00:00:00"));
                    var productNumberItem = 0.0;  double.TryParse(objTableScale.Rows[i]["productNumber"]?.ToString(), out productNumberItem); tmpTotalNumber += productNumberItem;
                    var totalMoneyItem = 0.0;  double.TryParse(objTableScale.Rows[i]["totalMoney"]?.ToString(), out totalMoneyItem); tmpTotalMoney += totalMoneyItem;
                    var totalM3Item = 0.0;  double.TryParse(objTableScale.Rows[i]["exchange"]?.ToString(), out totalM3Item); tmpTotalM3 += totalM3Item;
                }
                tmpTotalScale = objTableScale.Rows.Count;
                objTableScale.DefaultView.Sort = "CreateDay DESC, IndexInDay ASC";

                this.dgvScale.AutoGenerateColumns = false;
                this.dgvScale.AllowUserToAddRows = false;
                if (objTableScale != null)
                {
                    this.dgvScale.DataSource = objTableScale;
                }

                if (tmpTotalMoney > 0)
                {
                    this.lblTotalMoney.Text = string.Format("{0:#,##0}", tmpTotalMoney);
                }
                else
                {
                    this.lblTotalMoney.Text = "0";
                }

                if (tmpTotalNumber > 0)
                {
                    this.lblTotalINumber.Text = string.Format("{0:#,##0}", tmpTotalNumber);
                }
                else
                {
                    this.lblTotalINumber.Text = "0";
                }

                if (tmpTotalM3 > 0)
                {
                    this.lblTotalM3.Text = string.Format("{0:#,##0.00}", tmpTotalM3);
                }
                else
                {
                    this.lblTotalM3.Text = "0";
                }

                if (tmpTotalScale > 0)
                {
                    this.lblTotalScale.Text = string.Format("{0:#,##0}", tmpTotalScale);
                }
                else
                {
                    this.lblTotalScale.Text = "0";
                }

            }
            catch
            {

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
            else if (e.KeyCode == Keys.F9)
            {
                this.btnPrintReport.PerformClick();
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

        private void btnPrintListScale_Click(object sender, EventArgs e)
        {
            string TypeScale = "Hình thức cân: Tất cả";

            if (this.cbbTypeIdSearch.SelectedIndex == 5)
            {
                TypeScale = "Hình thức cân: Tất cả";
            }
            else
            {
                TypeScale = "Hình thức cân: " + this.cbbTypeIdSearch.SelectedIndex.ToString().Replace("0", "Nhập hàng").Replace("1", "Xuất hàng").Replace("2", "Dịch vụ").Replace("3", "Trung chuyển").Replace("4", "Khác");
            }

            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.TypeScale = TypeScale;
            objfrmReportsView.ReportName = "ReportsScaleRaw";
            objfrmReportsView.objTableReportsGatRepInOut = (DataTable)this.dgvScale.DataSource;
            objfrmReportsView.ThoiGian = "Từ ngày " + this.dtpFrom.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpTo.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ShowDialog();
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
            //frmReportsView objfrmReportsView = new frmReportsView();
            //objfrmReportsView.ReportName = Common.getScaleBillType(Common.ScaleBillType);// Common.ScaleBillType.ToString().Replace("0", "ScaleBillA5").Replace("1", "ScaleBillA5_P").Replace("2", "ScaleBillA4").Replace("3", "ScaleBillA4NoImg").Replace("3", "ScaleBillA4NoImg").Replace("5", "ScaleBillA5_PService").Replace("4", "ScaleBillA5Service");
            //objfrmReportsView.SoPhieu = this.scaleId.ToString();
            //if (this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString() != "")
            //{
            //    objfrmReportsView.SoPhieuTheoNgay = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString();
            //}
            //objfrmReportsView.ThoiGianCanLan1 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            //objfrmReportsView.ThoiGianCanLan2 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeOut"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            //objfrmReportsView.TenKhachHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            //objfrmReportsView.DiaChi = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            //objfrmReportsView.SoDienThoai = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();
            //objfrmReportsView.BienSoXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            //objfrmReportsView.LaiXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();
            //objfrmReportsView.HangHoa = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            //objfrmReportsView.DonViTinh = "Kg";
            //objfrmReportsView.TrongLuongCanLan1 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString();
            //objfrmReportsView.TrongLuongCanLan2 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString();
            //objfrmReportsView.KhoiLuongHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString();
            //objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            //objfrmReportsView.DonGia = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString();
            //objfrmReportsView.ThanhTien = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString();
            //objfrmReportsView.ShowDialog();
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.PrintNotView = Common.PrintNotView;
            objfrmReportsView.ReportName = Common.getScaleBillType(Common.ScaleBillType);// Common.ScaleBillType.ToString().Replace("0", "ScaleBillA5").Replace("1", "ScaleBillA5_P").Replace("2", "ScaleBillA4").Replace("3", "ScaleBillA4NoImg").Replace("3", "ScaleBillA4NoImg").Replace("5", "ScaleBillA5_PService").Replace("4", "ScaleBillA5Service");


            //objfrmReportsView.ReportName = "ScaleBillA5_2Lien"; //test

            objfrmReportsView.SoPhieu = this.scaleId.ToString();
            if (this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString() != "")
            {
                var tiento = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString().Replace("0", "NH").Replace("1", "XH").Replace("2", "DV").Replace("3", "TC").Replace("4", "Loai4");
                objfrmReportsView.SoPhieuTheoNgay = $"{tiento}-" + this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString();
            }
       
            var proportion = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString();
            objfrmReportsView.ThoiGianCanLan1 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString()).ToString("HH: mm dd/MM/yyyy");
            objfrmReportsView.ThoiGianCanLan2 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeOut"].Value.ToString()).ToString("HH:mm dd/MM/yyyy");
            objfrmReportsView.TenKhachHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmReportsView.DiaChi = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmReportsView.SoDienThoai = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();
            objfrmReportsView.BienSoXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            objfrmReportsView.LaiXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();
            objfrmReportsView.HangHoa = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            objfrmReportsView.DonViTinh = proportion != "1" ? "M3" : "Kg";
            objfrmReportsView.GhiChu = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleNote"].Value.ToString();
            objfrmReportsView.KieuCan = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString().Replace("0", "Nhập").Replace("1", "Xuất").Replace("2", "Dich vụ").Replace("3", "Trung chuyển").Replace("4", "Khác");
            objfrmReportsView.TrongLuongCanLan1 = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString()));
            objfrmReportsView.TrongLuongCanLan2 = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString()));
            var test = double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString());
            //    objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString()));
            objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value?.ToString()));
            objfrmReportsView.Exchange = string.Format("{0:#,##0.00}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value?.ToString()));
            MessageBox.Show(objfrmReportsView.Exchange);
            objfrmReportsView.Proportion = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString();
            // objfrmReportsView.KhoiLuongHang = string.Format("{0:#.###}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString()));
            objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            objfrmReportsView.DonGia = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString()));
            objfrmReportsView.ThanhTien = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString()));  //dgvScaleProductMoney
          //  objfrmReportsView.NgayCan = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCreatedOn"].Value.ToString()).ToString("dd/MM/yyyy");
            string topSeal = string.IsNullOrWhiteSpace(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTopSeal"]?.Value?.ToString())
                             ? "+/+"
                             : this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTopSeal"]?.Value?.ToString();
            objfrmReportsView.TopSeal = topSeal;
            objfrmReportsView.ShowDialog();
        }
        #endregion
    }
}
