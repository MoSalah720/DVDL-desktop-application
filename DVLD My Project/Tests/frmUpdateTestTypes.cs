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
    public partial class frmUpdateTestTypes : Form
    {
        clsTestTypes.enTestMode _TestTypeID = clsTestTypes.enTestMode.VisionTest;

        clsTestTypes _TestTypes;
        public frmUpdateTestTypes(clsTestTypes.enTestMode TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void frmUpdateTestTypes_Load(object sender, EventArgs e)
        {
            _TestTypes = clsTestTypes.Find(_TestTypeID);
            if (_TestTypes != null)
            {
                lbID.Text = _TestTypeID.ToString();
                txtTitle.Text = _TestTypes.Title;
                txtDescription.Text = _TestTypes.Description;
                txtFees.Text = _TestTypes.Fees.ToString();
            }
            else
                MessageBox.Show("Test not found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _TestTypes.ID = _TestTypeID;
            _TestTypes.Title= txtTitle.Text.Trim();
            _TestTypes.Description= txtDescription.Text.Trim(); 
            _TestTypes.Fees=Convert.ToDecimal(txtFees.Text.Trim());

            if (_TestTypes.Update())
            {
                MessageBox.Show("Test Updated successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
                MessageBox.Show("Test Updated Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "This field cant be empty");
            }
            else
                errorProvider1.SetError(txtTitle, null);

        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescription, "This field cant be empty");
            }
            else
                errorProvider1.SetError(txtDescription, null);

        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
           
        
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "This field cant be empty");
            }
            else
                errorProvider1.SetError(txtFees, null);

            if (!clsValidation.IsNumber(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "This field should be a number only");
            }
            else
                errorProvider1.SetError(txtFees, null);
        }
    }
}
