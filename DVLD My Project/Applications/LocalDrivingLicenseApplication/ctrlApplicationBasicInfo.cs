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


    public partial class ctrlApplicationBasicInfo : UserControl
    {
        int _ApplicationID = -1;
        clsApplications _Applications;

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }


        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }
        public void LoadApplicationInfo(int ApplicationID)
        {
            _Applications = clsApplications.Find(ApplicationID);
            if (_Applications == null)
            {
                _ResetApplicationInfo();
                MessageBox.Show("Application not found", "Error", MessageBoxButtons.OK);
                return;
            }
            _FillApplicationInfo();
        }

        public void _ResetApplicationInfo()
        {
            
            lbApplicationID.Text = "[????]";
            lbStatus.Text = "[????]";
            lbFees.Text = "[????]";
            lbApplicationType.Text = "[????]";
            lbApplicant.Text = "[????]";
            LbApplicationDate.Text = "[????]";
            lbStatusDate.Text = "[????]";
            lbCreatedBy.Text = "[????]";
        }
        private void _FillApplicationInfo()
        {
            _ApplicationID = _Applications.ApplicationID;
            lbApplicationID.Text = _Applications.ApplicationID.ToString();
            lbStatus.Text = _Applications.StatusText;

            lbFees.Text = _Applications.PaidFees.ToString();
            lbApplicationType.Text = _Applications.ApplicationTypeInfo.Title;
            
            lbApplicant.Text = _Applications.ApplicatFullName;
            LbApplicationDate.Text = clsFormat.DateToShort(_Applications.ApplicationDate);
            lbStatusDate.Text = clsFormat.DateToShort(_Applications.LastStatusDate);
            lbCreatedBy.Text = _Applications.CreatedByUserInfo.UserName;
        }

        private void llPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmShowPersonDetails(_Applications.ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
