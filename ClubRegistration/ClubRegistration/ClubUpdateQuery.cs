using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics;
using System.Collections;

namespace ClubRegistration
{
    internal class ClubUpdateQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;
        public DataTable dataTable;
        public BindingSource bindingSource;
        private string connectionString;
        public string FirstName, MiddleName, LastName, Gender, Program, Age;
        public ArrayList listOfStudentId;
        public ArrayList listOfStudentInfo;

        public ClubUpdateQuery()
        {
            connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB";

            sqlConnect = new SqlConnection(connectionString);
        }

        public bool DisplayStudentId()
        {

            listOfStudentId = new ArrayList();

            string viewStudentId = "Use [C:\\USERS\\USER\\DESKTOP\\C#\\VISUAL STUDIO\\CLUBREGISTRATION\\CLUBREGISTRATION\\LOCALDB.MDF] " +
                "Select StudentId from [dbo].[ClubMembers]";

            sqlCommand = new SqlCommand(viewStudentId, sqlConnect);

            sqlConnect.Open();

            sqlReader = sqlCommand.ExecuteReader();

            while (sqlReader.Read())
            {

                listOfStudentId.Add(string.Format("{0}", sqlReader[0], sqlReader[0].ToString()));
            }

            sqlReader.Close();
            sqlConnect.Close();

            return true;
        }

        public void DisplayStudentInfo(long StudentId)
        {

            int columns = 0;

            listOfStudentInfo = new ArrayList();

            string viewStudentInfo = "Use [C:\\USERS\\USER\\DESKTOP\\C#\\VISUAL STUDIO\\CLUBREGISTRATION\\CLUBREGISTRATION\\LOCALDB.MDF] " +
                "Select LastName, FirstName, MiddleName, Age, Gender, Program from [dbo].[ClubMembers] Where StudentId = @StudentId";

            sqlCommand = new SqlCommand(viewStudentInfo, sqlConnect);
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = StudentId;

            sqlConnect.Open();

            sqlReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);

            if (sqlReader.Read())
            {

                LastName = sqlReader.GetString(0);
                FirstName = sqlReader.GetString(1);
                MiddleName = sqlReader.GetString(2);
                Age = sqlReader.GetValue(3).ToString();
                Gender = sqlReader.GetString(4);
                Program = sqlReader.GetString(5);
            }

            sqlReader.Close();
            sqlConnect.Close();

        }

        public bool UpdateStudent(long StudentId, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("Use [C:\\USERS\\USER\\DESKTOP\\C#\\VISUAL STUDIO\\CLUBREGISTRATION\\CLUBREGISTRATION\\LOCALDB.MDF] " +
                "UPDATE dbo.ClubMembers SET LastName = @LastName, FirstName = @FirstName, MiddleName = @MiddleName, Age = @Age, Gender = @Gender, Program = @Program " + 
                "Where StudentId = @StudentId", sqlConnect);
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = StudentId;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();
            return true;

        }

    }
}
