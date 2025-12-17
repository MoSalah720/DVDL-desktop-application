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
    public partial class ctrPersonCardWithFilter : UserControl
    {
        public event Action<int> onPersonSelected;
        public ctrPersonCardWithFilter()
        {
            InitializeComponent();
        }
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = onPersonSelected;
            if (handler != null)
            {
                handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }
            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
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

        int _PersonID = -1;

        public int PersonID
        {
            get { return ctrPersonCard1.PersonID; }
        }

        public clsPeople PersonSelectedInfo
        {
            get { return ctrPersonCard1.GetPersonInfo; }
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFiter.SelectedIndex = 1;
            txtFilter.Text = PersonID.ToString();
            FindNow();
        }

        private void FindNow()
        {
            switch (cbFiter.Text)
            {
                case "Person ID":
                    ctrPersonCard1.LoadPersonInfo(int.Parse(txtFilter.Text));
                    break;

                case "National No":
                    ctrPersonCard1.LoadPersonInfo(txtFilter.Text);
                    break;

                default:
                    break;
            }

            if (onPersonSelected != null && FilterEnabled)
            {
                PersonSelected(PersonID);
            }
        }

        private void cbFiter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if (cbFiter.Text == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("this field is required", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FindNow();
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

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }

        public void DataBackEvent(object sender, int PersonID)
        {
            txtFilter.Text = PersonID.ToString();
            ctrPersonCard1.LoadPersonInfo(PersonID);
        }
        public void FilterFocus()
        {
            txtFilter.Focus();
        }
        private void ctrPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFiter.SelectedIndex = 0;
            txtFilter.Focus();
        }
    }
}
