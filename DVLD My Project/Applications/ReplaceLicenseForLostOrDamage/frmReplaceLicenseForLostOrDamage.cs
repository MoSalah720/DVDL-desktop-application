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
using static DVLD_BussinessLayer.clsLicense;

namespace DVLD_My_Project
{
    public partial class frmReplaceLicenseForLostOrDamage : Form
    {

        int _NewLicense = -1;
        public frmReplaceLicenseForLostOrDamage()
        {
            InitializeComponent();
        }

        private enIssueReason _GetIssueReason()
        {
            //this will decide which reason to issue a replacement for

            if (rbDamagedLicense.Checked)

                return enIssueReason.ReplacementforDamaged;
            else
                return enIssueReason.ReplacementforLost;
        }
        private void frmReplaceLicenseForLostOrDamage_Load(object sender, EventArgs e)
        {
            lbApplicationDate.Text=clsFormat.DateToShort(DateTime.Now);
            lbCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lbOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);
            if (SelectedLicenseID == -1)
            {
                return;
            }

            if (!ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.IsActive)
            {
                MessageBox.Show("License is not active please choose another one ", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnReplace.Enabled = false;
                return;
            }
            btnReplace.Enabled = true;
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to replace this license", "Confirm", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                return;
            }

           
                clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.LicenseSelectedInfo.Replace(_GetIssueReason(),clsGlobal.CurrentUser.UsersID);

                if (NewLicense==null)
                {
                    MessageBox.Show("Failed To Replace this License ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _NewLicense = NewLicense.LicenseID;
                lbReplaceLicenseID.Text=_NewLicense.ToString();
                lbRenewApplicationID.Text=NewLicense.ApplicationID.ToString();
            

           
            MessageBox.Show("License Replaced Successfully ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Question);

            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            btnReplace.Enabled = false;
            llShowNewLicenseInfo.Enabled = true;
        }
       

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lbReplacementIssue.Text = "Replacement For Damaged License";
            lbApplicationFees.Text =
                clsApplicationTypes.Find((int)clsApplications.enApplicationType.ReplaceDamagedDrivingLicense).Fees.ToString();       
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmShowDrivingLicenseInfo(_NewLicense);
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

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lbReplacementIssue.Text = "Replacement For Lost License";
            lbApplicationFees.Text =
                clsApplicationTypes.Find((int)clsApplications.enApplicationType.ReplaceLostDrivingLicense).Fees.ToString();
        }

        private void frmReplaceLicenseForLostOrDamage_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.TxtFilterFocus();
        }
    }
}
