using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsLocalDrivingLicenseApplication:clsApplications
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int LocalDrivingLicenseApplicationID { set; get; }


        public int LicenseClassID { set; get; }
        public clsLicenseClasses LicenseClassesInfo;

        public string GetFullName
        {
            get
            {
                return clsPeople.Find(ApplicantPersonID).FullName;
            }
        }
        public clsLocalDrivingLicenseApplication()

        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;

        }

        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID,int LicenseClassID,
             int ApplicantPersonID, DateTime ApplicationDate,
            int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)

        {
           
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationStatus= ApplicationStatus;
            this.ApplicationTypeID = (int)ApplicationTypeID;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;
            this.LicenseClassesInfo = clsLicenseClasses.Find(LicenseClassID);

            Mode = enMode.Update;

        }

        private bool _AddNewLocalDriverLicenseApplication()
        {
            //call DataAccess Layer 

            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsData.AddNewLocalDrivingLicenseApplication(this.ApplicationID,this.LicenseClassID);
                
            return (this.LocalDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            //call DataAccess Layer 

            return clsLocalDrivingLicenseApplicationsData.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID, this.ApplicationID,this.LicenseClassID);

        }

        public static clsLocalDrivingLicenseApplication Find(int LocalDrivingLicenseApplicationsID)
        {

            int ApplicationID = -1, LicenseClassID = -1;

            bool isFound = clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationInfoByID(LocalDrivingLicenseApplicationsID, ref ApplicationID, ref LicenseClassID);



            if (isFound)
            {
                clsApplications Applications = clsApplications.Find(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationsID, ApplicationID, LicenseClassID,Applications.ApplicantPersonID
                    ,Applications.ApplicationDate,Applications.ApplicationTypeID,Applications.ApplicationStatus,Applications.LastStatusDate,
                    Applications.PaidFees,Applications.CreatedByUserID);

            }   
            else
                return null;

        }

        public static clsLocalDrivingLicenseApplication FindbyApplicationID(int ApplicationID)
        {

            int LocalDrivingLicenseApplicationID = -1,LicenseClassID = -1;



            if (clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationInfoByApplicationID(ApplicationID, ref LocalDrivingLicenseApplicationID,ref LicenseClassID))
            {
                clsApplications Applications = clsApplications.Find(ApplicationID);

                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID, Applications.ApplicantPersonID
                        , Applications.ApplicationDate, Applications.ApplicationTypeID, Applications.ApplicationStatus, Applications.LastStatusDate,
                        Applications.PaidFees, Applications.CreatedByUserID);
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
                    if (_AddNewLocalDriverLicenseApplication())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLocalDrivingLicenseApplication();

            }




            return false;
        }

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationsData.GetAllLocalDrivingLicenseApplication();

        }

        public bool Delete()
        {
            bool IsLocalDrivingApplicationDeleted = false;
            bool IsBaseApplicationDeleted = false;
            //First we delete the Local Driving License Application
            IsLocalDrivingApplicationDeleted = clsLocalDrivingLicenseApplicationsData.DeleteLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID);

            if (!IsLocalDrivingApplicationDeleted)
                return false;
            //Then we delete the base Application
            IsBaseApplicationDeleted = base.Delete();
            return IsBaseApplicationDeleted;

        }

        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplication);
        }

        public static bool isLocalDriverLicenseApplicationExist(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.IsLocalDrivingLicenseApplicationExist(LocalDrivingLicenseApplication);
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID, int LicenseClassID)
        {
            return clsLocalDrivingLicenseApplicationsData.IsPersonHasActiveApplicationForClass(PersonID, LicenseClassID);
        }
        public static byte GetPassedTestCount(int LocalDrivingLicnseApplicationID)
        {
            return clsTests.GetPassedTestCount(LocalDrivingLicnseApplicationID);
        }
        public  byte GetPassedTestCount()
        {
            return clsTests.GetPassedTestCount(this.LocalDrivingLicenseApplicationID);
        }

        public static bool GetVisionTestResult(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.GetVisionTestResult(LocalDrivingLicenseApplication);
        }

        public static bool GetWrittenTestResult(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.GetWrittenTestResult(LocalDrivingLicenseApplication);
        }
        public static bool GetStreetTestResult(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.GetStreetTestResult(LocalDrivingLicenseApplication);
        }

        public static bool UpdateStatus(int LocalDrivingLicenseApplication)
        {
            return clsLocalDrivingLicenseApplicationsData.UpdateStatus(LocalDrivingLicenseApplication);
        } 

        public bool DoesAttendTheExam(clsTestTypes.enTestMode TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.DoesAttendTheExam(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public int TotalTrailPerTest(clsTestTypes.enTestMode TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.TotalTrailPerTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public static bool isThereAnScheduledTest(int  LocalDrivingLicenseApplicationID,clsTestTypes.enTestMode TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.isThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public  bool isThereAnScheduledTest( clsTestTypes.enTestMode TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.isThereAnActiveScheduledTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool DoesPassedTestType(clsTestTypes.enTestMode TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.DoesPassedTestType(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public clsTests GetLastTestByTestType(clsTestTypes.enTestMode TestTypeID)
        {
            return clsTests.FindLastTestInfoByPersonIDAndLicenseClass(this.ApplicantPersonID,this.LicenseClassID, TestTypeID);
        }
        public bool PassedAllTests()
        {
            return clsTests.PassedAllTests(this.LocalDrivingLicenseApplicationID);
        }
        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDbyPersonID(this.ApplicantPersonID, this.LicenseClassID);
        }

        public int IssueDrivingLicenseForTime(string Notes,int CreatedByUserID)
        {
            int DriverID = -1;
            clsDrivers Driver = clsDrivers.Find(DriverID);
            if (Driver == null)
            {
                Driver=new clsDrivers();
                Driver.PersonID = this.ApplicantPersonID;
                Driver.CreatedByUserID = CreatedByUserID;

                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;

            }

            clsLicense license = new clsLicense();
            license.ApplicationID = this.ApplicationID;
            license.DriverID = DriverID;
            license.LicenseClass = this.LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassesInfo.DefaultValidityLength);
            license.PaidFees = this.LicenseClassesInfo.ClassFees;
            license.Notes = Notes;
            license.IssueReason = clsLicense.enIssueReason.FirstTime;
            license.IsActive = true;
            license.CreatedByUserID = CreatedByUserID;

            if (license.Save())
            {
                this.SetComplete();
                return license.LicenseID;
            }
            else
            {
                return -1;
            }


        }
    }
}
