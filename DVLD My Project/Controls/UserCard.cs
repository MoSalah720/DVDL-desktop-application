using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class UserCard : UserControl
    {

        int _UserID=-1;
        clsUsers _Users;

        public int UserID { get { return UserID; } }



       

        public UserCard()
        {
            InitializeComponent();
        }

        public void _LoadUserInfo(int  UserID)
        {
            _UserID = UserID;
            _Users = clsUsers.Find(UserID);
            if (_Users==null)
            {
                MessageBox.Show("No User With this UserId", "errro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ctrPersonCard1.LoadPersonInfo(_Users.PersonID);
            lbUserID.Text=UserID.ToString();
            lbUserName.Text = _Users.UserName;

            if (_Users.IsActive == true)
            {
                lbIsActive.Text = "Yes";
            }
            else
                lbIsActive.Text = "No";


        }
        
    }
}
