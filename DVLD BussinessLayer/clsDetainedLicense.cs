using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DetainID { set; get; }

        public int LicenseID {  set; get; }

        public DateTime DetainedDate { set; get; }
        public decimal FineFees {  set; get; }

        public int CreatedByUserID {  set; get; }

        public clsUsers CreatedByUserInfo;
        public bool IsReleased {  set; get; }

        public DateTime ReleasedDate {  set; get; }


        public int ReleasedUserID { set; get; }

        public clsUsers ReleasedUserInfo;

        public int ReleasedApplicationID {  set; get; }





        public clsDetainedLicense()

        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainedDate= DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleasedDate = DateTime.MaxValue;
            this.ReleasedUserID = -1;
            this.ReleasedApplicationID = -1;
            Mode = enMode.AddNew;

        }

        private clsDetainedLicense( int DetainID,int LicenseID, DateTime DetainedDate, Decimal FineFees
            , int CreatedByUserID, bool IsReleased, DateTime ReleasedDate,int ReleasedByUserID,int ReleasedApplicationID)

        {
           

            this.DetainID= DetainID;
            this.LicenseID = LicenseID;
            this.DetainedDate = DetainedDate;
            this.FineFees = FineFees;
            this.CreatedByUserID= CreatedByUserID;
            this.CreatedByUserInfo=clsUsers.Find(CreatedByUserID);
            this.IsReleased = IsReleased;
            this.ReleasedDate = ReleasedDate;
            this.ReleasedUserID= ReleasedByUserID;
            this.ReleasedUserInfo = clsUsers.Find(ReleasedByUserID);
            this.ReleasedApplicationID= ReleasedApplicationID;

            Mode = enMode.Update;

        }

        private bool _AddNewDetainedLicense()
        {
            //call DataAccess Layer 

            this.DetainID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID,this.DetainedDate,this.FineFees,this.CreatedByUserID);

            return (this.DetainID != -1);
        }

        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainID, this.LicenseID, this.DetainedDate, this.FineFees, this.CreatedByUserID);

        }

        public static clsDetainedLicense Find(int DetainID)
        {

            int LicenseID = -1; DateTime DetainDate = DateTime.Now;
            decimal FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.MaxValue;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByID(DetainID,
            ref LicenseID, ref DetainDate,
            ref FineFees, ref CreatedByUserID,
            ref IsReleased, ref ReleaseDate,
            ref ReleasedByUserID, ref ReleaseApplicationID))

                return new clsDetainedLicense(DetainID,
                     LicenseID, DetainDate,
                     FineFees, CreatedByUserID,
                     IsReleased, ReleaseDate,
                     ReleasedByUserID, ReleaseApplicationID);
            else
                return null;

        }

        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {

            int DetainID = -1; DateTime DetainDate = DateTime.Now;
            decimal FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.MaxValue;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(LicenseID,
            ref DetainID, ref DetainDate,
            ref FineFees, ref CreatedByUserID,
            ref IsReleased, ref ReleaseDate,
            ref ReleasedByUserID, ref ReleaseApplicationID))

                return new clsDetainedLicense(DetainID,
                     LicenseID, DetainDate,
                     FineFees, CreatedByUserID,
                     IsReleased, ReleaseDate,
                     ReleasedByUserID, ReleaseApplicationID);
            else
                return null;

        }



        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicense())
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

        public static DataTable GetAllDetainedLicense()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();

        }

       
        
        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
        }

        public  bool ReleaseDetainedLicense(int ReleaseByUserID,int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainID, ReleaseByUserID, ReleaseApplicationID);
        }

    }
}
