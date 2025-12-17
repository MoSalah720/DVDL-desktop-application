using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class clsDriversData
    {
        public static bool GetDriverInfoByID(int DriverID,ref int PersonID,ref int CreatedByUserID,ref DateTime CreatedDate )
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from Drivers where DriverID = @DriverID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    PersonID = (int)Reader["PersonID"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];

                }
                else
                {
                    isFound = false;
                }
                Reader.Close();
            }
            catch
            {
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return isFound;


        }

        public static bool GetDriverInfoByPersonID(  int PersonID, ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from Drivers where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    DriverID = (int)Reader["DriverID"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];

                }
                else
                {
                    isFound = false;
                }
                Reader.Close();
            }
            catch
            {
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return isFound;


        }



        public static int AddNewDriver(  int PersonID,  int CreatedByUserID,  DateTime CreatedDate)
        {
            int DriverID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"INSERT INTO Drivers
           (PersonID
           ,CreatedByUserID
           ,CreatedDate)
     VALUES
           (@PersonID
           ,@CreatedByUserID
           ,@CreatedDate) ;
select scope_identity(); ";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    DriverID = InsertedID;
                }
                else
                    DriverID = -1;

            }
            catch
            {
                DriverID = -1;
            }
            finally
            {
                connection.Close();
            }
            return DriverID;
        }

        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int AffectedRow = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"UPDATE Drivers
   SET PersonID = @PersonID
      ,CreatedByUserID = @CreatedByUserID
      ,CreatedDate = @CreatedDate
 WHERE DriverID = @DriverID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                connection.Open();
                AffectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching Driver by ID: " + ex.Message);
            }

            finally
            {
                connection.Close();

            }
            return (AffectedRow > 0);

        }
        public static bool DeleteDriver(int DriverID)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"DELETE FROM Drivers
      WHERE DriverID=@DriverID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);


            try
            {
                connection.Open();
                AffectedRows = command.ExecuteNonQuery();
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (AffectedRows > 0);

        }

        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"select *from Drivers_View";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }
                Reader.Close();

            }
            catch
            {

            }
            finally { connection.Close(); }
            return dt;
        }




        public static bool IsDriverExist(int DriverID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select found = 1 from Drivers where DriverID=@DriverID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.HasRows)
                {
                    isFound = true;
                }
                else
                    isFound = false;
            }
            catch
            {
                isFound = false;
            }
            finally { connection.Close(); }
            return isFound;
        }
    }
}
