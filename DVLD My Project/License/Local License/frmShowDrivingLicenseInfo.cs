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
    public partial class frmShowDrivingLicenseInfo : Form
    {
        int _LicenseID;
        public frmShowDrivingLicenseInfo(int licenseID)
        {
            InitializeComponent();
            _LicenseID = licenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlDriverLicense1.loadLicenseInfo(_LicenseID);
        }

        private void ctrlDriverLicense1_Load(object sender, EventArgs e)
        {

        }
    }
}
