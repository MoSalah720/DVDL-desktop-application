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
using static DVLD_BussinessLayer.clsApplications;

namespace DVLD_My_Project
{
    public partial class ctrlDriverLicenseApplicationDetails : UserControl
    {
        int _LocalDriveingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;

        int _LicenseID = -1;
        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDriveingLicenseApplicationID; }
        }
        public ctrlDriverLicenseApplicationDetails()
        {
            InitializeComponent();
        }

        public void LoadDrivingLicenseApplictionData(int LocalDrivingLicenseApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID);
            if (_localDrivingLicenseApplication==null)
            {
                _ResetApplicationInfo();
                MessageBox.Show("Application not found", "Error", MessageBoxButtons.OK);
                return;
            }
            _FillApplicationInfo();
        }

        public void LoadDrivingLicenseApplictionDataByApplicationID(int ApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindbyApplicationID(ApplicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetApplicationInfo();
                MessageBox.Show("Application not found", "Error", MessageBoxButtons.OK);
                return;
            }
            _FillApplicationInfo();
        }

        public void _ResetApplicationInfo()
        {
            _LocalDriveingLicenseApplicationID = -1;
            ctrlApplicationBasicInfo1._ResetApplicationInfo();

            lbDrivingLicenseApplicationID.Text = "[????]";
            lbClassName.Text = "[????]";
            lbPassedTest.Text = "[????]";
           
        }

        private void _FillApplicationInfo()
        {
            _LicenseID=_localDrivingLicenseApplication.GetActiveLicenseID();

            llLicenseInfo.Enabled = (_LicenseID != -1);

            lbDrivingLicenseApplicationID.Text=_localDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lbClassName.Text = clsLicenseClasses.Find(_localDrivingLicenseApplication.LicenseClassID).ClassName;
            lbPassedTest.Text = _localDrivingLicenseApplication.GetPassedTestCount().ToString();
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_localDrivingLicenseApplication.ApplicationID);
        }

        private void ctrlDriverLicenseApplicationDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
