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
    public partial class frmAddEditLocalDrivingLicenseApp : Form
    {
         enum enMode { AddNew = 0, Update = 1 };
         enMode Mode = enMode.AddNew;

        int _LocalDrivingLicenseApplicationID = -1;

        int _SelectedPersonID = -1;

        clsLocalDrivingLicenseApplication _LocalDrivingApp;



        public frmAddEditLocalDrivingLicenseApp()
        {
            InitializeComponent();
            Mode= enMode.AddNew;
        }

        public frmAddEditLocalDrivingLicenseApp(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            this._LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
        }

        private void _FillClassesComboBox()
        {
            DataTable dt = clsLicenseClasses.GetAllLicenseClasses();
            foreach (DataRow Row in dt.Rows)
            {
                cbClass.Items.Add(Row["ClassName"]);
            }
        }

        private void _ResetDefaultValue()
        {
            _FillClassesComboBox();

            if (Mode==enMode.AddNew)
            {
                lbTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingApp = new clsLocalDrivingLicenseApplication();

                ctrPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                cbClass.SelectedIndex = 2;
                lbFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.NewDrivingLicense).Fees.ToString();
                lbDate.Text=DateTime.Now.ToShortDateString();
                lbUserName.Text=clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lbTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

     

        private void LoadData()
        {

            ctrPersonCardWithFilter1.FilterEnabled = false;
            _LocalDrivingApp=clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingApp==null)
            {
                MessageBox.Show("Application not found","Error",MessageBoxButtons.OK);
                return;
            }

            _FillClassesComboBox();
            ctrPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingApp.ApplicantPersonID);

            lbDLID.Text = _LocalDrivingApp.LocalDrivingLicenseApplicationID.ToString();
            lbDate.Text = clsFormat.DateToShort(_LocalDrivingApp.ApplicationDate);
            cbClass.SelectedIndex =cbClass.FindString (clsLicenseClasses.Find(_LocalDrivingApp.LicenseClassID).ClassName);
            lbFees.Text = _LocalDrivingApp.PaidFees.ToString();
            lbUserName.Text = clsUsers.Find(_LocalDrivingApp.CreatedByUserID).UserName;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplication.SelectedTab = tcApplication.TabPages[1];
                return;
            }
            if (ctrPersonCardWithFilter1.PersonID != -1)
            {
                    btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplication.SelectedTab = tcApplication.TabPages[1];

            }
            else
                MessageBox.Show("Please select a person", "Select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ctrPersonCardWithFilter1.FilterFocus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            int licenseClassID = clsLicenseClasses.Find(cbClass.Text).LicenseClassID;

            int ActiveApplicationID = clsApplications.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplications.enApplicationType.NewDrivingLicense, licenseClassID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbClass.Focus();
                return;
            }

            if (clsLicenseClasses.IsLicenseExistByPersonID(ctrPersonCardWithFilter1.PersonID,licenseClassID))
            {
                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           

            _LocalDrivingApp.ApplicantPersonID = ctrPersonCardWithFilter1.PersonID;
            _LocalDrivingApp.ApplicationDate = DateTime.Now;
            _LocalDrivingApp.ApplicationTypeID = (int)clsApplications.enApplicationType.NewDrivingLicense;
            _LocalDrivingApp.ApplicationStatus = clsApplications.enApplicationStatus.New;
            _LocalDrivingApp.LastStatusDate = DateTime.Now;
            _LocalDrivingApp.PaidFees = Convert.ToDecimal(lbFees.Text);
            _LocalDrivingApp.CreatedByUserID = clsGlobal.CurrentUser.UsersID;
            _LocalDrivingApp.LicenseClassID=licenseClassID;

            if (_LocalDrivingApp.Save())
            {
                lbDLID.Text = _LocalDrivingApp.LocalDrivingLicenseApplicationID.ToString();
                //change form mode to update.
                Mode = enMode.Update;
                lbTitle.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void frmAddEditLocalDrivingLicenseApp_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();
            if (Mode==enMode.Update)
            {
                LoadData();

            }
        }
        private void DataBackEvent(object sender, int PersonID)
        {
            // Handle the data received
            _SelectedPersonID = PersonID;
            ctrPersonCardWithFilter1.LoadPersonInfo(PersonID);


        }

        private void ctrPersonCardWithFilter1_onPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void frmAddEditLocalDrivingLicenseApp_Activated(object sender, EventArgs e)
        {
            ctrPersonCardWithFilter1.FilterFocus();
        }
    }
}
