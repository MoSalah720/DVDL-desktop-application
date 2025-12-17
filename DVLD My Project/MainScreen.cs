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
    public partial class MainScreen : Form
    {
        frmLogin _frmLogin;
        public MainScreen(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

       
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmPeopleList();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm=new frmUserList();
        frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowUserDetails(clsGlobal.CurrentUser.UsersID);
            frm.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
           clsGlobal.CurrentUser=null;
            _frmLogin.Show();

            this.Close();

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword(clsGlobal.CurrentUser.UsersID);
            frm.ShowDialog();
        }

        private void applicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmApplicationTypesList();
            frm.ShowDialog();
        }

        private void testTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmTestTypesList();
            frm.ShowDialog();
        }

        private void localDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm =new frmLocalDrivingLicenseApplicationList();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLocalDrivingLicenseApplicationList();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmRenewDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void replaceForLostOrDamageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReplaceLicenseForLostOrDamage();
            frm.ShowDialog();
        }

        private void newInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmInternationalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void detainLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm =new frmListDrivers();
            frm.ShowDialog();
        }

        private void manageDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageDetainedLicense();
            frm.ShowDialog();
        }
    }
}
