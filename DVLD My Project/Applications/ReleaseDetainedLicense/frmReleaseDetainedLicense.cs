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
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _LicenseID = -1;
        private int _DetainID=-1;

        clsDetainedLicense _DetainedLicense;
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(LicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            
            lbCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            

        }

        private void ctrlDriverLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            _LicenseID = obj;
            llShowNewLicenseInfo.Enabled = (_LicenseID == -1);

            if (_LicenseID==-1)
            {
                return;
            }
           
            if (!ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.IsDetained)
            {
                MessageBox.Show("This license does not detained,Please choose another one", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled= false;
                llShowNewLicenseInfo.Enabled= false;
                return;
            }
            lbDetainID.Text = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DetainedLicenseInfo.DetainID.ToString();
            lbDetainedDate.Text =clsFormat.DateToShort(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DetainedLicenseInfo.DetainedDate);
            lbApplicationFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.ReleaseDetainedDrivingLicsense).Fees.ToString();

            lbFineFees.Text = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DetainedLicenseInfo.FineFees.ToString();
            lbTotalFees.Text = (Convert.ToDecimal(lbApplicationFees.Text) + Convert.ToDecimal(lbFineFees.Text)).ToString();

            lbLicenseID.Text=_LicenseID.ToString();

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained license","confirm",MessageBoxButtons.YesNo)==DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;

            if (!ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.
                ReleasedDetainedLicense(clsGlobal.CurrentUser.UsersID,ref ApplicationID))
            {
                MessageBox.Show("detained license release failed", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
          
            lbReleaseApplicationID.Text = ApplicationID.ToString();
            MessageBox.Show("detained license release Successfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Question);

            btnRelease.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicenseInfo.Enabled = true;
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmShowDrivingLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void btnCLose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseHistory(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
