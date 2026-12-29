using Microsoft.Reporting.WinForms;
using QRCoder;
using SGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Reports
{
    public partial class frmReportsView : Form
    {
        #region declare objects
        public string ReportName = "";

        public string SoPhieu = "", SoPhieuTheoNgay = "", ThoiGianCanLan1 = "", ThoiGianCanLan2 = "", TenKhachHang = "", DiaChi = "", SoDienThoai = "", BienSoXe = "", LaiXe = "", HangHoa = "", DonViTinh = "",
        TrongLuongCanLan1 = "", TrongLuongCanLan2 = "", KhoiLuongHang = "", Exchange = "", DonGia = "", ThanhTien = "", TapChat = "", GhiChu = "", KieuCan = "", Proportion = "", NgayCan = "", DVKT="";

        public string ThoiGian = "", image1 = "", image2 = "", image3 = "", image4 = "", image5 = "", image6 = "", ChuChim = "";

        public string TypeScale = "";

        public string DayCreate = "", FullName = "", Address = "", Note = "", Money = "", MoneyWord = "", BillCode = "", TopSeal = "";

        public DataTable objTableReportsGatRepInOut;

        private SGS.Models.Scale objScale = new Models.Scale();
        private SGS.Models.Scale_Offline objScale_Offline = new Models.Scale_Offline();
        public bool PrintNotView = false;
        #endregion

        #region method frmReportsView
        public frmReportsView()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmReportsView_Load
        private void frmReportsView_Load(object sender, EventArgs e)
        {
            if (Common.userName == "haidang")
            {
                if (ReportName == "ScaleBillA4_6Img") ReportName = "ScaleBillA4_6Img_haidang";
            }
            switch (ReportName)
            {
                #region ScaleBillA4
                case "ScaleBillA4":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA4.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                       
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 =  objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 =   objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image3 =   objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image4 =  objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieuTheoNgay+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                           // new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang",this.KhoiLuongHang),
                           new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                // ScaleBillA4_M3

                #region ScaleBillA4_M3
                case "ScaleBillA4_M3":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA4_M3.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                   
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 = objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 = objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image3 = objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image4 = objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }
                        var productNumber = Math.Abs(double.Parse(this.TrongLuongCanLan1) - double.Parse(this.TrongLuongCanLan2));
                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieuTheoNgay+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", this.KhoiLuongHang)),
                            new Microsoft.Reporting.WinForms.ReportParameter("Exchange",this.Exchange),
                           new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA4_6anh_M3
                case "ScaleBillA4_6anh_M3":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA4_6anh_M3.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                         
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 = objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 = objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim() != "")
                            {
                                this.image3 = objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image4 = objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image5 = objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image5 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim() != "")
                            {
                                this.image6 = objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim();
                            }
                            else
                            {
                                this.image6 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null, imageUri5 = null, imageUri6 = null, chuChimUri = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        if (image5 != "")
                        {
                            imageUri5 = new Uri(image5);
                        }

                        if (image6 != "")
                        {
                            imageUri6 = new Uri(image6);
                        }

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }
                        var productNumber = Math.Abs(double.Parse(this.TrongLuongCanLan1) - double.Parse(this.TrongLuongCanLan2));
                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieuTheoNgay+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", this.KhoiLuongHang)),
                            new Microsoft.Reporting.WinForms.ReportParameter("Exchange",this.Exchange),
                             new Microsoft.Reporting.WinForms.ReportParameter("TyTrong",this.Proportion),
                              new Microsoft.Reporting.WinForms.ReportParameter("TopSeal",this.TopSeal),
                           new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image5", imageUri5.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image6", imageUri6.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("DVKT", this.DVKT)

                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA4_6Img
                case "ScaleBillA4_6Img":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA4_6Img.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                      
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 = objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 = objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim() != "")
                            {
                                this.image3 = objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image4 = objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image5 = objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image5 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim() != "")
                            {
                                this.image6 = objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim();
                            }
                            else
                            {
                                this.image6 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null, imageUri5 = null, imageUri6 = null, chuChimUri = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        if (image5 != "")
                        {
                            imageUri5 = new Uri(image5);
                        }

                        if (image6 != "")
                        {
                            imageUri6 = new Uri(image6);
                        }

                        this.ChuChim = Application.StartupPath + "\\WM.JPG";
                        chuChimUri = new Uri(this.ChuChim);

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        if (this.TrongLuongCanLan2 != "0")
                        {
                            Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                           {
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                                new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image5", imageUri5.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image6", imageUri6.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri)
                           };
                            this.reportViewer1.LocalReport.EnableExternalImages = true;
                            this.reportViewer1.LocalReport.SetParameters(rParmas);
                        }
                        else
                        {
                            Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                               {
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                                     new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1)) + " Kg"),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image5", imageUri5.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image6", imageUri6.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri)
                               };
                            this.reportViewer1.LocalReport.EnableExternalImages = true;
                            this.reportViewer1.LocalReport.SetParameters(rParmas);
                        }


                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA4_6Img_haidang
                case "ScaleBillA4_6Img_haidang":
                    {
                        string code = this.TenKhachHang;

                        QRCodeGenerator qrGenerator = new QRCodeGenerator();

                        // Create QR code
                        QRCoder.QRCodeData qrCodeData = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
                        var qrCode = new QRCoder.QRCode(qrCodeData);

                        // Chuyển QR code thành hình ảnh Bitmap
                        Bitmap qrBitmap = qrCode.GetGraphic(20);

                        // Chuyển Bitmap thành mảng byte
                        byte[] qrCodeBytes;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            qrCodeBytes = ms.ToArray();
                        }

                        var qrCode64 = Convert.ToBase64String(qrCodeBytes);
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA4_6Img_haidang.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                        
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 = objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 = objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim() != "")
                            {
                                this.image3 = objTableImageOfScaleBill.Rows[0]["Img13"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image4 = objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image5 = objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image5 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim() != "")
                            {
                                this.image6 = objTableImageOfScaleBill.Rows[0]["Img23"].ToString().Trim();
                            }
                            else
                            {
                                this.image6 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null, imageUri5 = null, imageUri6 = null, chuChimUri = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        if (image5 != "")
                        {
                            imageUri5 = new Uri(image5);
                        }

                        if (image6 != "")
                        {
                            imageUri6 = new Uri(image6);
                        }

                        this.ChuChim = Application.StartupPath + "\\WM.JPG";
                        chuChimUri = new Uri(this.ChuChim);

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        if (this.TrongLuongCanLan2 != "0")
                        {
                            Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                           {
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang)) + " Kg"),
                                new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                                new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image5", imageUri5.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("Image6", imageUri6.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                                new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri),
                                new Microsoft.Reporting.WinForms.ReportParameter("QRTenKhachHang",  qrCode64),
                           };
                            this.reportViewer1.LocalReport.EnableExternalImages = true;
                            this.reportViewer1.LocalReport.SetParameters(rParmas);
                        }
                        else
                        {
                            Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                               {
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                                     new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1)) + " Kg"),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", " "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                                    new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image5", imageUri5.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("Image6", imageUri6.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                                    new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri),
                                    new Microsoft.Reporting.WinForms.ReportParameter("QRTenKhachHang",  qrCode64),
                               };
                            this.reportViewer1.LocalReport.EnableExternalImages = true;
                            this.reportViewer1.LocalReport.SetParameters(rParmas);
                        }


                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA4NoImg
                case "ScaleBillA4NoImg":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports._ScaleBillA4NoImg.rdlc";

                        Uri chuChimUri = null;

                        this.ChuChim = Application.StartupPath + "\\WM.JPG";
                        chuChimUri = new Uri(this.ChuChim);

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }
                        double w1 = double.TryParse(this.TrongLuongCanLan1, out double val1) ? val1 : 0;
                        double w2 = double.TryParse(this.TrongLuongCanLan2, out double val2) ? val2 : 0;

                        // 2. Phân loại Khối lượng Tổng (Lớn hơn) và Khối lượng Bì (Nhỏ hơn)
                        double tongWeight = Math.Max(w1, w2); // Giá trị lớn nhất -> KL Tổng
                        double biWeight = Math.Min(w1, w2);   // Giá trị nhỏ nhất -> KL Bì

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", biWeight) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", tongWeight) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang)) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                           new Microsoft.Reporting.WinForms.ReportParameter("TyTrong",this.Proportion),
                           new Microsoft.Reporting.WinForms.ReportParameter("Exchange",this.Exchange),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                      //      new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }
                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA4NoImg1
                case "ScaleBillA4NoImg1":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports._ScaleBillA4NoImg1.rdlc";

                        Uri chuChimUri = null;

                        this.ChuChim = Application.StartupPath + "\\WM.JPG";
                        chuChimUri = new Uri(this.ChuChim);

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }
                        double w1 = double.TryParse(this.TrongLuongCanLan1, out double val1) ? val1 : 0;
                        double w2 = double.TryParse(this.TrongLuongCanLan2, out double val2) ? val2 : 0;

                        // 2. Phân loại Khối lượng Tổng (Lớn hơn) và Khối lượng Bì (Nhỏ hơn)
                        double tongWeight = Math.Max(w1, w2); // Giá trị lớn nhất -> KL Tổng
                        double biWeight = Math.Min(w1, w2);   // Giá trị nhỏ nhất -> KL Bì

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", biWeight) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", tongWeight) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang)) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                           new Microsoft.Reporting.WinForms.ReportParameter("TyTrong",this.Proportion),
                           new Microsoft.Reporting.WinForms.ReportParameter("Exchange",this.Exchange),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                      //      new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }
                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion
                #region InKimScaleBillA4NoImg
                case "InKimScaleBillA4NoImg":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports._InKimScaleBillA4NoImg.rdlc";

                        Uri chuChimUri = null;

                        this.ChuChim = Application.StartupPath + "\\WM.JPG";
                        chuChimUri = new Uri(this.ChuChim);

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1 ?? "0")) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2  ?? "0")) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang == "" ? "0" : this.KhoiLuongHang)) + " Kg"),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("GhiChu", this.GhiChu+" "),
                      //      new Microsoft.Reporting.WinForms.ReportParameter("KieuCan", this.KieuCan+" "),
                       //     new Microsoft.Reporting.WinForms.ReportParameter("ChuChim", chuChimUri.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }
                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA5
                case "ScaleBillA5":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5.rdlc";

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }


                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:#,##0.00}", double.Parse(this.KhoiLuongHang))),
                           // new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion
                #region ScaleBillA5_2Lien
                case "ScaleBillA5_2Lien":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5_2Lien.rdlc";

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }
                        var sotien = 0.0; Double.TryParse(this.ThanhTien, out sotien);
                        var tienbangchu = Common.changeNumberToWord(sotien);

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:#,##0.00}", double.Parse(this.KhoiLuongHang))),
                           // new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoTienBangChu", $"(Bằng chữ: {tienbangchu})"),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion
                #region ScaleBillA5_M3
                case "ScaleBillA5_M3":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5_M3.rdlc";

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }


                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("NgayCan",  this.NgayCan),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:#,##0}", double.Parse(this.KhoiLuongHang))),
                           // new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                                new Microsoft.Reporting.WinForms.ReportParameter("TyTrong",this.Proportion),
                           new Microsoft.Reporting.WinForms.ReportParameter("Exchange",this.Exchange),
                           new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")

                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA5_P
                case "ScaleBillA5_P":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5_P.rdlc";

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }


                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                         //   new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", string.Format("{0:#,##0}", double.Parse(this.DonGia))+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", string.Format("{0:#,##0}", double.Parse(this.ThanhTien))+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA5Service
                case "ScaleBillA5Service":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5Service.rdlc";

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA5_PService
                case "ScaleBillA5_PService":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5_PService.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", string.Format("{0:#,##0}", double.Parse(this.DonGia))+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", string.Format("{0:#,##0}", double.Parse(this.ThanhTien))+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ReportsScaleDebt
                case "ReportsScaleDebt":
                    {
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ReportsScaleDebt.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGian", this.ThoiGian+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportsScaleDebt";
                        datasource.Value = this.objTableReportsGatRepInOut;
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ReportsScaleRepHistory
                case "ReportsScaleRepHistory":
                    {
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ReportsScaleRepHistory.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TotalCount", this.objTableReportsGatRepInOut.Rows.Count + " chuyến"),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGian", this.ThoiGian+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TypeScale", this.TypeScale+" "),
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportsScaleRepHistory";
                        datasource.Value = this.objTableReportsGatRepInOut;
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion
                #region ReportsScaleRepHistory
                case "ReportsScaleRaw":
                    {
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ReportsScaleRaw.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TotalCount", this.objTableReportsGatRepInOut.Rows.Count + " chuyến"),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGian", this.ThoiGian+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TypeScale", this.TypeScale+" "),
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportsScaleRepHistory";
                        datasource.Value = this.objTableReportsGatRepInOut;
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ReportsGatRepInOut
                case "ReportsGatRepInOut":
                    {
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ReportsGatRepInOut.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGian", this.ThoiGian+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportsGatRepInOut";
                        datasource.Value = this.objTableReportsGatRepInOut;
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillDebtA5
                case "ScaleBillDebtA5":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillDebtA5.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieu+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoTien", this.ThanhTien+" đ"),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoTienBangChu", "(Số tiền bằng chữ: "+Common.changeNumberToWord(double.Parse(this.ThanhTien))+") "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        //ReportDataSource datasource = new ReportDataSource();
                        //datasource.Name = "ReportBalancer1";
                        //this.reportViewer1.LocalReport.DataSources.Clear();
                        //this.reportViewer1.LocalReport.DataSources.Add(datasource);
                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillMoney
                case "ScaleBillMoney":
                    {
                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillMoney.rdlc";

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),
                           new Microsoft.Reporting.WinForms.ReportParameter("DayCreate", this.DayCreate + " "),
                           new Microsoft.Reporting.WinForms.ReportParameter("FullName", this.FullName + " "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Address", this.Address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Note", this.Note+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Money", string.Format("{0:#,##0}", double.Parse(this.Money)) +" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("MoneyWord", Common.changeNumberToWord(double.Parse(this.Money)) +" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BillCode", " "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" ")
                       };
                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region ScaleBillA5_ngang_2anh
                case "ScaleBillA5_ngang_2anh":
                    {
                        this.reportViewer1.PrinterSettings.Copies = Common.NumCopies;
                        this.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        this.reportViewer1.LocalReport.ReportEmbeddedResource = "SGS.Reports.ScaleBillA5_ngang_2anh.rdlc";

                        DataTable objTableImageOfScaleBill = new DataTable();

                         
                        {
                            objTableImageOfScaleBill = this.objScale_Offline.getImages(int.Parse(this.SoPhieu));

                            if (objTableImageOfScaleBill.Rows[0]["Img11"].ToString().Trim() != "")
                            {
                                this.image1 = objTableImageOfScaleBill.Rows[0]["Img11"].ToString();
                            }
                            else
                            {
                                this.image1 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img12"].ToString().Trim() != "")
                            {
                                this.image2 = objTableImageOfScaleBill.Rows[0]["Img12"].ToString();
                            }
                            else
                            {
                                this.image2 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim() != "")
                            {
                                this.image3 = objTableImageOfScaleBill.Rows[0]["Img21"].ToString().Trim();
                            }
                            else
                            {
                                this.image3 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }

                            if (objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim() != "")
                            {
                                this.image4 = objTableImageOfScaleBill.Rows[0]["Img22"].ToString().Trim();
                            }
                            else
                            {
                                this.image4 = Function_Offline.PATH_URL + "\\" + "NoImg.png";
                            }
                        }

                        Uri imageUri1 = null, imageUri2 = null, imageUri3 = null, imageUri4 = null;

                        if (image1 != "")
                        {
                            imageUri1 = new Uri(image1);
                        }

                        if (image2 != "")
                        {
                            imageUri2 = new Uri(image2);
                        }

                        if (image3 != "")
                        {
                            imageUri3 = new Uri(image3);
                        }

                        if (image4 != "")
                        {
                            imageUri4 = new Uri(image4);
                        }

                        string[] tmp = Common.companyName.Split('#');
                        string Subtitle = "";

                        if (tmp.Length > 1)
                        {
                            Common.companyName = tmp[0];
                            Subtitle = tmp[1];
                        }

                        Microsoft.Reporting.WinForms.ReportParameter[] rParmas = new Microsoft.Reporting.WinForms.ReportParameter[]
                       {
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyName", Common.companyName+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Subtitle", Subtitle+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyAddress", "Địa chỉ: "+Common.address+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("CompanyPhone", "Số điện thoại: "+Common.phone+" "),

                            new Microsoft.Reporting.WinForms.ReportParameter("SoPhieu", this.SoPhieuTheoNgay+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("SoPhieuTheoNgay", this.SoPhieuTheoNgay+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan1", this.ThoiGianCanLan1+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianCanLan2", this.ThoiGianCanLan2+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("TenKhachHang", this.TenKhachHang+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DiaChi", this.DiaChi+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("SoDienThoai", this.SoDienThoai+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("BienSoXe", this.BienSoXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("LaiXe", this.LaiXe+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("HangHoa", this.HangHoa+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonViTinh", this.DonViTinh+" "),
                             new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan1", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan1))),
                            new Microsoft.Reporting.WinForms.ReportParameter("TrongLuongCanLan2", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.TrongLuongCanLan2))),
                           // new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang", String.Format(CultureInfo.InvariantCulture, "{0:0,0}", double.Parse(this.KhoiLuongHang))),
                            new Microsoft.Reporting.WinForms.ReportParameter("KhoiLuongHang",this.KhoiLuongHang),
                           new Microsoft.Reporting.WinForms.ReportParameter("TapChat", this.TapChat),
                            new Microsoft.Reporting.WinForms.ReportParameter("DonGia", this.DonGia+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThanhTien", this.ThanhTien+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("ThoiGianIn", "In vào lúc "+DateTime.Now.ToString("HH:mm dd/MM/yyyy")+" "),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image1", imageUri1.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image2", imageUri2.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image3", imageUri3.AbsoluteUri),
                            new Microsoft.Reporting.WinForms.ReportParameter("Image4", imageUri4.AbsoluteUri)
                       };
                        this.reportViewer1.LocalReport.EnableExternalImages = true;

                        this.reportViewer1.LocalReport.SetParameters(rParmas);

                        ReportDataSource datasource = new ReportDataSource();
                        datasource.Name = "ReportBalancer1";
                        this.reportViewer1.LocalReport.DataSources.Clear();
                        this.reportViewer1.LocalReport.DataSources.Add(datasource);

                        if (this.PrintNotView)
                        {
                            this.reportViewer1.LocalReport.PrintToPrinter();
                            this.Close();
                        }

                        this.reportViewer1.RefreshReport();
                        this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                        this.reportViewer1.ZoomMode = ZoomMode.FullPage;
                        this.reportViewer1.ZoomPercent = 100;
                        break;
                    }
                #endregion

                #region default
                default:
                    {
                        break;
                    }
                    #endregion
            }

            this.reportViewer1.RefreshReport();
        }
        #endregion

        #region method frmReportsView_KeyDown
        private void frmReportsView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion
    }
}
