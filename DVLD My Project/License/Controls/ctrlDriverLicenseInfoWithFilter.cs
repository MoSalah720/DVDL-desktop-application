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
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        public event Action<int> onLicenseSelected;
        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> Handler = onLicenseSelected;
            if (Handler!=null)
            {
                Handler(LicenseID);
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set 
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        int _LicenseID = -1;
        public int LicenseID { get { return ctrlDriverLicenseInfo1.LicenseID; } }

        public clsLicense LicenseSelectedInfo
        {
            get { return ctrlDriverLicenseInfo1.SelectedLicenseInfo; }
        }
        public void LoadLicenseInfo(int LicenseID)
        {
            txtFilter.Text= LicenseID.ToString();
            ctrlDriverLicenseInfo1.loadLicenseInfo(LicenseID);

             _LicenseID = ctrlDriverLicenseInfo1.LicenseID;

            if (onLicenseSelected != null && FilterEnabled)
            {
                onLicenseSelected(_LicenseID);
            }
        }

        

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar==(char)13)
            {
                btnFindLicense.PerformClick();
            }
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "this field is required");
            }
            else
            {
                errorProvider1.SetError(txtFilter, null);
            }
        }

        private void btnFindLicense_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("this field is required", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFilter.Focus();
                return;
            }
            _LicenseID=int.Parse(txtFilter.Text.Trim());
            LoadLicenseInfo(_LicenseID);
        }

        public void TxtFilterFocus()
        {
            txtFilter.Focus();
        }
    }
}
