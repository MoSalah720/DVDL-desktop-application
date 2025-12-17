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
    public partial class frmInternationalDrivingLicenseApplication : Form
    {
        int _NewInternationalLicenseID = -1;
        public frmInternationalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmInternationalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbIssueDate.Text=lbApplicationDate.Text;
            lbCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

        }

        private void ctrlDriverLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lbLocalLicenseID.Text=SelectedLicenseID.ToString();
            llShowNewLicenseInfo.Enabled = (SelectedLicenseID != -1);
            if (SelectedLicenseID==-1)
            {
                return;
            }

            lbFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.NewInternationalLicense).Fees.ToString();
            lbExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(1));

            if (ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.LicenseClass!=3)
            {
                MessageBox.Show("For issuing a international license should have a local license class ==3","error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueLicense.Enabled = false;
                return;
            }
            int ActiveInternaionalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DriverID);

            if (ActiveInternaionalLicenseID != -1)
            {
                MessageBox.Show("Person already have an active international license with ID = " + ActiveInternaionalLicenseID.ToString(), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llShowNewLicenseInfo.Enabled = true;
                _NewInternationalLicenseID = ActiveInternaionalLicenseID;
                btnIssueLicense.Enabled = false;
                return;
            }

            btnIssueLicense.Enabled = true;

        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to issue a new international license", "??",
                MessageBoxButtons.YesNo)==DialogResult.No)
            {
                return; 
            }
            
           
            clsInternationalLicense InternationalLicense = new clsInternationalLicense();
            InternationalLicense.ApplicantPersonID = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplications.enApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.PaidFees = clsApplicationTypes.Find((int)clsApplications.enApplicationType.NewInternationalLicense).Fees;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UsersID;

            InternationalLicense.DriverID = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show("License issued Failed ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Question);
                return;
            }
          
            lbInternationalApplicationID.Text=InternationalLicense.ApplicationID.ToString();
            _NewInternationalLicenseID = InternationalLicense.InternationalLicenseID;
            lbInterNationalLicenseID.Text=InternationalLicense.InternationalLicenseID.ToString();

            MessageBox.Show("License issued successfully ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Question);
            btnIssueLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicenseInfo.Enabled = true;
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

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
