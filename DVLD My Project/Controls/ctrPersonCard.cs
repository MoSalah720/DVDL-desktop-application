using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class ctrPersonCard : UserControl
    {
        int _PersonID=-1;
        clsPeople _People;

        public int PersonID { get { return _PersonID; } }

        public clsPeople GetPersonInfo {  get { return _People; } }
        public ctrPersonCard()
        {
            InitializeComponent();
        }
      
        public void LoadPersonInfo(int PersonID)
        {
            _People = clsPeople.Find(PersonID);

            if (_People==null)
            {
                ResetPersonInfo();
                MessageBox.Show("No person with PersonID: " + PersonID.ToString() + "", "error");

                return;
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _People = clsPeople.Find(NationalNo);

            if (_People == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No person with NationalNo: " + NationalNo+ "", "error");

                return;
            }

            _FillPersonInfo();
        }
        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lbPersonID.Text = "[????]";
            lbNationalLD.Text = "[????]";
            lbName.Text = "[????]";
            lbGendor.Text = "[????]";
            lbEmail.Text = "[????]";
            lbPhone.Text = "[????]";
            lbDateOfBirth.Text = "[????]";
            lbCountry.Text = "[????]";
            lbAddress.Text = "[????]";
            pbpPersonImage.Image = Resources.man;

        }
        private void _FillPersonInfo()
        {
            _PersonID = _People.PersonID;
            lbPersonID.Text = _PersonID.ToString();
            lbName.Text = _People.FullName;
            lbNationalLD.Text = _People.NationalNo;
            if (_People.Gendor == 0)
            {
                lbGendor.Text = "M";
            }
            else
            {
                lbGendor.Text = "F";
            }
            lbEmail.Text = _People.Email;
            lbAddress.Text = _People.Address;
            lbDateOfBirth.Text = _People.DateOfBirth.ToShortDateString();
            lbPhone.Text = _People.Phone;
            lbCountry.Text = clsCountry.Find(_People.NationalityCountryID).CountryName;
            _LoadPersonImage();
        }

        private void _LoadPersonImage()
        {
            if (_People.Gendor==0)
            {
                pbpPersonImage.Image=Resources.man;
            }
            else
            {
                pbpPersonImage.Image = Resources.woman;
            }

            string ImagePath = _People.ImagePath;
            if (ImagePath!="")
            {
                if (File.Exists(ImagePath))
                    pbpPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not found this image" + ImagePath, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        
        private void lbEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            frmAddEditPerson frm = new frmAddEditPerson(_PersonID);
            frm.ShowDialog();
            LoadPersonInfo(_PersonID);

        }
    }
}
