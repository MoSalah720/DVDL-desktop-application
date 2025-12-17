using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsTestTypes
    {
        public enum enTestMode { VisionTest=1,WrittenTest=2,StreetTest=3}

        public clsTestTypes.enTestMode ID { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public decimal Fees { get; set; }

        private clsTestTypes(clsTestTypes.enTestMode ID, string Title,string Description, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
        }

        public static clsTestTypes Find(clsTestTypes.enTestMode TestTypeID)
        {
            string Title = "";
            string Description = "";
            decimal Fees = 0;
            if (clsTestTypesdata.GetTestInfoByID( (int)TestTypeID, ref Title,ref Description, ref Fees))
            {
                return new clsTestTypes(TestTypeID, Title,Description, Fees);
            }
            else
                return null;
        }

        public bool Update()
        {
            return clsTestTypesdata.UpdateTestTypes((int)this.ID, this.Title, this.Description, this.Fees);
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesdata.GetAllTestTypes();
        }
    }
}
