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
    public partial class frmUpdateApplicationType : Form
    {
        int _ID = -1;
        clsApplicationTypes _ApplicationType;
        public frmUpdateApplicationType(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            _ApplicationType = clsApplicationTypes.Find(_ID);
            if (_ApplicationType == null)
            {
                MessageBox.Show("Application not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lbID.Text = _ID.ToString();
            txtTitle.Text = _ApplicationType.Title.Trim();
            txtFees.Text = _ApplicationType.Fees.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            _ApplicationType.Title= txtTitle.Text.Trim();
            _ApplicationType.Fees = Convert.ToDecimal(txtFees.Text);

            if (_ApplicationType.Update())
            {
                MessageBox.Show("Application Updated successfully", "Saved", MessageBoxButtons.OK);
            }
            else
                MessageBox.Show("Application update failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTitle, "This field cant be empty");
            }
            else
                errorProvider1.SetError(txtTitle, null);

        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFees.Text.Length == 0 && e.KeyChar == '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && txtFees.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
            else
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.';
        }
    }
}
