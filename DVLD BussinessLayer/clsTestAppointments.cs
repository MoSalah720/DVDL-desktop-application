using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD_BussinessLayer.clsTestTypes;

namespace DVLD_BussinessLayer
{
    public class clsTestAppointments
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID {  get; set; }

        public clsTestTypes.enTestMode TestTypeID { set; get; }


        public int LocalDrivingLicenseApplicationID {  get; set; }

        public clsLocalDrivingLicenseApplication localDrivingLicenseApplication;
        public DateTime AppointmentDate {  get; set; }

        public decimal PaidFees {  get; set; }
        public int CreatedByUserID {  get; set; }
        clsUsers CreatedByUserInfo;
        public bool IsLocked {  get; set; }
        public int RetakeTestApplicationID {  get; set; }
        public clsApplications RetakeTestAppInfo;

        public int TestID
        {
            get { return GetTestID(); }
        }
        public clsTestAppointments()

        {
           this.TestAppointmentID = -1;
            this.TestTypeID = clsTestTypes.enTestMode.VisionTest;
            this.AppointmentDate= DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.RetakeTestApplicationID = -1;
            Mode = enMode.AddNew;

        }

        private clsTestAppointments(int TestAppointmentID, clsTestTypes.enTestMode TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
           decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)

        {
           this.TestAppointmentID= TestAppointmentID;
            this.TestTypeID= TestTypeID;
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.AppointmentDate= AppointmentDate;
            this.PaidFees= PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID= RetakeTestApplicationID;
            RetakeTestAppInfo = clsApplications.Find(RetakeTestApplicationID);

            Mode = enMode.Update;

        }

        private bool _AddNewTestAppointment()
        {
            //call DataAccess Layer 

            this.TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment((int)this.TestTypeID,this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate,this.PaidFees,this.CreatedByUserID,this.IsLocked,this.RetakeTestApplicationID);

            return (this.TestAppointmentID != -1);
        }

        private bool _UpdateTestAppointment()
        {
            //call DataAccess Layer 

            return clsTestAppointmentsData.UpdateTestAppointment(this.TestAppointmentID, (int)this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);

        }

        public static clsTestAppointments Find(int TestAppointmentID)
        {

            int TestTypeID = 1, LocalDrivingLicenseApplicationID = -1,  CreatedByUserID = -1,RetakeTestApplicationID = -1;



            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool IsLocked = false;

            if (clsTestAppointmentsData.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID,ref LocalDrivingLicenseApplicationID
                ,ref AppointmentDate,ref PaidFees,ref CreatedByUserID,ref IsLocked,ref RetakeTestApplicationID))

                return new clsTestAppointments(TestAppointmentID,  (clsTestTypes.enTestMode)TestTypeID,  LocalDrivingLicenseApplicationID
                ,  AppointmentDate, PaidFees, CreatedByUserID, IsLocked,  RetakeTestApplicationID);
            else
                return null;

        }

        public static clsTestAppointments GetLastTestAppointment(int LocalDrivingLicenseApplicationID,clsTestTypes.enTestMode TestTypeID)
        {

            int TestAppointmentID = 1, CreatedByUserID = -1, RetakeTestApplicationID = -1;



            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool IsLocked = false;

            if (clsTestAppointmentsData.GetLastTestAppointment((int) TestTypeID,  LocalDrivingLicenseApplicationID, ref TestAppointmentID
                , ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))

                return new clsTestAppointments(TestAppointmentID, (clsTestTypes.enTestMode)TestTypeID, LocalDrivingLicenseApplicationID
                , AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            else
                return null;

        }



        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestAppointment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTestAppointment();

            }




            return false;
        }

        public static DataTable GetAllTestAppintments()
        {
            return clsTestAppointmentsData.GetAllTestAppointments();

        }

       

        public static bool DeleteTestAppointment(int TestAppointmentID)
        {
            return clsTestAppointmentsData.DeleteTestAppointment(TestAppointmentID);
        }

        public static bool isTestAppointmentExist(int TestAppointmentID)
        {
            return clsTestAppointmentsData.IsTestAppointmentExist(TestAppointmentID);
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID,clsTestTypes.enTestMode enTestType)
        {
            return clsTestAppointmentsData.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID,(int)enTestType);
        }
        public  DataTable GetApplicationTestAppointmentsPerTestType( clsTestTypes.enTestMode enTestType)
        {
            return clsTestAppointmentsData.GetApplicationTestAppointmentsPerTestType(this.LocalDrivingLicenseApplicationID, (int)enTestType);
        }

        public static int GetNumberOfTrailTestPerType(int LocalDrivingLicenseApplicationID, clsTestTypes.enTestMode enTestType)
        {
            return clsTestAppointmentsData.GetNumberOfTrailTestPerType(LocalDrivingLicenseApplicationID, (int)enTestType);
        }

        public  int GetNumberOfTrailTestPerType( clsTestTypes.enTestMode enTestType)
        {
            return clsTestAppointmentsData.GetNumberOfTrailTestPerType(this.LocalDrivingLicenseApplicationID, (int)enTestType);

        }

        public static bool IsThereAnOpenAppointment(int LocalDrivingLicenseApplicationID, clsTestTypes.enTestMode enTestType)
        {
            return clsTestAppointmentsData.IsThereAnOpenAppointment(LocalDrivingLicenseApplicationID, (int)enTestType);
        }

        private int GetTestID()
        {
            return clsTestAppointmentsData.GetTestID(TestAppointmentID);
        }

    }
}
