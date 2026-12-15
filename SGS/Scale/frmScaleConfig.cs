using SGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS
{
    public partial class frmScaleConfig : Form
    {
        private ConfigXML objConfigXML = new ConfigXML();
        public frmScaleConfig()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveCom_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("PortName", this.cbbComPort.Text);
                objConfigXML.UpdateKey("BaudRate", this.cbbBaudRate.Text);
                objConfigXML.UpdateKey("Parity", this.cbbParity.Text);
                objConfigXML.UpdateKey("DataBits", this.cbbDataBits.Text);
                objConfigXML.UpdateKey("StopBits", this.cbbStopBits.Text);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmScaleConfig_Load(object sender, EventArgs e)
        {
            try
            {
                this.cbbComPort.Text = this.objConfigXML.GetKey("PortName");
                this.cbbBaudRate.Text = this.objConfigXML.GetKey("BaudRate");
                this.cbbParity.Text = this.objConfigXML.GetKey("Parity");
                this.cbbDataBits.Text = this.objConfigXML.GetKey("DataBits");
                this.cbbStopBits.Text = this.objConfigXML.GetKey("StopBits");

                this.ckbUseBarrrier.Checked = bool.Parse(this.objConfigXML.GetKey("UseBarrrier"));
                this.txtBarrierIp01.Text = this.objConfigXML.GetKey("BarrierIp01");
                this.txtBarrierPort01.Text = this.objConfigXML.GetKey("BarrierPort01");
                
                this.txtBarrierIp02.Text = this.objConfigXML.GetKey("BarrierIp02");
                this.txtBarrierPort02.Text = this.objConfigXML.GetKey("BarrierPort02");

                this.ckbUseCamera.Checked = bool.Parse(this.objConfigXML.GetKey("UseCamera"));
                this.txtCameraUrl1.Text = this.objConfigXML.GetKey("CameraUrl1");
                this.txtCameraUser1.Text = this.objConfigXML.GetKey("CameraUser1");
                this.txtCameraPassword1.Text = this.objConfigXML.GetKey("CameraPassword1");
                this.txtCameraChannel1.Text = this.objConfigXML.GetKey("CameraChannel1");

                this.txtCameraUrl2.Text = this.objConfigXML.GetKey("CameraUrl2");
                this.txtCameraUser2.Text = this.objConfigXML.GetKey("CameraUser2");
                this.txtCameraPassword2.Text = this.objConfigXML.GetKey("CameraPassword2");
                this.txtCameraChannel2.Text = this.objConfigXML.GetKey("CameraChannel2");

                this.txtCameraLicensePlateUrl1.Text = this.objConfigXML.GetKey("CameraLicensePlateUrl1");
                this.txtCameraLicensePlateUser1.Text = this.objConfigXML.GetKey("CameraLicensePlateUser1");
                this.txtCameraLicensePlatePassword1.Text = this.objConfigXML.GetKey("CameraLicensePlatePassword1");
                this.txtCameraLicensePlateChannel1.Text = this.objConfigXML.GetKey("CameraLicenseChannel1");

                this.txtCameraLicensePlateUrl2.Text = this.objConfigXML.GetKey("CameraLicensePlateUrl2");
                this.txtCameraLicensePlateUser2.Text = this.objConfigXML.GetKey("CameraLicensePlateUser2");
                this.txtCameraLicensePlatePassword2.Text = this.objConfigXML.GetKey("CameraLicensePlatePassword2");
                this.txtCameraLicensePlateChannel2.Text = this.objConfigXML.GetKey("CameraLicenseChannel2");

                this.ckbUseCard.Checked = bool.Parse(this.objConfigXML.GetKey("UseCard"));
                this.txtCardIp01.Text = this.objConfigXML.GetKey("CardIp01");
                this.txtCardPort01.Text = this.objConfigXML.GetKey("CardPort01");

                this.txtCardIp02.Text = this.objConfigXML.GetKey("CardIp02");
                this.txtCardPort02.Text = this.objConfigXML.GetKey("CardPort02");

                this.ckbUseSensor.Checked = bool.Parse(this.objConfigXML.GetKey("UseSensor"));
                this.txtSensorIp01.Text = this.objConfigXML.GetKey("SensorIp01");
                this.txtSensorPort01.Text = this.objConfigXML.GetKey("SensorPort01");

                this.txtSensorIp02.Text = this.objConfigXML.GetKey("SensorIp02");
                this.txtSensorPort02.Text = this.objConfigXML.GetKey("SensorPort02");

                this.txtSensorIp03.Text = this.objConfigXML.GetKey("SensorIp03");
                this.txtSensorPort03.Text = this.objConfigXML.GetKey("SensorPort03");

                this.txtSensorIp04.Text = this.objConfigXML.GetKey("SensorIp04");
                this.txtSensorPort04.Text = this.objConfigXML.GetKey("SensorPort04");

                this.ckbUseLamp.Checked = bool.Parse(this.objConfigXML.GetKey("UseLamp"));
                this.txtLampIp01.Text = this.objConfigXML.GetKey("LampIp01");
                this.txtLampPort01.Text = this.objConfigXML.GetKey("LampPort01");

                this.txtLampIp02.Text = this.objConfigXML.GetKey("LampIp02");
                this.txtLampPort02.Text = this.objConfigXML.GetKey("LampPort02");

                this.ckbUseSpeak.Checked = bool.Parse(this.objConfigXML.GetKey("UseSpeak"));
                this.txtSpeakIp01.Text = this.objConfigXML.GetKey("SpeakIp01");
                this.txtSpeakPort01.Text = this.objConfigXML.GetKey("SpeakPort01");

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveCamera_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("CameraUrl1", this.txtCameraUrl1.Text);
                objConfigXML.UpdateKey("CameraUser1", this.txtCameraUser1.Text);
                objConfigXML.UpdateKey("CameraPassword1", this.txtCameraPassword1.Text);
                objConfigXML.UpdateKey("CameraChannel1", this.txtCameraChannel1.Text);


                objConfigXML.UpdateKey("CameraUrl2", this.txtCameraUrl2.Text);
                objConfigXML.UpdateKey("CameraUser2", this.txtCameraUser2.Text);
                objConfigXML.UpdateKey("CameraPassword2", this.txtCameraPassword2.Text);
                objConfigXML.UpdateKey("CameraChannel2", this.txtCameraChannel2.Text);

                objConfigXML.UpdateKey("CameraLicensePlateUrl1", this.txtCameraLicensePlateUrl1.Text);
                objConfigXML.UpdateKey("CameraLicensePlateUser1", this.txtCameraLicensePlateUser1.Text);
                objConfigXML.UpdateKey("CameraLicensePlatePassword1", this.txtCameraLicensePlatePassword1.Text);
                objConfigXML.UpdateKey("CameraLicenseChannel1", this.txtCameraLicensePlateChannel1.Text);

                objConfigXML.UpdateKey("CameraLicensePlateUrl2", this.txtCameraLicensePlateUrl2.Text);
                objConfigXML.UpdateKey("CameraLicensePlateUser2", this.txtCameraLicensePlateUser2.Text);
                objConfigXML.UpdateKey("CameraLicensePlatePassword2", this.txtCameraLicensePlatePassword2.Text);
                objConfigXML.UpdateKey("CameraLicenseChannel2", this.txtCameraLicensePlateChannel2.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveCard_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("CardIp01", this.txtCardIp01.Text);
                objConfigXML.UpdateKey("CardPort01", this.txtCardPort01.Text);

                objConfigXML.UpdateKey("CardIp02", this.txtCardIp02.Text);
                objConfigXML.UpdateKey("CardPort02", this.txtCardPort02.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveSensor_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("SensorIp01", this.txtSensorIp01.Text);
                objConfigXML.UpdateKey("SensorPort01", this.txtSensorPort01.Text);

                objConfigXML.UpdateKey("SensorIp02", this.txtSensorIp02.Text);
                objConfigXML.UpdateKey("SensorPort02", this.txtSensorPort02.Text);

                objConfigXML.UpdateKey("SensorIp03", this.txtSensorIp03.Text);
                objConfigXML.UpdateKey("SensorPort03", this.txtSensorPort03.Text);

                objConfigXML.UpdateKey("SensorIp04", this.txtSensorIp04.Text);
                objConfigXML.UpdateKey("SensorPort04", this.txtSensorPort04.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveBarrier_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("BarrierIp01", this.txtBarrierIp01.Text);
                objConfigXML.UpdateKey("BarrierPort01", this.txtBarrierPort01.Text);

                objConfigXML.UpdateKey("BarrierIp02", this.txtBarrierIp02.Text);
                objConfigXML.UpdateKey("BarrierPort02", this.txtBarrierPort02.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveLamp_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("LampIp01", this.txtLampIp01.Text);
                objConfigXML.UpdateKey("LampPort01", this.txtLampPort01.Text);

                objConfigXML.UpdateKey("LampIp02", this.txtLampIp02.Text);
                objConfigXML.UpdateKey("LampPort02", this.txtLampPort02.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveSpeak_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("SpeakIp01", this.txtSpeakIp01.Text);
                objConfigXML.UpdateKey("SpeakPort01", this.txtSpeakPort01.Text);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmScaleConfig_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void frmScaleConfig_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void ckbUseBarrrier_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseBarrrier.Enabled = this.ckbUseBarrrier.Checked;
            objConfigXML.UpdateKey("UseBarrrier", this.ckbUseBarrrier.Checked.ToString());
            Common.S_UseBarrrier = this.ckbUseBarrrier.Checked;
        }

        private void ckbUseCamera_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseCamera.Enabled = this.ckbUseCamera.Checked;
            objConfigXML.UpdateKey("UseCamera", this.ckbUseCamera.Checked.ToString());
            Common.S_UseBarrrier = this.ckbUseBarrrier.Checked;
        }

        private void ckbUseCard_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseCard.Enabled = this.ckbUseCard.Checked;
            objConfigXML.UpdateKey("UseCard", this.ckbUseCard.Checked.ToString());
            Common.S_UseCard = this.ckbUseCard.Checked;
        }

        private void ckbUseSensor_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseSensor.Enabled = this.ckbUseSensor.Checked;
            objConfigXML.UpdateKey("UseSensor", this.ckbUseSensor.Checked.ToString());
            Common.S_UseSensor = this.ckbUseSensor.Checked;
        }

        private void ckbUseLamp_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseLamp.Enabled = this.ckbUseLamp.Checked;
            objConfigXML.UpdateKey("UseLamp", this.ckbUseLamp.Checked.ToString());
            Common.S_UseLamp = this.ckbUseLamp.Checked;
        }

        private void ckbUseSpeak_CheckedChanged(object sender, EventArgs e)
        {
            this.grbUseSpeak.Enabled = this.ckbUseSpeak.Checked;
            objConfigXML.UpdateKey("UseSpeak", this.ckbUseSpeak.Checked.ToString());
            Common.S_UseSpeak = this.ckbUseSpeak.Checked;
        }
    }
}
