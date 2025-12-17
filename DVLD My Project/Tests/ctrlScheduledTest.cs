using DVLD.Classes;
using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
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
    public partial class ctrlScheduledTest : UserControl
    {
        private clsTestTypes.enTestMode _TestTypeID;
        private int _TestID = -1;

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        public clsTestTypes.enTestMode TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {

                    case clsTestTypes.enTestMode.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pictureBox1.Image = Resources.Vision_512;
                            break;
                        }

                    case clsTestTypes.enTestMode.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pictureBox1.Image = Resources.Written_Test_512;
                            break;
                        }
                    case clsTestTypes.enTestMode.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pictureBox1.Image = Resources.driving_test_512;
                            break;


                        }
                }
            }
        }

        public int TestAppointmentID
        {
            get
            {
                return _TestAppointmentID;
            }
        }

        public int TestID
        {
            get
            {
                return _TestID;
            }
        }

        private int _TestAppointmentID = -1;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestAppointments _TestAppointment;

        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointments.Find(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No  Appointment ID = " + _TestAppointmentID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }
            _TestID = _TestAppointment.TestID;
            _LocalDrivingLicenseApplicationID = _TestAppointment.LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lbClass.Text = _LocalDrivingLicenseApplication.LicenseClassesInfo.ClassName;
            lbName.Text = _LocalDrivingLicenseApplication.GetFullName;


            lbTrail.Text = _LocalDrivingLicenseApplication.TotalTrailPerTest(_TestTypeID).ToString();



            lbDate.Text = clsFormat.DateToShort(_TestAppointment.AppointmentDate);
            lbFees.Text = _TestAppointment.PaidFees.ToString();
            lbTestID.Text = (_TestAppointment.TestID == -1) ? "Not Taken Yet" : _TestAppointment.TestID.ToString();


        }
        public ctrlScheduledTest()
        {
            InitializeComponent();
        }
    }
}
