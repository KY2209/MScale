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
    public partial class frmScalePaymentOffline : Form
    {
        #region declare objects
        public CategoryPayment_Offline objCategoryPayment = new CategoryPayment_Offline();
        private List<CategoryPayment> objListCategoryPayment = new List<CategoryPayment>();
        private Payment objPayment = new Payment();
        private SGS.Models.Customer objCustomer = new Models.Customer();
        public SGS.Models.Bill_Offline objBill_Offline = new Models.Bill_Offline();
        public int id = 0, customerId = 0, scaleId = 0;
        private List<Customer> objListCustomer = new List<Customer>();
        public string statusCode = "";
        public int billId = 0;
        #endregion

        public frmScalePaymentOffline()
        {
            InitializeComponent();
        }

        private void frmScalePaymentOffline_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmScalePaymentOffline_Load(object sender, EventArgs e)
        {
            if (this.txtMoney.Text != "" && this.txtMoney.Text != "0")
            {
                this.btnPrint.Enabled = true;
            }
        }

        #region method setDataToCustomerCollection
        private void setDataToCustomerCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            txtCustomerName.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCustomerName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            DataTable objTableCustomer = this.objCustomer.getCustomer("", ref objListCustomer);
            for (int i = 0; i < objTableCustomer.Rows.Count; i++)
            {
                auto1.Add(objTableCustomer.Rows[i]["name"].ToString());
            }

            txtCustomerName.AutoCompleteCustomSource = auto1;
        }
        #endregion

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cbbTypeId_SelectedIndexChanged(object sender, EventArgs e)
        {
            int TypeId = -1;
            if (this.cbbTypeId.SelectedIndex != 0)
            {
                TypeId = this.cbbTypeId.SelectedIndex;
            }

            DataTable objTable = this.objCategoryPayment.getCategoryPayment(TypeId);
            this.cbbTypeCate.DataSource = objTable;
            this.cbbTypeCate.DisplayMember = "name";
            this.cbbTypeCate.ValueMember = "id";
        }

        private void txtCustomerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtCustomerName.Text.Trim() != "")
            {
                bool findItem = false;
                for (int i = 0; i < this.objListCustomer.Count; i++)
                {
                    if (this.objListCustomer[i].name.Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper())
                    {
                        findItem = true;
                        this.customerId = this.objListCustomer[i].id;
                        this.txtCustomerAddress.Text = this.objListCustomer[i].address;
                        this.txtPhone.Text = this.objListCustomer[i].phone;
                        break;
                    }
                }
                if (!findItem)
                {
                    this.customerId = 0;
                    this.txtCustomerAddress.Text = "";
                    this.txtPhone.Text = "";
                }
            }
        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            if (this.txtCustomerName.Text == "")
            {
                this.customerId = 0;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.btnAdd.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnPrint.Enabled = false;
        }

        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            objfrmSelectPartner.ShowDialog();
            if (objfrmSelectPartner.objCustomerOffline.id > 0)
            {
                this.customerId = objfrmSelectPartner.objCustomerOffline.id;
                this.txtCustomerName.Text = objfrmSelectPartner.objCustomerOffline.name;
                this.txtCustomerAddress.Text = objfrmSelectPartner.objCustomerOffline.address;

                //string fromDay = DateTime.Now.AddYears(-10).ToString("yyyy-MM-dd") + "T" + DateTime.Now.AddYears(-10).ToString("HH:mm:ss");
                //string toDay = DateTime.Now.ToString("yyyy-MM-dd") + "T" + DateTime.Now.ToString("HH:mm:ss");

                //DataTable objTableCustomerDebt = this.objCustomer.GetCustomerDebt("", fromDay,toDay,this.customerId);

                //double? dauky = 0;
                //double? notrongky = 0;
                //double? tratrongky = 0;

                //if (objTableCustomerDebt.Rows[0]["dauky"]?.ToString() != "")
                //{
                //    dauky = double.Parse(objTableCustomerDebt.Rows[0]["dauky"].ToString());
                //}
                
                //if (objTableCustomerDebt.Rows[0]["notrongky"].ToString() != "")
                //{
                //    notrongky = double.Parse(objTableCustomerDebt.Rows[0]["notrongky"].ToString());
                //}
                
                //if (objTableCustomerDebt.Rows[0]["tratrongky"].ToString() != "")
                //{
                //    tratrongky = double.Parse(objTableCustomerDebt.Rows[0]["tratrongky"].ToString());
                //}
                
                //this.txtDebt.Text = string.Format("{0:#,##0}", (dauky + notrongky - tratrongky));
            }
        }

        private void txtMoney_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtMoney_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (this.txtMoney.Text == "")
            //{
            //    this.txtMoney.Text = "0";
            //    this.txtMoney.SelectionStart = this.txtMoney.Text.Length;
            //}
            //try
            //{
            //    this.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.txtMoney.Text));
            //    this.txtMoney.SelectionStart = this.txtMoney.Text.Length;
            //}
            //catch
            //{
            //    this.txtMoney.Text = "0";
            //    this.txtMoney.SelectionStart = this.txtMoney.Text.Length;
            //}
        }

        private void txtMoney_Leave(object sender, EventArgs e)
        {
            if (this.txtMoney.Text == "")
            {
                this.txtMoney.Text = "0";
            }
            try
            {
                this.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.txtMoney.Text));
            }
            catch
            {
                this.txtMoney.Text = "0";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            //objfrmReportsView.PrintNotView = Common.PrintNotView;
            objfrmReportsView.FullName = this.txtCustomerName.Text;
            objfrmReportsView.Address = this.txtCustomerAddress.Text;
            objfrmReportsView.Note = this.txtNote.Text;
            objfrmReportsView.Money = this.txtMoney.Text;
            objfrmReportsView.DayCreate = this.dtpDayCreate.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ReportName = "ScaleBillMoney";
            objfrmReportsView.ShowDialog();
        }

        private void txtMoney_Enter(object sender, EventArgs e)
        {
            if (this.txtMoney.Text == "")
            {
                this.txtMoney.Text = "0";
            }
            try
            {
                this.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.txtMoney.Text));
            }
            catch
            {
                this.txtMoney.Text = "0";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.cbbTypeId.SelectedIndex == 0)
            {
                MessageBox.Show("Bạn chưa chọn thể loại phiếu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.cbbTypeCate.Items.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn khoản thu, chi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (double.Parse(this.txtMoney.Text) <= 0)
            {
                MessageBox.Show("Bạn chưa nhập số tiền thanh toán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.objBill_Offline.id = this.billId;
            this.objBill_Offline.code = "";
            this.objBill_Offline.scaleId = this.scaleId;
            this.objBill_Offline.typeId = this.cbbTypeId.SelectedIndex;
            this.objBill_Offline.typeCate = int.Parse(this.cbbTypeCate.SelectedValue.ToString());
            this.objBill_Offline.customerId = this.customerId;
            this.objBill_Offline.customerName = this.txtCustomerName.Text;
            this.objBill_Offline.customerAddress = this.txtCustomerAddress.Text;
            this.objBill_Offline.customerPhone = this.txtPhone.Text;
            this.objBill_Offline.money = float.Parse(this.txtMoney.Text);
            this.objBill_Offline.note = this.txtNote.Text;
            this.objBill_Offline.createBy = Common.userName;

            string msg = this.objBill_Offline.updateBill();
            if (msg == "OK")
            {
                this.statusCode = "OK";
                this.btnPrint.Enabled = true;
                this.btnSave.Enabled = false;
                this.btnCancel.Enabled = false;
            }
            else
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
