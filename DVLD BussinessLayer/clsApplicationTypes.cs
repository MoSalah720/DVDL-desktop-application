using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsApplicationTypes
    {
        public int ID {  get; set; }
        public string Title {  get; set; }
        public decimal Fees {  get; set; }

        private clsApplicationTypes(int ID,string Title, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;   
        }

        public static clsApplicationTypes Find(int ID)
        {
            string Title = "";
            decimal Fees = -1;
            if (clsApplicationTypesData.GetApplicationInfoByID(ID, ref Title, ref Fees))
            {
                return new clsApplicationTypes(ID, Title, Fees);
            }
            else
                return null;
        }

        public bool Update()
        {
            return clsApplicationTypesData.UpdateApplicationTypes(this.ID, this.Title, this.Fees);
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }
    }
}
