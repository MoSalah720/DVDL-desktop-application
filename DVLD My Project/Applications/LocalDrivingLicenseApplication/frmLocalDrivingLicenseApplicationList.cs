using DVLD.Classes;
using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmLocalDrivingLicenseApplicationList : Form
    {

        private DataTable _dtLocalDrivingLicense;

        public frmLocalDrivingLicenseApplicationList()
        {
            InitializeComponent();
        }

        private void frmLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _dtLocalDrivingLicense = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplication();
            dgvLocalDrivingLicenseApp.DataSource = _dtLocalDrivingLicense;
            lbApplicationNumber.Text = dgvLocalDrivingLicenseApp.Rows.Count.ToString();
            if (dgvLocalDrivingLicenseApp.Rows.Count > 0)
            {
                dgvLocalDrivingLicenseApp.Columns[0].HeaderText = "L.D.LAppID";
                dgvLocalDrivingLicenseApp.Columns[0].Width = 100;

                dgvLocalDrivingLicenseApp.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApp.Columns[1].Width = 200;

                dgvLocalDrivingLicenseApp.Columns[2].HeaderText = "National No";
                dgvLocalDrivingLicenseApp.Columns[2].Width = 70;

                dgvLocalDrivingLicenseApp.Columns[3].HeaderText = "FullName";
                dgvLocalDrivingLicenseApp.Columns[3].Width = 220;

                dgvLocalDrivingLicenseApp.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApp.Columns[4].Width = 130;

                dgvLocalDrivingLicenseApp.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicenseApp.Columns[5].Width = 50;

                dgvLocalDrivingLicenseApp.Columns[6].HeaderText = "Status";
                dgvLocalDrivingLicenseApp.Columns[6].Width = 100;

            }
            cbFilter.SelectedIndex = 0;
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilter.Text)
            {
                case "L.D.LAppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "FullName":
                    FilterColumn = "FullName";
                    break;

                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }
            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtLocalDrivingLicense.DefaultView.RowFilter = "";
                lbApplicationNumber.Text = dgvLocalDrivingLicenseApp.Rows.Count.ToString();
                return;
            }
            if (FilterColumn == "LocalDrivingLicenseApplicationID")
            {
                _dtLocalDrivingLicense.DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            }
            else
            {
                _dtLocalDrivingLicense.DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());
            }



            lbApplicationNumber.Text = dgvLocalDrivingLicenseApp.Rows.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "L.D.LAppID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");

            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }

            _dtLocalDrivingLicense.DefaultView.RowFilter = "";
            lbApplicationNumber.Text = dgvLocalDrivingLicenseApp.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddEditApplication_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditLocalDrivingLicenseApp();
            frm.ShowDialog();
            frmLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowApplicationDetails((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmLocalDrivingLicenseApplication_Load(null, null);

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmListTestAppointment((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value, clsTestTypes.enTestMode.VisionTest);
            frm.ShowDialog();
            frmLocalDrivingLicenseApplication_Load(null, null);


        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
                Form frm = new frmListTestAppointment((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value, clsTestTypes.enTestMode.WrittenTest);
                frm.ShowDialog();
                frmLocalDrivingLicenseApplication_Load(null, null);
            

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

           

                Form frm = new frmListTestAppointment((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value, clsTestTypes.enTestMode.StreetTest);
                frm.ShowDialog();
                frmLocalDrivingLicenseApplication_Load(null, null);
                if (clsLocalDrivingLicenseApplication.GetStreetTestResult((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value))
                {
                    clsLocalDrivingLicenseApplication.UpdateStatus((int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value);
                }
            frmLocalDrivingLicenseApplication_Load(null, null);


        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int localDrivingLicenseAppID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;

            bool visionPassed = clsLocalDrivingLicenseApplication.GetVisionTestResult(localDrivingLicenseAppID);
            bool writtenPassed = clsLocalDrivingLicenseApplication.GetWrittenTestResult(localDrivingLicenseAppID);
            bool streetPassed = clsLocalDrivingLicenseApplication.GetStreetTestResult(localDrivingLicenseAppID);
            
            scheduleVisionTestToolStripMenuItem.Enabled = false;
            scheduleWrittenTestToolStripMenuItem.Enabled = false;
            scheduleStreetTestToolStripMenuItem.Enabled = false;
            issueLicenseToolStripMenuItem.Enabled = false;

            if (!visionPassed && !writtenPassed && !streetPassed)
            {
                scheduleVisionTestToolStripMenuItem.Enabled = true;
            }
            else if (visionPassed && !writtenPassed && !streetPassed)
            {
                scheduleWrittenTestToolStripMenuItem.Enabled = true;
            }
            else if (visionPassed && writtenPassed && !streetPassed)
            {
                scheduleStreetTestToolStripMenuItem.Enabled = true;
            }
            else if (visionPassed && writtenPassed && streetPassed)
            {
                issueLicenseToolStripMenuItem.Enabled = true;
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID=(int) dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;
            frmAddEditLocalDrivingLicenseApp  frm= new frmAddEditLocalDrivingLicenseApp(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            frmLocalDrivingLicenseApplication_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this application?", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;
                clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID);
                if (localDrivingLicenseApplication!=null)
                {
                    if (localDrivingLicenseApplication.Delete())
                    {
                        MessageBox.Show("Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        frmLocalDrivingLicenseApplication_Load(null, null);

                    }
                    else
                    {

                        MessageBox.Show("Deleted Failed","Failed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this application?", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;
                clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID);
                if (localDrivingLicenseApplication != null)
                {
                    if (localDrivingLicenseApplication.Cancel())
                    {
                        MessageBox.Show("Cancelled Successfully", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        frmLocalDrivingLicenseApplication_Load(null, null);

                    }
                    else
                    {

                        MessageBox.Show("Cancelled Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
        }

        private void issueLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;

            frmIssueLicenseForFirstTime frm = new frmIssueLicenseForFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();

            frmLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;
            int LicenseID= clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID).GetActiveLicenseID();
            if (LicenseID!=null)
            {
                frmShowDrivingLicenseInfo frm = new frmShowDrivingLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
                MessageBox.Show("License not found ", "error",MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApp.CurrentRow.Cells[0].Value;
        clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID);
            Form frm = new frmLicenseHistory(LocalDrivingLicenseApplication.ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
