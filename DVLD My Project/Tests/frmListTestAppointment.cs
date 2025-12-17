using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmListTestAppointment : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        DataTable _dtLicenseTestAppointment;
        clsTestTypes.enTestMode _TestType = clsTestTypes.enTestMode.VisionTest;

       

        public frmListTestAppointment(int LocalDrivingLicenseApplicationID,clsTestTypes.enTestMode TestType)
        {
            InitializeComponent();
            this._LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            _TestType= TestType;
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {
                case clsTestTypes.enTestMode.VisionTest:
                    lbTestType.Text = "Vision Test Appointment";
                    pictureBox1.Image = Resources.Vision_512;
                    break;
                case clsTestTypes.enTestMode.WrittenTest:
                    lbTestType.Text = "Written Test Appointment";
                    pictureBox1.Image = Resources.Written_Test_512;
                    break;
                case clsTestTypes.enTestMode.StreetTest:
                    lbTestType.Text = "Street Test Appointment";
                    pictureBox1.Image = Resources.driving_test_512;
                    break;
            }
        }

        private void frmListTestAppointment_Load(object sender, EventArgs e)
        {
           _LoadTestTypeImageAndTitle();


           _dtLicenseTestAppointment = clsTestAppointments.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID,_TestType);
            dgvTestAppointment.DataSource = _dtLicenseTestAppointment;

            lbRecordNumber.Text=dgvTestAppointment.Rows.Count.ToString();

            
            ctrlDriverLicenseApplicationDetails1.LoadDrivingLicenseApplictionData(_LocalDrivingLicenseApplicationID);

            if (dgvTestAppointment.Rows.Count>0)
            {
                dgvTestAppointment.Columns[0].HeaderText = "AppointmentID";
                dgvTestAppointment.Columns[0].Width = 150;

                dgvTestAppointment.Columns[1].HeaderText = "Appointment Date";
                dgvTestAppointment.Columns[1].Width = 150;

                dgvTestAppointment.Columns[2].HeaderText = "Paid Fees";
                dgvTestAppointment.Columns[2].Width = 100;

                dgvTestAppointment.Columns[3].HeaderText = "Is Locked";
                dgvTestAppointment.Columns[3].Width = 100;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);
            if (localDrivingLicenseApplication.isThereAnScheduledTest(_TestType))
            {
                MessageBox.Show("Person already have an active appointment", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsTests LastTests = localDrivingLicenseApplication.GetLastTestByTestType(_TestType);
            if (LastTests==null)
            {

                frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
                frm.ShowDialog();
                frmListTestAppointment_Load(null, null);
                return;
            }
            if (LastTests.TestResult==true)
            {
                MessageBox.Show("Person already passed the test", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm2 = new frmScheduleTest(LastTests.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestType);
            frm2.ShowDialog();
            frmListTestAppointment_Load(null, null);
            

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, (int)dgvTestAppointment.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestAppointment_Load(null, null);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {


            frmTakeTest frm = new frmTakeTest(  (int)dgvTestAppointment.CurrentRow.Cells[0].Value, _TestType);
            frm.ShowDialog();
            frmListTestAppointment_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
