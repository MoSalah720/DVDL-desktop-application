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
    public partial class frmRenewDrivingLicenseApplication : Form
    {
        int _NewLicense = -1;
        public frmRenewDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmRenewDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtFilterFocus();

            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbIssueDate.Text = lbApplicationDate.Text;
            lbExpirationDate.Text = "????";
            lbApplicationFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lbCreatedByUser.Text=clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lbOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled=(SelectedLicenseID != -1);
            if (SelectedLicenseID == -1)
            {
                return;
            }
            lbExpirationDate.Text=clsFormat.DateToShort
                (DateTime.Now.AddYears(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.LicenseClassInfo.DefaultValidityLength));
            lbLicenseFees.Text = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.LicenseClassInfo.ClassFees.ToString();

            lbTotalFees.Text=(Convert.ToDecimal(lbLicenseFees.Text)+Convert.ToDecimal(lbApplicationFees.Text).ToString());

            txtNotes.Text = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.Notes;

            if (!ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.IsLicenseExpired())
            {
                MessageBox.Show("License not expired yet the expiration date is " +
                    clsFormat.DateToShort(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.ExpirationDate), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled= false;
                return;
            }

            if (!ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.IsActive)
            {
                MessageBox.Show("License is not active please choose another one " , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }
            btnRenew.Enabled= true;    

        }

        private void btnCLose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to renew this license","Confirm",MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question)==DialogResult.Cancel)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.
                RenewLicense(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UsersID);
            if (NewLicense==null)
            {
                MessageBox.Show("Failed to renew this license", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _NewLicense = NewLicense.LicenseID;
            lbNewLicenseID.Text=_NewLicense.ToString();
            lbRenewApplicationID.Text=NewLicense.ApplicationID.ToString();

            MessageBox.Show("License renewed successfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.None);
            btnRenew.Enabled=false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

            llShowNewLicenseInfo.Enabled=true;
            
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmShowDrivingLicenseInfo(_NewLicense);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseHistory(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
