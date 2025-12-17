using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsUsers
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int UsersID { get; set; }
        public int PersonID { get; set; }
        public clsPeople PersonInfo; 
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
       
        public clsUsers()
        {
           this.UsersID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            Mode = enMode.AddNew;
        }

       private clsUsers(int UsersID,int PersonID,string UserName, string Password, bool IsActive)
        {
            this.UsersID =UsersID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPeople.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }

        public static clsUsers Find(int UsersID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

           
            if (clsUserData.GetUsersInfoByID(UsersID,ref PersonID,ref UserName ,ref Password,ref IsActive))
            {
                return new clsUsers(UsersID,PersonID,UserName,Password,IsActive);
            }
            else
                return null;
        }

       

        public static clsUsers Find(string UserName,string Password)
        {
            int UsersID = -1;
            int PersonID = -1;
            bool IsActive = false;


            if (clsUserData.GetUsersInfoByUserNameAndPassword(UserName, ref UsersID, ref PersonID,  Password, ref IsActive))
            {
                return new clsUsers(UsersID, PersonID, UserName, Password, IsActive);
            }
            else
                return null;
        }

        private bool _AddNewUsers()
        {
            this.UsersID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UsersID != -1);
        }
        private bool _UpdateUsers()
        {
            return clsUserData.UpdateUsers(this.UsersID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                   
                    if (_AddNewUsers())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    { return false; }
                case enMode.Update:
                    return _UpdateUsers();
            }
            return false;
        }

        public static bool IsUsersExist(string NationalNo)
        {
            return clsUserData.IsUsersExist(NationalNo);
        }
        public static bool IsUsersExist(int UsersID)
        {
            return clsUserData.IsUsersExist(UsersID);
        }
        public static bool DeleteUsers(int UsersID)
        {
            return clsUserData.DeleteUsers(UsersID);
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool ChangePassword(int UserID, string Password)
        {
            return clsUserData.ChangePassword(UserID, Password);
        }

        
    }
}
