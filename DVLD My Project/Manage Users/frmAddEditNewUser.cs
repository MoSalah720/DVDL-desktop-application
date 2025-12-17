using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmAddEditNewUser : Form
    {
        
        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;
         clsUsers _Users;

        int _UserID =-1;
        public frmAddEditNewUser()
        {
            InitializeComponent();
            Mode= enMode.AddNew;
        }

        public frmAddEditNewUser(int UserID )
        {
            InitializeComponent();
            Mode = enMode.Update;

            this._UserID = UserID;
        }



        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }
        

        private void btnNextTab_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages[1];
                return;
            }
            if (ctrPersonCardWithFilter1.PersonID != -1)
            {
                if (clsUsers.IsUsersExist(ctrPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("Selected person already have a user choose another one", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    ctrPersonCardWithFilter1.FilterFocus();
                    return;
                }
                else
                    btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages[1];

            }
            else
                MessageBox.Show("Please select a person", "Select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ctrPersonCardWithFilter1.FilterFocus();

        }

        private void tpPersonalInfo_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
        }

        private void tpLoginInfo_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;

            _LoadUserData();
        }

        private void _LoadUserData()
        {
            _Users = clsUsers.Find(_UserID); 

            if (_Users == null)
            {
                MessageBox.Show("User not found!");
                return;
            }
            ctrPersonCardWithFilter1.FilterEnabled = false;
            lbMode.Text = "Update User";
            lbUserID.Text=_UserID.ToString();
            txtUserName.Text = _Users.UserName;
            txtPassword.Text = _Users.Password;
            txtConfirmPassword.Text = _Users.Password;
           cbActive.Checked=_Users.IsActive;

            ctrPersonCardWithFilter1.LoadPersonInfo(_Users.PersonID);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (Mode==enMode.AddNew)
            {
                _Users  = new clsUsers();
                
            }
            _Users.PersonID = ctrPersonCardWithFilter1.PersonID;
            _Users.UserName = txtUserName.Text.Trim();
            _Users.Password = txtPassword.Text.Trim();
            _Users.IsActive= cbActive.Checked;
            if (_Users.Save())
            {
                lbUserID.Text = _Users.UsersID.ToString();
                Mode = enMode.Update;
                lbMode.Text = "Update UserID";
                this.Text = "Update UserID";


                MessageBox.Show("User Saved Successfully", "done", MessageBoxButtons.OK);


            }
            else
            {
                MessageBox.Show("User not Saved ");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "this field cant be blank");
               
            }
            else
                errorProvider1.SetError(txtPassword, null);

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text!=txtPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "not the same password ");
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);
            

        }

        private void _ResetDefaultValue()
        {
            if (Mode ==enMode.AddNew)
            {
                lbMode.Text = "Add New User";
                this.Text = "Add New User";

                _Users = new clsUsers();

                tpLoginInfo.Enabled = false;

                ctrPersonCardWithFilter1.FilterFocus();

            }
            else
            {
                lbMode.Text = "Update User";
                this.Text = "Update User";


                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtUserName.Text = "";
            cbActive.Checked = true;

        }

        private void frmAddEditNewUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();
            if (Mode==enMode.Update)
                _LoadUserData();
            
            
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "this field cant be blank");
                return;
            }
            
            else
                errorProvider1.SetError(txtUserName, null);

            if (Mode==enMode.AddNew)
            {
                if (clsUsers.IsUsersExist(txtUserName.Text.Trim()))
                {
                   e.Cancel = true;
                    errorProvider1.SetError(txtUserName, " UserName is user by another user");
                }
                else
                    errorProvider1.SetError(txtUserName, null);

            }
            if (_Users.UserName!=txtUserName.Text.Trim())
            {
                if (clsUsers.IsUsersExist(txtUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtUserName, " UserName is user by another user");
                }
                else
                    errorProvider1.SetError(txtUserName, null);
            }
        }
    }
}
