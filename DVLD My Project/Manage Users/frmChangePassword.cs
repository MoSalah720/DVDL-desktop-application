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
    public partial class frmChangePassword : Form
    {
        private string _NewPassword;

        int _UserID = -1;
        clsUsers _Users;
        
        public int UserID { get { return UserID; } }

        public clsUsers GetUserInfo { get { return _Users; } }

        
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

          
       
        
        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "the is field is required");
            }
            if (txtCurrentPassword.Text!=_Users.Password)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Password is wrong ,please enter the rigth password");
            }
            
            else
                errorProvider1.SetError(txtCurrentPassword, null);

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "the is field is required");
            }
            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "the password not the same");

            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "the is field is required");
            }
            else
                errorProvider1.SetError(txtNewPassword, null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("this fields are required ","error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            _Users.Password=txtNewPassword.Text;
            if (_Users.Save())
            {
                MessageBox.Show("Password changed successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.None);
            }
            else
                MessageBox.Show("Password not changed");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _Users = clsUsers.Find(_UserID);
            if (_Users == null)
            {
                MessageBox.Show("No User With this UserId", "errro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            userCard1._LoadUserInfo(_UserID);
            
        }
    }
}
