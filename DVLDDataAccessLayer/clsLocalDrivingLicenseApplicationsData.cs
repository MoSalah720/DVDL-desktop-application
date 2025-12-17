using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationsData
    {
        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID,ref int LicenseClasssID )
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    ApplicationID = (int)Reader["ApplicationID"];
                    LicenseClasssID = (int)Reader["LicenseClassID"];
                    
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

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID( int ApplicationID, ref int LocalDrivingLicenseApplicationID, 
          ref int LicenseClasssID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from LocalDrivingLicenseApplications where ApplicationID = @ApplicationID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    LocalDrivingLicenseApplicationID = (int)Reader["LocalDrivingLicenseApplicationID"];
                    LicenseClasssID = (int)Reader["LicenseClasssID"];
                    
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


        public static int AddNewLocalDrivingLicenseApplication( int ApplicationID,  int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"INSERT INTO LocalDrivingLicenseApplications
           (ApplicationID
           ,LicenseClassID)
     VALUES
           (@ApplicationID
           ,@LicenseClassID);
select scope_identity(); ";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
           
            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    LocalDrivingLicenseApplicationID = InsertedID;
                }
                else
                    LocalDrivingLicenseApplicationID = -1;

            }
            catch
            {
                LocalDrivingLicenseApplicationID = -1;
            }
            finally
            {
                connection.Close();
            }
            return LocalDrivingLicenseApplicationID;
        }

        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClasssID)
        {
            int AffectedRow = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"UPDATE LocalDrivingLicenseApplications
   SET ApplicationID = @ApplicationID
      ,LicenseClassID = @LicenseClassID
 WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClasssID", LicenseClasssID);
           

            try
            {
                connection.Open();
                AffectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching LocalDrivingLicenseApplication by ID: " + ex.Message);
            }

            finally
            {
                connection.Close();

            }
            return (AffectedRow > 0);

        }
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"Delete LocalDrivingLicenseApplications 
                                where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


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

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"select * from LocalDrivingLicenseApplications_View ";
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

        

       
        public static bool IsLocalDrivingLicenseApplicationExist(int LocalDrivingLicenseApplicationID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select found = 1 from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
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
        public static bool IsPersonHasActiveApplicationForClass(int PersonID, int LicenseClassID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                string query = @"SELECT Found = 1 
                         FROM LocalDrivingLicenseApplications L
                         INNER JOIN Applications A ON L.ApplicationID = A.ApplicationID
                         WHERE A.ApplicantPersonID = @PersonID
                         AND L.LicenseClassID = @LicenseClassID
                         AND A.ApplicationStatus = 1"; 

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PersonID", PersonID);
                command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                        isFound = true;
                }
                catch
                {
                    isFound = false;
                }

            }

            return isFound;
        }

        public static bool GetVisionTestResult(int LocalDrivingLicenseApplicationID)
        {
            bool isPassed = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                string query = @"SELECT 1
                         FROM LocalDrivingLicenseApplications
                         INNER JOIN TestAppointments 
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                         INNER JOIN Tests 
                             ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                         WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                               AND TestAppointments.TestTypeID = 1
                               AND Tests.TestResult = 1;";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    isPassed = reader.HasRows; 
                    reader.Close();
                }
                catch
                {
                    isPassed = false;
                }
            }

            return isPassed;
        }
        public static bool GetWrittenTestResult(int LocalDrivingLicenseApplicationID)
        {
            bool isPassed = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                string query = @"SELECT 1
                         FROM LocalDrivingLicenseApplications
                         INNER JOIN TestAppointments 
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                         INNER JOIN Tests 
                             ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                         WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                               AND TestAppointments.TestTypeID = 2
                               AND Tests.TestResult = 1;";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    isPassed = reader.HasRows;
                    reader.Close();
                }
                catch
                {
                    isPassed = false;
                }
            }

            return isPassed;
        }
        public static bool GetStreetTestResult(int LocalDrivingLicenseApplicationID)
        {
            bool isPassed = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                string query = @"SELECT 1
                         FROM LocalDrivingLicenseApplications
                         INNER JOIN TestAppointments 
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                         INNER JOIN Tests 
                             ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                         WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                               AND TestAppointments.TestTypeID = 3
                               AND Tests.TestResult = 1;";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    isPassed = reader.HasRows;
                    reader.Close();
                }
                catch
                {
                    isPassed = false;
                }
            }

            return isPassed;
        }

        public static bool UpdateStatus(int LocalDrivingLicenseApplicationID)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"UPDATE Applications
SET Applications.ApplicationStatus = 3
FROM Applications
INNER JOIN LocalDrivingLicenseApplications 
    ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;
";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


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

        public static bool DoesAttendTheExam(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            bool isFound=false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"SELECT   top 1 found =1     
FROM            LocalDrivingLicenseApplications INNER JOIN
                         TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID 

						 where (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID )
						 and (TestAppointments.TestTypeID =@TestTypeID)
						 order by TestAppointments.TestAppointmentID Desc

";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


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
                return false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int TotalTrailPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            int TotalTrailPerTest = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"SELECT        TotalTestTrail = count(TestID)
FROM            LocalDrivingLicenseApplications INNER JOIN
                         TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
						 (where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID )
						 and (TestAppointments.TestTypeID =@TestTypeID);
";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result!=null&&int.TryParse(Result.ToString(),out int NumberOfTrails))
                {
                    TotalTrailPerTest=NumberOfTrails;
                }
            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }

            return TotalTrailPerTest;
        }

        public static bool isThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc

";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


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
                return false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool DoesPassedTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isPassed = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @" SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";


            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.HasRows)
                {
                    isPassed = true;
                }
                else
                    isPassed = false;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return isPassed;
        }
    }
}
