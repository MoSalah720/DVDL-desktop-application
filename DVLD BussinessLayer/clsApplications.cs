using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsApplications
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };

        public enum enApplicationStatus { New=1,Cancelled=2,Completed=3};


        public int ApplicationID { set; get; }
        public int ApplicantPersonID {  set; get; }

        public clsPeople PersonInfo {  set; get; }

        public string ApplicatFullName { get {return clsPeople.Find(ApplicantPersonID).FullName; } } 
        public DateTime ApplicationDate {  set; get; }
        public int ApplicationTypeID {  set; get; }
        public clsApplicationTypes ApplicationTypeInfo;
        public enApplicationStatus ApplicationStatus {  set; get; }
        public DateTime LastStatusDate {  set; get; }

        public string StatusText
        {
            get
            {
                switch(ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "UnKnown";
                }
            }
        }
        public decimal PaidFees {  set; get; }

        public int CreatedByUserID { set; get; }
        public clsUsers CreatedByUserInfo; 


        public clsApplications()

        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees= 0;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;

        }

        private clsApplications(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
            int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID
        )

        {
            this.ApplicationID=ApplicationID;
            this.ApplicantPersonID=ApplicantPersonID;
            this.PersonInfo = clsPeople.Find(ApplicantPersonID);
            this.ApplicationDate=ApplicationDate;
            this.ApplicationTypeID=ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate=LastStatusDate;
            this.PaidFees=PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.ApplicationTypeInfo = clsApplicationTypes.Find(ApplicationTypeID);
            this.CreatedByUserInfo = clsUsers.Find(CreatedByUserID);
            Mode = enMode.Update;

        }

        private bool _AddNewApplicationsClass()
        {
            //call DataAccess Layer 

            this.ApplicationID = clsApplicationsData.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate,this.ApplicationTypeID
                , (byte)this.ApplicationStatus,this.LastStatusDate , this.PaidFees, this.CreatedByUserID);

            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplicationsClass()
        {
            //call DataAccess Layer 

            return clsApplicationsData.UpdateApplication(this.ApplicationID,this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID
                , (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);

        }

        public static clsApplications Find(int ApplicationID)
        {
            int ApplicantPersonID = -1;
            DateTime ApplicationDate = DateTime.Now; int ApplicationTypeID = -1;
            byte ApplicationStatus = 1; DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = 0; int CreatedByUserID = -1;

            bool IsFound = clsApplicationsData.GetApplicationInfoByID
                                (
                                    ApplicationID, ref ApplicantPersonID,
                                    ref ApplicationDate, ref ApplicationTypeID,
                                    ref ApplicationStatus, ref LastStatusDate,
                                    ref PaidFees, ref CreatedByUserID
                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new clsApplications(ApplicationID, ApplicantPersonID,
                                     ApplicationDate, ApplicationTypeID,
                                    (enApplicationStatus)ApplicationStatus, LastStatusDate,
                                     PaidFees, CreatedByUserID);
            else
                return null;

        }

        public static clsApplications FindByPersonID(int  ApplicantPersonID)
        {
            int ApplicationID = -1;
            DateTime ApplicationDate = DateTime.Now; int ApplicationTypeID = -1;
            byte ApplicationStatus = 1; DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = 0; int CreatedByUserID = -1;

            bool IsFound = clsApplicationsData.GetApplicationInfoByPersonID
                                (
                                    ref ApplicationID,  ApplicantPersonID,
                                    ref ApplicationDate, ref ApplicationTypeID,
                                    ref ApplicationStatus, ref LastStatusDate,
                                    ref PaidFees, ref CreatedByUserID
                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new clsApplications(ApplicationID, ApplicantPersonID,
                                     ApplicationDate, ApplicationTypeID,
                                    (enApplicationStatus)ApplicationStatus, LastStatusDate,
                                     PaidFees, CreatedByUserID);
            else
                return null;
        }
        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationsClass())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplicationsClass();

            }




            return false;
        }

        public static DataTable GetAllApplications()
        {
            return clsApplicationsData.GetAllApplications();

        }

        public static bool DeleteApplications(int ApplicationID)
        {
            return clsApplicationsData.DeleteApplication(ApplicationID);
        }

        public bool Delete()
        {
            return clsApplications.DeleteApplications(this.ApplicationID);
        }

        public static bool isApplicationsExist(int ApplicationID)
        {
            return clsApplicationsData.IsApplicationExist(ApplicationID);
        }

        public bool Cancel()
        {
            return clsApplicationsData.UpdateStaus(ApplicationID, 2);
        }

        public bool SetComplete()
        {
            return clsApplicationsData.UpdateStaus(ApplicationID, 3);
        }
        
        public static bool DoesPersonHasActiveApplication(int ApplicationTypeID, int PersonID)
        {
            return clsApplicationsData.DoesPersonHasActiveApplication(ApplicationTypeID, PersonID);
        }

        public  bool DoesPersonHasActiveApplication()
        {
            return clsApplicationsData.DoesPersonHasActiveApplication(ApplicationID, ApplicantPersonID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplications.enApplicationType ApplicationTypeID)
        {
            return clsApplicationsData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplications.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationsData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplications.enApplicationType ApplicationTypeID)
        {
            return GetActiveApplicationID(this.ApplicantPersonID, ApplicationTypeID);
        }
    }
}
