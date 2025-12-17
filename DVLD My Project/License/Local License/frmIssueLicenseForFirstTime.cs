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
    public partial class frmIssueLicenseForFirstTime : Form
    {
        int _LocalDrivingLicenseApplicationID;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        
        public frmIssueLicenseForFirstTime(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void frmIssueLicenseForFirstTime_Load(object sender, EventArgs e)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("Application not found", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (!_LocalDrivingLicenseApplication.PassedAllTests())
            {
                MessageBox.Show("You should pass all tests first", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            int LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();
            if (LicenseID!=-1)
            {
                MessageBox.Show("Person already has a license ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


            ctrlDriverLicenseApplicationDetails1.LoadDrivingLicenseApplictionData(_LocalDrivingLicenseApplicationID);
        }

        private void btnIssus_Click(object sender, EventArgs e)
        {
            int LicenseID = _LocalDrivingLicenseApplication.IssueDrivingLicenseForTime(txtNotes.Text,clsGlobal.CurrentUser.UsersID);
            if (LicenseID != -1)
            {
                MessageBox.Show("License issued successfuly with licenseID= "+LicenseID.ToString(), "Done", MessageBoxButtons.OK, MessageBoxIcon.Question);
                this.Close();
            }
            else
            {

                MessageBox.Show("License issued Failed " ,"Done", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
