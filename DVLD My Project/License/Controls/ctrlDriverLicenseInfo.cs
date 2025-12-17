using DVLD.Classes;
using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        int _LicenseID = -1;
        clsLicense _License;
        public int LicenseID { get { return _LicenseID; } }

        public clsLicense SelectedLicenseInfo {  get { return _License; } }
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public void loadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);
            if (_License==null)
            {
                MessageBox.Show("Driver with licenseID " + _LicenseID + " not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }
            _FillDriverLicenseInfo();
        }

        private void _FillDriverLicenseInfo()
        {
            lbClass.Text=clsLicenseClasses.Find(_License.LicenseClass).ClassName;
            lbName.Text = _License.DriverInfo.ApplicatFullName;
            lbLicenseID.Text=_License.LicenseID.ToString();
            lbNationalID.Text = _License.DriverInfo.PersonInfo.NationalNo;
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
            {
                lbGendor.Text = "Male";
            }
            else { lbGendor.Text = "Female"; }
            lbIssueDate.Text=clsFormat.DateToShort(_License.IssueDate);
            lbExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lbIssueReason.Text = _License.IssueReasonText;
            if (_License.Notes=="")
            {
                lbNote.Text = "No Notes";

            }
            else
            {
                lbNote.Text = _License.Notes;

            }
            if (_License.IsActive == true)
            {
                lbIsActive.Text = "Yes";

            }
            else { lbIsActive.Text = "False"; }



            lbIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            lbDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lbDriverID.Text = _License.DriverID.ToString();
            _LoadPersonImage();
        }

        private void _RestDefaultInfo()
        {
            lbClass.Text = "[????]";
            lbName.Text = "[????]";
            lbLicenseID.Text = "[????]";
            lbNationalID.Text = "[????]";
            lbGendor.Text = "[????]";
            lbIssueDate.Text = "[????]";
            lbExpirationDate.Text = "[????]";
            lbIssueReason.Text = "[????]";
            lbNote.Text = "[????]";
            lbIsActive.Text = "[????]";
            lbDateOfBirth.Text = "[????]";
            lbDriverID.Text = "[????]";
            pbpPersonImage.Image = Resources.man;
        }
        
        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
            {
                pbpPersonImage.Image = Resources.man;
            }
            else
            {
                pbpPersonImage.Image = Resources.woman;
            }

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                    pbpPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not found this image" + ImagePath, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
