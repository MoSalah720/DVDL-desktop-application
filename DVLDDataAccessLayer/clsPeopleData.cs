using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class clsPeopleData
    {
        public static bool GetPersonInfoByID(int PersonID ,ref string NationalNo, ref string FirstName ,
            ref string SecondName, ref string ThirdName,ref string LastName,ref DateTime DateOfBirth , ref byte Gendor,
            ref string Address,ref string Phone , ref string Email,ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from People where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query,Connection);

            Command.Parameters.AddWithValue("@PersonID",PersonID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    NationalNo = (string)Reader["NationalNo"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName= (string)Reader["SecondName"];
                    if (Reader["ThirdName"]!=DBNull.Value)
                    {
                        ThirdName = (string)Reader["ThirdName"];

                    }
                    else
                    {
                        ThirdName = "";
                    }
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gendor = (byte)Reader["Gendor"];
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    if (Reader["Email"]!=DBNull.Value)
                    {
                        Email = (string)Reader["Email"];

                    }
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                        ImagePath = "";
                }
                else
                {
                    isFound = false;
                }
                Reader.Close();
            }
            catch
            {
                isFound=false;
            }
            finally
            {
                Connection.Close();
            }
            return isFound;

     
        }

        public static bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID,  ref string FirstName,
           ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref byte Gendor,
           ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select * from People where NationalNo = @NationalNo";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    if (Reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)Reader["ThirdName"];

                    }
                    else
                    {
                        ThirdName = "";
                    }
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gendor = (byte)Reader["Gendor"];
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    if (Reader["Email"] != DBNull.Value)
                    {
                        Email = (string)Reader["Email"];

                    }
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                        ImagePath = "";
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


        public static int AddNewPeron(string NationalNo,  string FirstName,
             string SecondName,  string ThirdName,  string LastName,  DateTime DateOfBirth,  byte Gendor,
             string Address,  string Phone,  string Email,  int NationalityCountryID,  string ImagePath)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"INSERT INTO People
           (NationalNo
           ,FirstName
           ,SecondName
           ,ThirdName
           ,LastName
           ,DateOfBirth
           ,Gendor
           ,Address
           ,Phone
           ,Email
           ,NationalityCountryID
           ,ImagePath)
     VALUES
           (@NationalNo
           ,@FirstName
           ,@SecondName
           ,@ThirdName
           ,@LastName
           ,@DateOfBirth
           ,@Gendor
           ,@Address
           ,@Phone
           ,@Email
           ,@NationalityCountryID
           ,@ImagePath);
select scope_identity(); ";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "" && ThirdName != null)
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);

            }
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            if (Email != "" && Email != null)
            {
                command.Parameters.AddWithValue("@Email", Email);

            }
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath !=""&& ImagePath!=null)
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            }
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    PersonID = InsertedID;
                }
                else
                    PersonID = -1;
                   
            }
            catch
            {
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }
            return PersonID;
        }

        public static bool UpdatePerson(int PersonID,string NationalNo, string FirstName,
             string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gendor,
             string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int AffectedRow=0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"UPDATE People
   SET NationalNo = @NationalNo
      ,FirstName = @FirstName
      ,SecondName = @SecondName
      ,ThirdName = @ThirdName
      ,LastName = @LastName
      ,DateOfBirth = @DateOfBirth
      ,Gendor = @Gendor
      ,Address = @Address
      ,Phone = @Phone
      ,Email = @Email
      ,NationalityCountryID = @NationalityCountryID
      ,ImagePath = @ImagePath
 WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "" && ThirdName != null)
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);

            }
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            if (Email != "" && Email != null)
            {
                command.Parameters.AddWithValue("@Email", Email);

            }
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != "" && ImagePath != null)
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            }
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                connection.Open();
                AffectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching person by ID: " + ex.Message);
            }

            finally
            {
                connection.Close();

            }
            return (AffectedRow > 0);

        }
        public static bool DeletePerson(int PersonID)
        {
            int AffectedRows = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"DELETE FROM People
      WHERE PersonID=@PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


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

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = @"SELECT        People.PersonID, People.NationalNo, People.FirstName, People.SecondName, People.ThirdName,
                            People.LastName, People.DateOfBirth, 
                            CASE
                            when People.Gendor=0 then 'Male'
                            else
                            'Female'
                            end as GendorCaption,
                            People.Address, People.Phone, People.Email, 
                                                     People.NationalityCountryID, People.ImagePath, Countries.CountryID, Countries.CountryName
                            FROM            People INNER JOIN
                                                     Countries ON People.NationalityCountryID = Countries.CountryID
                              Order by People.FirstName  ";
            SqlCommand command=new SqlCommand(Query, connection);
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
            finally {connection.Close(); }
            return dt;
        }

        //public static DataTable GetPeopleBy(string ColumnName,object Value)
        //{
        //    DataTable dt = new DataTable();
        //    string Query = "";
        //    SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
        //    string []ListName = { "PersonID", "NationalNo",  "FirstName",
        //      "SecondName",  "ThirdName",  "LastName",  "DateOfBirth",  "Gendor",
        //      "Address",  "Phone",  "Email", "NationalityCountryID",  "ImagePath"};

        //    if (ListName.Contains(ColumnName))
        //    {
        //        if (ColumnName == "PersonID" || ColumnName == "NationalityCountryID" || ColumnName == "Gendor")
        //        {
        //            Query = @"SELECT * FROM People WHERE [" + ColumnName + "] = @Value";
        //        }
        //        else
        //        {
        //            Query = @"SELECT * FROM People WHERE [" + ColumnName + "] LIKE @Value";
        //        }
        //    }
        //    else
        //    {
        //        return dt;
        //    }
        //        SqlCommand command = new SqlCommand(Query, connection);
        //    if (!(ColumnName == "PersonID" || ColumnName == "NationalityCountryID" || ColumnName == "Gendor"))
        //    {
        //        Value = "%" + Value.ToString() + "%";
        //    }
        //    command.Parameters.AddWithValue("@Value", Value);
        //    try
        //    {
        //        connection.Open();
        //        SqlDataReader Reader = command.ExecuteReader();
        //        if (Reader.HasRows)
        //        {
        //            dt.Load(Reader);
        //        }
        //        Reader.Close();

        //    }
        //    catch
        //    {

        //    }
        //    finally { connection.Close(); }
        //    return dt;
        //}

        public static bool IsPersonExist(string NationalNo)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select found = 1 from People where NationalNo=@NationalNo";
            SqlCommand command=new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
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
                isFound=false;
            }
            finally { connection.Close(); }
            return isFound;
        }
        public static bool IsPersonExist(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string Query = "Select found = 1 from People where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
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
