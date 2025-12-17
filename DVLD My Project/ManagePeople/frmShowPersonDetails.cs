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
    public partial class frmShowPersonDetails : Form
    {
        public frmShowPersonDetails(int PersonID)
        {
            InitializeComponent();
            personalDetailsControl1.LoadPersonInfo(PersonID);
        }

        public frmShowPersonDetails(string NationalNo)
        {
            InitializeComponent();
            personalDetailsControl1.LoadPersonInfo(NationalNo);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void personalDetailsControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
