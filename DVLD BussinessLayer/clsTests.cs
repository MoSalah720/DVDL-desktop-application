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
    public class clsTests 
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestID {  get; set; }

        public clsTestAppointments TestAppointmentInfo;
        public int TestAppointmentID {  get; set; }
        public bool TestResult {  get; set; }
        public string Notes {  get; set; }
        public int CreatedByUserID {  get; set; }

        public clsTests()

        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
           

            Mode = enMode.AddNew;

        }

        private clsTests(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)

        {
           this.TestID=TestID;
            this.TestAppointmentID=TestAppointmentID;
            this.TestResult=TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            this.TestAppointmentInfo = clsTestAppointments.Find(TestAppointmentID);
            Mode = enMode.Update;

        }

        private bool _AddNewTest()
        {
            //call DataAccess Layer 

            this.TestID = clsTestsData.AddNewTest(this.TestAppointmentID,this.TestResult,this.Notes,this.CreatedByUserID);

            return (this.TestID != -1);
        }

        private bool _UpdateTest()
        {
            //call DataAccess Layer 

            return clsTestsData.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);

        }

        public static clsTests Find(int TestID)
        {

            int TestAppointmentID = -1, CreatedByUserID = -1;

            bool TestResult = false;
           string Notes = "";

            if (clsTestsData.GetTestInfoByID(TestID, ref TestAppointmentID,ref TestResult,ref Notes,ref CreatedByUserID))

                return new clsTests(TestID,  TestAppointmentID,  TestResult,  Notes,  CreatedByUserID);
            else
                return null;

        }

       


        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTest())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTest();

            }




            return false;
        }

        public static DataTable GetAllTests()
        {
            return clsTestsData.GetAllTests();

        }

        public static bool DeleteTest(int TestID)
        {
            return clsTestsData.DeleteTest(TestID);
        }

        public static bool isTestExistForAppointment(int TestAppointmentID)
        {
            return clsTestsData.IsTestExistForAppointment(TestAppointmentID);
        }

        public static bool IsTestPassedForAppointment(int TestAppointmentID)
        {
            return clsTestsData.IsTestPassedForAppointment(TestAppointmentID);
        }
       public static byte GetPassedTestCount(int LocalDrivingLicnseApplicationID)
        {
            return clsTestsData.GetPassedTestCount(LocalDrivingLicnseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicnseApplicationID)
        {
            return GetPassedTestCount(LocalDrivingLicnseApplicationID) == 3;

        }
        public static clsTests FindLastTestInfoByPersonIDAndLicenseClass(int PersonID,int LicenseClassID,clsTestTypes.enTestMode TestTypeID)
        {

            int TestAppointmentID = -1, CreatedByUserID = -1, TestID = -1;

            bool TestResult = false;
            string Notes = "";

            if (clsTestsData.GetLastTestInfoByPersonIDAndTestTypeAndLicenseClass(PersonID,LicenseClassID,(int)TestTypeID,ref TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))

                return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            else
                return null;
        }
    }
}
