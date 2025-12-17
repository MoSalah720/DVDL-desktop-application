using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime=1, Renew=2, ReplacementforDamaged=3,  ReplacementforLost=4 };
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }

        public clsApplications ApplicationInfo;
        public int DriverID { get; set; }

        public clsDrivers DriverInfo;
        public int LicenseClass { get; set; }
        public clsLicenseClasses LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string Notes { get; set; }
        public Decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUserInfo;

        public clsDetainedLicense DetainedLicenseInfo { get; set; }

        public bool IsDetained { get { return clsDetainedLicense.IsLicenseDetained(this.LicenseID); } }
        public string IssueReasonText
        {
            get
            {
                switch(IssueReason)
                {
                    case enIssueReason.FirstTime:
                        return "First Time";
                    case enIssueReason.Renew:
                        return "Renew";
                    case enIssueReason.ReplacementforDamaged:
                        return "Replacement for Damaged";
                    case enIssueReason.ReplacementforLost:
                        return "Replacement for Lost";
                    default:
                        return "Unknown";

                }
            }
        }
        public clsLicense()

        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;    
            this.IsActive = true;
            this.IssueReason = 0;
            this.CreatedByUserID = -1;
            Mode = enMode.AddNew;

        }

        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
           DateTime IssueDate, DateTime ExpirationDate, string Notes, Decimal PaidFees, bool IsActive,
           enIssueReason IssueReason, int CreatedByUserID)

        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.ApplicationInfo= clsApplications.Find(ApplicationID);
            this.DriverID = DriverID;
            this.DriverInfo= clsDrivers.Find(this.DriverID);
            this.LicenseClass = LicenseClass;
            this.LicenseClassInfo=clsLicenseClasses.Find(this.LicenseClass);
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            this.DetainedLicenseInfo=clsDetainedLicense.FindByLicenseID(this.LicenseID);

            Mode = enMode.Update;

        }

        private bool _AddNewLicense()
        {
            //call DataAccess Layer 

            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID,this.DriverID,this.LicenseClass,this.IssueDate,this.ExpirationDate
                ,this.Notes,this.PaidFees,this.IsActive,(byte)this.IssueReason,this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsLicenseData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate
                , this.Notes, this.PaidFees, this.IsActive,(byte) this.IssueReason, this.CreatedByUserID);

        }

        public static clsLicense Find(int LicenseID)
        {




            int  ApplicationID=-1 , DriverID =-1, CreatedByUserID = -1;
            int LicenseClass = 0;
            DateTime IssueDate=DateTime.Now,ExpirationDate = DateTime.Now;
            string Notes = "";
            byte IssueReason = 0;
            decimal PaidFees = 0;
            bool IsActive = true;
            if (clsLicenseData.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass,ref IssueDate, ref ExpirationDate
                , ref Notes, ref PaidFees, ref IsActive,ref IssueReason,ref CreatedByUserID))

                return new clsLicense( LicenseID,  ApplicationID,  DriverID,  LicenseClass,
            IssueDate,  ExpirationDate,  Notes,  PaidFees,  IsActive,
            (enIssueReason)IssueReason,  CreatedByUserID);
            else
                return null;

        }

       

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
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

        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();

        }

        public static DataTable GetDriverLicense(int DriverID)
        {
            return clsLicenseData.GetDriverLicenses(DriverID);
        }

        public static bool DeleteLicense(int LicenseID)
        {
            return clsLicenseData.DeleteLicense(LicenseID);
        }

        public static bool isLicenseExist(int LicenseID)
        {
            return clsLicenseData.IsLicenseExist(LicenseID);
        }

        public static int GetActiveLicenseIDbyPersonID(int PersonID,int LicenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDbyPersonID(PersonID, LicenseClassID);
        }
        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public bool DeactivateCurrentLicense()
        {
           return clsLicenseData.DeactivateLicense(this.LicenseID);
        }
        public clsLicense RenewLicense(string Note , int CreatedByUserID)
        {
            clsApplications Application=new clsApplications();

            Application.ApplicantPersonID=this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplications.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = clsApplications.enApplicationStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find((int)clsApplications.enApplicationType.RenewDrivingLicense).Fees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.Notes = Note;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.IsActive = true;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if (!NewLicense.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();
            return NewLicense;

        }

        

        public clsLicense Replace(enIssueReason IssueReason,int CreatedByUserID)
        {
            clsApplications Application = new clsApplications();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (IssueReason == enIssueReason.ReplacementforDamaged) ?
                (int)clsApplications.enApplicationType.ReplaceDamagedDrivingLicense :
                (int)clsApplications.enApplicationType.ReplaceLostDrivingLicense;
            Application.ApplicationStatus = clsApplications.enApplicationStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find(Application.ApplicationTypeID).Fees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = this.IssueDate;
            NewLicense.ExpirationDate =this.ExpirationDate;
            NewLicense.PaidFees = 0;
            NewLicense.IssueReason = clsLicense.enIssueReason.ReplacementforDamaged;
            NewLicense.IsActive = true;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if (!NewLicense.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();
            return NewLicense;

        }


        public bool ReleasedDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            clsApplications Application= new clsApplications();
            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplications.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus = clsApplications.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find((int)clsApplications.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            Application.CreatedByUserID = ReleasedByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }
            ApplicationID = Application.ApplicationID;

            return this.DetainedLicenseInfo.ReleaseDetainedLicense(ReleasedByUserID, ApplicationID);


        }

        

    }
}
