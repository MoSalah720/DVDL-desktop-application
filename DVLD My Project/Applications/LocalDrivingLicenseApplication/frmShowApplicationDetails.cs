using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_My_Project
{
    public partial class frmShowApplicationDetails : Form
    {
        private int _ApplicationID = -1;

        public frmShowApplicationDetails(int ApplicationID)
        {

            InitializeComponent();
            _ApplicationID = ApplicationID;

        }

        private void frmShowApplicationDetails_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseApplicationDetails1.LoadDrivingLicenseApplictionData(_ApplicationID);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
