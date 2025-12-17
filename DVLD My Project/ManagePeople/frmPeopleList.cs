using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BussinessLayer;

namespace DVLD_My_Project
{
    public partial class frmPeopleList : Form
    {
        private static DataTable _dtAllPeople= clsPeople.GetAllPeople();

        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");
        public frmPeopleList()
        {
            InitializeComponent();
        }

        private void _RefreshPeople()
        {


        _dtAllPeople = clsPeople.GetAllPeople();

        _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");

        DGVListPeople.DataSource = _dtPeople;
         lbNumberOfRecord.Text = DGVListPeople.Rows.Count.ToString();
        }

        private void frmPeopleList_Load(object sender, EventArgs e)
        {
            DGVListPeople.DataSource = _dtPeople;
            cbFiltering.SelectedIndex = 0;
            lbNumberOfRecord.Text = DGVListPeople.Rows.Count.ToString();
            if (DGVListPeople.Rows.Count > 0)
            {

                DGVListPeople.Columns[0].HeaderText = "Person ID";
                DGVListPeople.Columns[0].Width = 110;

                DGVListPeople.Columns[1].HeaderText = "National No.";
                DGVListPeople.Columns[1].Width = 120;


                DGVListPeople.Columns[2].HeaderText = "First Name";
                DGVListPeople.Columns[2].Width = 120;

                DGVListPeople.Columns[3].HeaderText = "Second Name";
                DGVListPeople.Columns[3].Width = 140;


                DGVListPeople.Columns[4].HeaderText = "Third Name";
                DGVListPeople.Columns[4].Width = 120;

                DGVListPeople.Columns[5].HeaderText = "Last Name";
                DGVListPeople.Columns[5].Width = 120;

                DGVListPeople.Columns[6].HeaderText = "Gendor";
                DGVListPeople.Columns[6].Width = 120;

                DGVListPeople.Columns[7].HeaderText = "Date Of Birth";
                DGVListPeople.Columns[7].Width = 140;

                DGVListPeople.Columns[8].HeaderText = "Nationality";
                DGVListPeople.Columns[8].Width = 120;


                DGVListPeople.Columns[9].HeaderText = "Phone";
                DGVListPeople.Columns[9].Width = 120;


                DGVListPeople.Columns[10].HeaderText = "Email";
                DGVListPeople.Columns[10].Width = 170;
            }



        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch(cbFiltering.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Nationality":
                    FilterColumn = "CountryName";
                    break;
                case "Gendor":
                    FilterColumn = "GendorCaption";
                    break;
               
                case "Date Of Birth":
                    FilterColumn = "DateOfBirth";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilter.Text.Trim()==""||FilterColumn=="None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lbNumberOfRecord.Text=DGVListPeople.Rows.Count.ToString();
            }

            if (FilterColumn=="PersonID")
            {
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, txtFilter.Text.Trim());
            }
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilter.Text.Trim());
            lbNumberOfRecord.Text = DGVListPeople.Rows.Count.ToString();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            _RefreshPeople();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            _RefreshPeople();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
                int PersonID = (int)DGVListPeople.CurrentRow.Cells[0].Value;
           
                frmAddEditPerson frm = new frmAddEditPerson(PersonID);
                frm.ShowDialog();
                _RefreshPeople();
            
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete  Person[ " + (int)DGVListPeople.CurrentRow.Cells[0].Value+" ]",
                "Delete", MessageBoxButtons.OKCancel)==DialogResult.OK)
            {
                if (clsPeople.DeletePerson((int)DGVListPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully");
                    _RefreshPeople();

                }
                else
                {
                    MessageBox.Show("Person not Deleted Successfully");
                }
            }
            
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)DGVListPeople.CurrentRow.Cells[0].Value;

            Form frm = new frmShowPersonDetails(PersonID);
            frm.ShowDialog();
        }

        private void cbFiltering_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFiltering.Text != "None");
            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiltering.Text=="Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            }
        }
    }
}
