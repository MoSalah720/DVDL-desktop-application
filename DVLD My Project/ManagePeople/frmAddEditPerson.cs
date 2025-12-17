using DVLD_BussinessLayer;
using DVLD_My_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmAddEditPerson : Form
    {
        enum enMode { AddNew = 0, Update = 1 }
        enum enGender { Male=0, Female=1 }
        enMode Mode = enMode.AddNew;
        int _PersonID = -1;
        clsPeople _People;

        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        public frmAddEditPerson()
        {
            InitializeComponent();
            this._PersonID = -1;
            Mode=enMode.AddNew;
        }
        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            this._PersonID = PersonID;
             Mode = enMode.Update;
            

        }
        private void _FillCountriesComboBox()
        {
            DataTable dt = clsCountry.GetAllCountries();
            foreach (DataRow Row in dt.Rows)
            {
                cbCountry.Items.Add(Row["CountryName"]);
            }
        }

        private void _ResetDefaultValue()
        {
            _FillCountriesComboBox();
            if (Mode==enMode.AddNew)
            {
                lbMode.Text = "Add New Person";
                _People = new clsPeople();
            }
            else
            {
                lbMode.Text = "Edit Person";
            }
            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");
            if (rbMale.Checked)
                 pbPersonImage.Image = Resources.man;
            
            else
                pbPersonImage.Image = Resources.woman;

            llRemoveImage.Visible = (pbPersonImage.ImageLocation != null);

            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);   
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);    
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;       


            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            rbMale.Checked = true;
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtNationalID.Text = "";

        }

        private void _LoadData()
        {
            _FillCountriesComboBox();
            cbCountry.SelectedIndex = 0;

            
          

            _People = clsPeople.Find(_PersonID);

            if (_People == null)
            {
                MessageBox.Show("PersonID "+_PersonID +" Not Found!!");
                this.Close();
                return;
            }
            lbMode.Text = "Update PersonID :" + _PersonID;
            lbPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = _People.FirstName;
            txtSecondName.Text = _People.SecondName;
            txtThirdName.Text = _People.ThirdName;
            txtLastName.Text = _People.LastName;
            txtEmail.Text = _People.Email;
            if (_People.Gendor == 0)
            {
                rbMale.Checked = true;
            }
            else
            {
                rbFemale.Checked = true;
            }
            txtNationalID.Text = _People.NationalNo;
            txtPhone.Text = _People.Phone;
            txtAddress.Text = _People.Address;
            dtpDateOfBirth.Value = _People.DateOfBirth;
            cbCountry.SelectedIndex = cbCountry.FindString(_People.CountryInfo.CountryName);
            try
            {
                if (_People.ImagePath != "")
                {
                    pbPersonImage.ImageLocation = _People.ImagePath;
                }
            }
            catch
            {
                pbPersonImage.Image = Properties.Resources.man;
            }

            llRemoveImage.Visible = (_People.ImagePath != "");


        }

       

       
        private bool ValidateInputs()
        {
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtNationalID.Text))
            {
                errorProvider1.SetError(txtNationalID, "NationalID is requried");
                isValid = false;
            }
            else if (clsPeople.IspersonExist(txtNationalID.Text) && Mode == enMode.AddNew)
            {
                errorProvider1.SetError(txtNationalID, "NationalID already exists!");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtNationalID, "");

            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "FirstName is requried");
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                errorProvider1.SetError(txtSecondName, "SecondName is requried");
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "LastName is requried");
                isValid = false;
            }
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider1.SetError(txtEmail, "Invalid Email format!");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }
            int age = DateTime.Now.Year - dtpDateOfBirth.Value.Year;
            if (dtpDateOfBirth.Value.Date > DateTime.Now.AddYears(-age))
            {
                age--;
            }
            if (age < 18)
            {
                errorProvider1.SetError(dtpDateOfBirth, "Age must be at least 18");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(dtpDateOfBirth, "");

            }

            return isValid;


        }
      

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void llOpenFileDialoge_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
            }
        }

        private bool _HandlePersonImage()
        {
            if (_People.ImagePath!=pbPersonImage.ImageLocation)
            {
                if (_People.ImagePath!="")
                {
                    try
                    {
                        File.Delete(_People.ImagePath);
                    }
                    catch
                    {

                    }
                }
                if (pbPersonImage.ImageLocation!=null)
                {
                    string SourceFileImage = pbPersonImage.ImageLocation.ToString();
                    if (clsUtil.CopyImageToProjectFolder(ref SourceFileImage))
                    {
                        pbPersonImage.ImageLocation = SourceFileImage;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying File ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                
            }
            return true;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            //if (!ValidateInputs())
            //    return;
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Field not valid put the mouse over the icon !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandlePersonImage())
            {
                return;
            }

            int CountryID = clsCountry.Find(cbCountry.Text).ID;
            if (Mode == enMode.AddNew)
            {
                _People = new clsPeople();
            }
            _People.FirstName = txtFirstName.Text.Trim();
            _People.SecondName = txtSecondName.Text.Trim();
            _People.ThirdName = txtThirdName.Text.Trim();
            _People.LastName = txtLastName.Text.Trim();
            _People.Email = txtEmail.Text.Trim();
            _People.Phone = txtPhone.Text.Trim();
            _People.Address = txtAddress.Text.Trim();
            _People.NationalNo = txtNationalID.Text.Trim();
            _People.DateOfBirth = dtpDateOfBirth.Value;
            _People.NationalityCountryID = CountryID;
            if (rbMale.Checked)
            {
                _People.Gendor = (byte)enGender.Male;
            }
            else
            {
                _People.Gendor = (byte)enGender.Female;
            }
            if (pbPersonImage.ImageLocation != null)
            {
                _People.ImagePath = pbPersonImage.ImageLocation;
            }
            else
                _People.ImagePath = "";

            if (_People.Save())
            {
                lbPersonID.Text = _People.PersonID.ToString();
                Mode = enMode.Update;
                lbMode.Text = "Update PersonId: " ;

                MessageBox.Show("Person Saved Successfully","saved",MessageBoxButtons.OK);
                DataBack?.Invoke(this, _People.PersonID);
            }
            else
            {
                MessageBox.Show("Person Not Saved");
            }

            if (Mode == enMode.Update)
            {
               
            }
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation==null)
            {
                pbPersonImage.Image = Resources.man;
            }
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Resources.woman;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;

            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.man;

            }
            else
                pbPersonImage.Image = Resources.woman;

            llRemoveImage.Visible=false;
        }

        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();

            if (Mode == enMode.Update)
            {
                _LoadData();

            }
        }
        
        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrWhiteSpace(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp,"This field require value");
            }
            else
            {
                errorProvider1.SetError(Temp, null);

            }
        }

        private void txtNationalID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalID, "This field require value");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalID, null);

            }
            if (txtNationalID.Text.Trim()!=_People.NationalNo&&clsPeople.IspersonExist(txtNationalID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalID, "this National Number null is used by other user");
            }
            else
            {
                errorProvider1.SetError(txtNationalID, null);

            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text=="")
                return;
            
            if (!clsValidation.ValidateEmail(txtEmail.Text.Trim()))
            {
                e.Cancel=true;
                errorProvider1.SetError(txtEmail, "Invalid Email Format!!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);

            }
        }
    }
}
