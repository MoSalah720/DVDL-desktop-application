using DVLD.Classes;
using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class ctrlScheduleTest : UserControl
    {
        public enum enMode { AddNew=0,Update=1}
        enMode Mode = enMode.AddNew;
        public enum enCreationMode { FirstTimeTakeTest=0, RetakeTest=1}
        enCreationMode CreationMode = enCreationMode.FirstTimeTakeTest;

        clsTestTypes.enTestMode _TestTypeID = clsTestTypes.enTestMode.VisionTest;

        int _LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        int _TestAppointmentID = -1;
        clsTestAppointments _TestAppointments;

        public clsTestTypes.enTestMode TestTypeID
        {
            get { return _TestTypeID; }
            set 
            {
                _TestTypeID = value; 

                switch(_TestTypeID)
                {
                    case clsTestTypes.enTestMode.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pictureBox1.Image= Resources.Vision_512;
                        break;
                    case clsTestTypes.enTestMode.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pictureBox1.Image = Resources.Written_Test_512;
                        break;
                    case clsTestTypes.enTestMode.StreetTest:
                        gbTestType.Text = "Street Test";
                        pictureBox1.Image = Resources.driving_test_512;
                        break;
                }
            }
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID , int TestAppointmentID=-1)
        {
            if (TestAppointmentID == -1)
                Mode = enMode.AddNew;
            else
                Mode = enMode.Update;

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = TestAppointmentID;
             
            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("Error: No LocalDrivingLicenseApplicationID= "+_LocalDrivingLicenseApplicationID.ToString(),"Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            if (_LocalDrivingLicenseApplication.DoesAttendTheExam(_TestTypeID))
            {
                CreationMode = enCreationMode.RetakeTest;
                lbTestTitle.Text = "Schedule Retake Test";
                gbRetakeTest.Enabled = true;
                lbRetakeTestID.Text = "0";
                lbRetakeTestAppFees.Text=clsApplicationTypes.Find((int)clsApplications.enApplicationType.RetakeTest).Fees.ToString();
            }
            else
            {
                CreationMode = enCreationMode.FirstTimeTakeTest;
                lbTestTitle.Text = "Schedule  Test";
                gbRetakeTest.Enabled = false;
                lbRetakeTestID.Text = "0";
                lbRetakeTestAppFees.Text = "0";
            }
            lbLocalDrivingLicenseApplicationID.Text=_LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lbClass.Text = _LocalDrivingLicenseApplication.LicenseClassesInfo.ClassName;
            lbName.Text = _LocalDrivingLicenseApplication.GetFullName;

            lbTrail.Text=_LocalDrivingLicenseApplication.TotalTrailPerTest(_TestTypeID).ToString();
            if (Mode==enMode.AddNew)
            {
                lbTestFees.Text = clsTestTypes.Find(_TestTypeID).Fees.ToString();
                dateTimePicker1.MinDate= DateTime.Now;
                lbRetakeTestID.Text = "N/A";

                _TestAppointments = new clsTestAppointments();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                {
                    return;
                }
            }

            lbTotalFees.Text = (Convert.ToDecimal(lbTestFees.Text) + Convert.ToDecimal(lbRetakeTestAppFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstraints())
            {
                return;
            }

            if (!_HandleAppointmentIsLockedConstraints())
            {
                return;
            }

            if (!_HandlePreviosTestConstraints())
            {
                return;
            }
        }

        private bool _LoadTestAppointmentData()
        {
            _TestAppointments = clsTestAppointments.Find(_TestAppointmentID);
            if (_TestAppointments == null)
            {
                MessageBox.Show("Error: No TestAppointmentID= " + _TestAppointmentID.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }
            lbTestFees.Text = clsTestTypes.Find(_TestTypeID).Fees.ToString();
            if (DateTime.Compare(DateTime.Now, _TestAppointments.AppointmentDate) < 0)
            {
                dateTimePicker1.MinDate = DateTime.Now;
            }
            else
                dateTimePicker1.Value = _TestAppointments.AppointmentDate;

            if (_TestAppointments.RetakeTestApplicationID==-1)
            {
                lbRetakeTestID.Text = "N/A";
                lbRetakeTestAppFees.Text = "0";
            }
            else
            {
                lbRetakeTestID.Text = _TestAppointments.RetakeTestApplicationID.ToString();
                lbRetakeTestAppFees.Text = _TestAppointments.RetakeTestAppInfo.PaidFees.ToString();
                lbTestTitle.Text = "Schedule Retake Test";
                gbRetakeTest.Enabled = true;
            }
           return true;
        }

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        private bool _HandleActiveTestAppointmentConstraints()
        {
            if (Mode==enMode.AddNew&&clsLocalDrivingLicenseApplication.isThereAnScheduledTest(_LocalDrivingLicenseApplicationID,_TestTypeID))
            {
                lblUserMassege.Text = "There is an active scheduled test appointment";
                btnSave.Enabled = false;
                dateTimePicker1.Enabled= false;
                return false;
            }
            return true;
        }

        private bool _HandleAppointmentIsLockedConstraints()
        {
            if (_TestAppointments.IsLocked)
            {
                lblUserMassege.Visible = true;
                lblUserMassege.Text = "Person Already sat for this test , you can't update this appointment";
                btnSave.Enabled = false;
                dateTimePicker1.Enabled = false;

                return false;
            }
            lblUserMassege.Visible = false;
            return true;
        }

        private bool _HandlePreviosTestConstraints()
        {
            switch (_TestTypeID)
            {
                case clsTestTypes.enTestMode.VisionTest:
                    lblUserMassege.Visible = false;
                    return true;

                case clsTestTypes.enTestMode.WrittenTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassedTestType(clsTestTypes.enTestMode.VisionTest))
                    {
                        lblUserMassege.Visible = true;
                        lblUserMassege.Text = "Cannot take the test, you must pass the vision test first";
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;

                        return false;
                    }
                    else
                    {
                        lblUserMassege.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled = true;

                    }
                    return true;


                case clsTestTypes.enTestMode.StreetTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassedTestType(clsTestTypes.enTestMode.WrittenTest))
                    {
                        lblUserMassege.Visible = true;
                        lblUserMassege.Text = "Cannot take the test, you must pass the Written test first";
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;

                        return false;
                    }
                    else
                    {
                        lblUserMassege.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled = true;

                    }
                    return true;

            }
            return true;
        }

        private bool _HandleRetakeTestConstraints()
        {
            if (Mode==enMode.AddNew&& CreationMode==enCreationMode.RetakeTest)
            {
                clsApplications Application = new clsApplications();

                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationStatus = clsApplications.enApplicationStatus.Completed;
                Application.ApplicationTypeID = (int)clsApplications.enApplicationType.RetakeTest;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationTypes.Find((int)clsApplications.enApplicationType.RetakeTest).Fees;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UsersID;

                if (!Application.Save())
                {
                    _TestAppointments.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to Create application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointments.RetakeTestApplicationID = Application.ApplicationID;

            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeTestConstraints())
                return;

            _TestAppointments.TestTypeID = _TestTypeID;
            _TestAppointments.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointments.AppointmentDate = dateTimePicker1.Value;
            _TestAppointments.PaidFees = Convert.ToDecimal(lbTestFees.Text);
            _TestAppointments.CreatedByUserID = clsGlobal.CurrentUser.UsersID;

            if (_TestAppointments.Save())
            {
                Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
