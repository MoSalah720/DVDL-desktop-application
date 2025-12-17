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
    public partial class frmLicenseHistory : Form
    {


        int _PersonID = -1;
        public frmLicenseHistory()
        {
            InitializeComponent();
        }

        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            this._PersonID=PersonID;
        }

        private void btnCLose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            if (_PersonID!=-1)
            {
                ctrPersonCardWithFilter1.LoadPersonInfo(_PersonID);
                ctrPersonCardWithFilter1.FilterEnabled = false;
                ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                ctrPersonCardWithFilter1.FilterEnabled = true;
                ctrPersonCardWithFilter1.FilterFocus();
            }
        }

        private void ctrPersonCardWithFilter1_onPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
            {
                ctrlDriverLicenses1.Clear();
            }
            else
                ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
        }
    }
}
