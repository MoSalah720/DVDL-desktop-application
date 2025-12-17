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
    public partial class ctrlDriverLicenses : UserControl
    {
        DataTable _allLocalLicenses;
        DataTable _allInternationalLicenses ;

        clsDrivers _Drivers;
        int _DriverID = -1;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        private void _LoadLocalLicense()
        {
            _allLocalLicenses = clsDrivers.GetDriverLicense(_DriverID);
            dgvLocalLicenses.DataSource = _allLocalLicenses;
            lbNumberOfLocalLicense.Text= dgvLocalLicenses.Rows.Count.ToString();
            if (dgvLocalLicenses.Rows.Count > 0)
            {
                dgvLocalLicenses.Columns[0].HeaderText = "L.License ID";
                dgvLocalLicenses.Columns[0].Width = 50;

                dgvLocalLicenses.Columns[1].HeaderText = "Application ID";
                dgvLocalLicenses.Columns[1].Width = 50;

                dgvLocalLicenses.Columns[2].HeaderText = "Class Name";
                dgvLocalLicenses.Columns[2].Width = 170;

                dgvLocalLicenses.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicenses.Columns[3].Width = 170;

                dgvLocalLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicenses.Columns[4].Width = 170;

                dgvLocalLicenses.Columns[5].HeaderText = "Is Active";
                dgvLocalLicenses.Columns[5].Width = 50;
            }
        }


        private void _LoadInternationalLicenses()
        {
            _allInternationalLicenses = clsDrivers.GetInternationalDriverLicense(_DriverID);
            dgvInternationalLicense.DataSource = _allInternationalLicenses;
            lbNumberOfInternationalLicense.Text=dgvInternationalLicense.Rows.Count.ToString();


            if (dgvInternationalLicense.Rows.Count > 0)
            {
                dgvInternationalLicense.Columns[0].HeaderText = "International License ID";
                dgvInternationalLicense.Columns[0].Width = 80;

                dgvInternationalLicense.Columns[1].HeaderText = "LicenseID";
                dgvInternationalLicense.Columns[1].Width = 50;

                dgvInternationalLicense.Columns[2].HeaderText = "Application ID";
                dgvInternationalLicense.Columns[2].Width = 50;

                dgvInternationalLicense.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicense.Columns[3].Width = 170;

                dgvInternationalLicense.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicense.Columns[4].Width = 170;

                dgvInternationalLicense.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicense.Columns[5].Width = 50;
            }
        }
        public void LoadDriverLicenseInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Drivers=clsDrivers.Find(_DriverID);
            if (_Drivers==null)
            {
                MessageBox.Show("No Driver found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LoadLocalLicense();
            _LoadInternationalLicenses();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Drivers=clsDrivers.FindByPersonID(PersonID);
            if (_Drivers == null)
            {
                MessageBox.Show("No Driver linked with this personID  found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _DriverID = _Drivers.DriverID;
            _LoadLocalLicense();
            _LoadInternationalLicenses();
        }
        public void Clear()
        {
            _allLocalLicenses.Clear();
            _allInternationalLicenses.Clear();

        }
    }
}
