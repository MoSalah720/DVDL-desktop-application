using DVLD.Classes;
using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmDetainLicenseApplication : Form
    {
        private int _LicenseSelectedID = -1;
        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            lbDetainedDate.Text= clsFormat.DateToShort(DateTime.Now);
            lbCreatedByUser.Text=clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
             _LicenseSelectedID = obj;

            lbLicenseID.Text=_LicenseSelectedID.ToString();

            llShowNewLicenseInfo.Enabled = (_LicenseSelectedID != -1);

            if (_LicenseSelectedID==-1)
            {
                return;
            }
            
            if (ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.IsDetained)
            {
                MessageBox.Show("This license already detained", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetainLicense.Enabled = false;
                return;
            }

            btnDetainLicense.Enabled= true;
            txtFineFees.Focus();
            llShowNewLicenseInfo.Enabled= true;
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain this license","Confirm",MessageBoxButtons.YesNo)==DialogResult.No)
            {
                return;
            }

            clsDetainedLicense DetainLicense= new clsDetainedLicense();
            DetainLicense.LicenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
            DetainLicense.DetainedDate=DateTime.Now;
            DetainLicense.FineFees =Convert.ToDecimal(txtFineFees.Text);
            DetainLicense.CreatedByUserID = clsGlobal.CurrentUser.UsersID;

            if (!DetainLicense.Save())
            {
                MessageBox.Show("License Detain failed ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("License Detain Successfully ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Question);

            txtFineFees.Text = DetainLicense.FineFees.ToString();
            lbDetainID.Text = DetainLicense.DetainID.ToString();
            btnDetainLicense.Enabled= false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicenseInfo.Enabled = true;

        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Please enter the finefees");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

            if (!clsValidation.IsNumber(txtFineFees.Text))
            {
                errorProvider1.SetError(txtFineFees, "Invalid Number");

            }
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmShowDrivingLicenseInfo(_LicenseSelectedID);
            frm.ShowDialog();
        }
    }
}
