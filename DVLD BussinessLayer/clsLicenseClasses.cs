using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsLicenseClasses
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int LicenseClassID { set; get; }
        public string ClassName { set; get; }
        public string ClassDescription {  set; get; }
        public byte MinimumAllowedAge {  set; get; }

        public byte DefaultValidityLength {  set; get; }

        public decimal ClassFees {  set; get; }


        public clsLicenseClasses()

        {
           this.LicenseClassID = -1;
            this.ClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = 0;
            this.DefaultValidityLength = 0;
            this.ClassFees = 0;

            Mode = enMode.AddNew;

        }

        private clsLicenseClasses(int LicenseClassID ,string ClassName ,string ClassDescription,
            byte MinimumAllowedAge, byte DefaultValidityLength, decimal ClassFees)

        {
            this.LicenseClassID= LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription= ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
            Mode = enMode.Update;

        }

        private bool _AddNewLicenseClass()
        {
            //call DataAccess Layer 

            this.LicenseClassID = clsLicenseClassesData.AddNewLicenseClass(this.ClassName,this.ClassDescription,this.MinimumAllowedAge
                ,this.DefaultValidityLength,this.ClassFees);

            return (this.LicenseClassID != -1);
        }

        private bool _UpdateLicenseClass()
        {
            //call DataAccess Layer 

            return clsLicenseClassesData.UpdateLicenseClass(this.LicenseClassID, this.ClassName, this.ClassDescription, this.MinimumAllowedAge
                , this.DefaultValidityLength, this.ClassFees);

        }

        public static clsLicenseClasses Find(int LicenseClassID)
        {

            string ClassName = "", ClassDescription = "";
            byte MinimumAllowedAge = 0, DefaultValidityLength = 0;

            decimal ClassFees = 0;



            if (clsLicenseClassesData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName,ref ClassDescription,ref MinimumAllowedAge,
                ref DefaultValidityLength,ref ClassFees))

                return new clsLicenseClasses(LicenseClassID, ClassName,ClassDescription,MinimumAllowedAge,DefaultValidityLength,ClassFees);
            else
                return null;

        }

        public static clsLicenseClasses Find(string ClassName)
        {
            int LicenseClassID = -1;
            string  ClassDescription = "";
            byte MinimumAllowedAge = 0, DefaultValidityLength = 0;

            decimal ClassFees = 0;



            if (clsLicenseClassesData.GetLicenseClassInfoByClassName(ref LicenseClassID,  ClassName, ref ClassDescription, ref MinimumAllowedAge,
                ref DefaultValidityLength, ref ClassFees))

                return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;

        }
        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicenseClass())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicenseClass();

            }




            return false;
        }

        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassesData.GetAllLicenseClasses();

        }

        public static bool DeleteLicenseClass(int LicenseClassID)
        {
            return clsLicenseClassesData.DeleteLicenseClass(LicenseClassID);
        }

        public static bool isLicenseClassExist(int LicenseClassID)
        {
            return clsLicenseClassesData.IsLicenseClassExist(LicenseClassID);
        }

        public static bool isLicenseClassExist(string ClassName)
        {
            return clsLicenseClassesData.IsLicenseClassExist(ClassName);
        }
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1);
        }
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {

            return clsLicenseClassesData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);

        }
    }

}
