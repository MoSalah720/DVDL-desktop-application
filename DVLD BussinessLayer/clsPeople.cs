using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLDDataAccessLayer;

namespace DVLD_BussinessLayer
{
    public class clsPeople
    {
        public enum enMode { AddNew=0,Update=1}
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName {  get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }

        public string FullName
        {
            get
            {
               return $"{FirstName} {SecondName} {ThirdName} {LastName}".Trim();
            }
        }
        public DateTime DateOfBirth { get; set; } 
        public byte Gendor {  get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }

        public clsCountry CountryInfo;

        private string _ImagePath;
        public string ImagePath {
            get { return _ImagePath; }
            set { _ImagePath = value; } 
        }

        public clsPeople()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = 0;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            this.Mode = enMode.AddNew;
        }

        private clsPeople(int PersonID, string NationalNo, string FirstName,
             string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gendor,
             string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.CountryInfo = clsCountry.Find(this.NationalityCountryID);
            this.ImagePath = ImagePath;
            this.Mode = enMode.Update;
        }

        public static clsPeople Find(int PersonID)
        {
            string NationalNo = "", FirstName = "",  SecondName = "",ThirdName = "",LastName = "", Address = "",
            Phone = "",Email = "", ImagePath = "";

            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = 0;
             int NationalityCountryID = -1;

            if (clsPeopleData.GetPersonInfoByID(PersonID,ref NationalNo,ref FirstName,ref SecondName,ref ThirdName,ref LastName,
                ref DateOfBirth,ref Gendor,ref Address,ref Phone,ref Email,ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(PersonID,
                NationalNo,
                FirstName,
                SecondName,
                ThirdName,
                LastName,
                DateOfBirth,
                Gendor,
                Address,
                Phone,
                Email,
                NationalityCountryID,
                ImagePath);
            }
            else
                return null;
        }

        public static clsPeople Find(string NationalNo)
        {
            int PersonID = -1;
                string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "",
            Phone = "", Email = "", ImagePath = "";

            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = 0;
            int NationalityCountryID = -1;

            if (clsPeopleData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(PersonID,
                NationalNo,
                FirstName,
                SecondName,
                ThirdName,
                LastName,
                DateOfBirth,
                Gendor,
                Address,
                Phone,
                Email,
                NationalityCountryID,
                ImagePath);
            }
            else
                return null;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleData.AddNewPeron(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                 this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (this.PersonID!=-1);
        }
        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                 this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public  bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (IspersonExist(this.NationalNo))
                    {
                        return false;
                    }

                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        { return false; }
                    case enMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }

        public static bool IspersonExist(string NationalNo)
        {
            return clsPeopleData.IsPersonExist(NationalNo);
        }
        public static bool IspersonExist(int PersonID)
        {
            return clsPeopleData.IsPersonExist(PersonID);
        }
        public static bool DeletePerson(int PersonID)
        {
            return clsPeopleData.DeletePerson(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            return clsPeopleData.GetAllPeople();
        }

       //public static DataTable GetPeopleBy(string ColumnName,object Value)
       // {
       //     return clsPeopleData.GetPeopleBy(ColumnName,Value); 
       // }
    }
}
