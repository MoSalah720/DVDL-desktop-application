using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_BussinessLayer
{
    public class clsInternationalLicense:clsApplications
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        
        public int DriverID { get; set; }

        public clsDrivers DriverInfo;
       
        public int IssuedUsingLocalLicenseID {  get; set; }

        public clsLicense IssuedUsingLocalLicense;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
      
        public bool IsActive { get; set; }
       

       
        public clsInternationalLicense()

        {
            this.ApplicationTypeID = (int)clsApplications.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;
            Mode = enMode.AddNew;

        }

        private clsInternationalLicense(int ApplicationID, int ApplicantPersonID,
            DateTime ApplicationDate,
             enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
             Decimal PaidFees, int CreatedByUserID, int InternationalLicenseID, int DriverID,
            int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
             bool IsActive)
        {
            base.ApplicationID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplications.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees =PaidFees;
            base    .CreatedByUserID = CreatedByUserID;



            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.DriverInfo = clsDrivers.Find(DriverID);
            this.IssuedUsingLocalLicenseID=IssuedUsingLocalLicenseID;
            this.IssuedUsingLocalLicense=clsLicense.Find(IssuedUsingLocalLicenseID);
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUsers.Find(CreatedByUserID);


            Mode = enMode.Update;

        }

        private bool _AddNewInternationalLicense()
        {
            //call DataAccess Layer 

            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(this.ApplicationID, this.DriverID,this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate , this.IsActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsInternationalLicenseData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);

        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {




            int ApplicationID = -1, DriverID = -1, CreatedByUserID = -1,IssuedUsingLocalLicenseID=-1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = true;
            if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate
                , ref IsActive, ref CreatedByUserID))
            {

                clsApplications Application = clsApplications.Find(ApplicationID);

                return new clsInternationalLicense(Application.ApplicationID,
                    Application.ApplicantPersonID, Application.ApplicationDate,
   (enApplicationStatus)Application.ApplicationStatus, Application.LastStatusDate,
   Application.PaidFees, Application.CreatedByUserID, InternationalLicenseID, DriverID, IssuedUsingLocalLicenseID,
          IssueDate, ExpirationDate, IsActive
           );
            }

              
            else
                return null;

        }



        public bool Save()
        {
            base.Mode = (clsApplications.enMode)Mode;
            if (!base.Save())
            {
                return false;
            }

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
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

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();

        }
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {

            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);

        }

        public static DataTable GetInternationalDriverLicense(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }
        public static bool DeleteInternationalLicense(int InternationalLicenseID)
        {
            return clsInternationalLicenseData.DeleteInternationalLicense(InternationalLicenseID);
        }

        public static bool isInternationalLicenseExist(int InternationalLicenseID)
        {
            return clsInternationalLicenseData.IsInternationalLicenseExist(InternationalLicenseID);
        }

       
        public Boolean IsInternationalLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public bool DeactivateCurrentInternationalLicense()
        {
            return clsInternationalLicenseData.DeactivateInternationalLicense(this.InternationalLicenseID);
        }
        
        public static bool HaveActiveInterNationalLicense(int LocaLicenseID)
        {
            return clsInternationalLicenseData.HaveActiveInterNationalLicense(LocaLicenseID);
        }
       
    }
}
