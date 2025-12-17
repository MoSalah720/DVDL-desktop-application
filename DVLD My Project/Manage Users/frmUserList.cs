using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmUserList : Form
    {
        private static DataTable _dtAllUser = clsUsers.GetAllUsers();
        private DataTable _dtUsers = _dtAllUser.DefaultView.ToTable(false, "UserID", "PersonID", "FullName", "UserName", "IsActive");
        public frmUserList()
        {
            InitializeComponent();
        }
        private void _refreshUsersList()
        {
            _dtAllUser = clsUsers.GetAllUsers();
            _dtUsers = _dtAllUser.DefaultView.ToTable(false, "UserID", "PersonID","FullName", "UserName", "IsActive");
            dgvUser.DataSource= _dtUsers;

            lbUserNumber.Text = dgvUser.Rows.Count.ToString();

        }

        private void frmUserList_Load(object sender, EventArgs e)
        {
            dgvUser.DataSource=_dtUsers;
            cbFilter.SelectedIndex = 0;
            lbUserNumber.Text = dgvUser.Rows.Count.ToString();

            if (dgvUser.Rows.Count>0)
            {
                dgvUser.Columns[0].HeaderText = "User ID";
                dgvUser.Columns[0].Width = 120;

                dgvUser.Columns[1].HeaderText = "Person ID";
                dgvUser.Columns[1].Width = 120;

                dgvUser.Columns[2].HeaderText = "FullName";
                dgvUser.Columns[2].Width = 300;

                dgvUser.Columns[3].HeaderText = "UserName";
                dgvUser.Columns[3].Width = 180;

                dgvUser.Columns[4].HeaderText = "IS Active";
                dgvUser.Columns[4].Width = 120;
            }



        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            
            switch (cbFilter.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilter.Text.Trim()==""||FilterColumn=="None")
            {
                _dtUsers.DefaultView.RowFilter = "";
                lbUserNumber.Text=dgvUser.Rows.Count.ToString();
                return;
            }

            if (FilterColumn=="PersonID"||FilterColumn=="UserID")
            {
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            }

           
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, txtFilter.Text.Trim());

            lbUserNumber.Text = dgvUser.Rows.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text=="User ID"||cbFilter.Text=="Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None"&&cbFilter.Text!="Is Active");
            cbIsActive.Visible = (cbFilter.Text != "None");
            if (cbFilter.Text=="Is Active")
            {
                cbIsActive.Visible = true;
            }

           
            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void showUserDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowUserDetails((int)dgvUser.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm =new frmAddEditNewUser();
            frm.ShowDialog();
            _refreshUsersList();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditNewUser();
            frm.ShowDialog();
            _refreshUsersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUser.CurrentRow.Cells[0].Value;

            Form frm = new frmAddEditNewUser(UserID);
            frm.ShowDialog();
            _refreshUsersList();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword((int)dgvUser.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete  User[ " + (int)dgvUser.CurrentRow.Cells[0].Value + " ]",
                "Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUsers.DeleteUsers((int)dgvUser.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User Deleted Successfully");
                    _refreshUsersList();

                }
                else
                {
                    MessageBox.Show("User not Deleted Successfully");
                }
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;
            switch(FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }
            if (FilterValue=="All")
            {
                _dtUsers.DefaultView.RowFilter = "";
            }
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);
            lbUserNumber.Text=_dtUsers.Rows.Count.ToString();

        }
    }
}
