using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsDrivers
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPeople PersonInfo;
        public string ApplicatFullName { get { return clsPeople.Find(PersonID).FullName; } }

        public int CreatedByUserID { get; set; }

        public clsUsers CreatedUserInfo;
        public DateTime CreatedDate { get; set; }

        public clsDrivers()

        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;
            Mode = enMode.AddNew;

        }

        private clsDrivers(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)

        {
            this.DriverID=DriverID;
            this.PersonID=PersonID;
            this.PersonInfo = clsPeople.Find(PersonID);
            this.CreatedByUserID=CreatedByUserID;
            this.CreatedUserInfo=clsUsers.Find(CreatedByUserID);
            this.CreatedDate=CreatedDate;


            Mode = enMode.Update;

        }

        private bool _AddNewDriver()
        {
            //call DataAccess Layer 

            this.DriverID = clsDriversData.AddNewDriver(this.PersonID,this.CreatedByUserID,this.CreatedDate);

            return (this.DriverID != -1);
        }

        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsDriversData.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);

        }

        public static clsDrivers Find(int DriverID)
        {

            int PersonID = -1, CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;



            if (clsDriversData.GetDriverInfoByID(DriverID, ref PersonID,ref CreatedByUserID,ref CreatedDate))

                return new clsDrivers(DriverID,PersonID,CreatedByUserID, CreatedDate);
            else
                return null;

        }

        public static clsDrivers FindByPersonID(int PersonID)
        {

            int DriverID = -1, CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;



            if (clsDriversData.GetDriverInfoByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))

                return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
            else
                return null;

        }




        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDriver())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateContact();

            }




            return false;
        }

        public static DataTable GetAllDrivers()
        {
            return clsDriversData.GetAllDrivers();

        }

        public static bool DeleteDriver(int DriverID)
        {
            return clsDriversData.DeleteDriver(DriverID);
        }

        public static bool isDriverExist(int DriverID)
        {
            return clsDriversData.IsDriverExist(DriverID);
        }

        public static DataTable GetDriverLicense(int DriverID)
        {
            return clsLicense.GetDriverLicense(DriverID);
        }

        public static DataTable GetInternationalDriverLicense(int DriverID)
        {
            return clsInternationalLicense.GetInternationalDriverLicense(DriverID);
        }



    }
}
