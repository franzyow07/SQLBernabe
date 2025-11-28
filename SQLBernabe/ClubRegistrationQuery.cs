using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace SQLBernabe { 
internal class ClubRegistrationQuery
{
    private SqlConnection sqlConnection;
    private SqlCommand sqlCommand;
    private SqlDataAdapter sqlDataAdapter;
    private DataTable dataTable;


    private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bernabe.322922\source\repos\SQLBernabe\SQLBernabe\ClubDB.mdf;Integrated Security=True";

    public DataTable DisplayList()
    {
        dataTable = new DataTable();
        sqlConnection = new SqlConnection(connectionString);
        sqlCommand = new SqlCommand("SELECT * FROM ClubMembers", sqlConnection);
        sqlDataAdapter = new SqlDataAdapter(sqlCommand);
        sqlDataAdapter.Fill(dataTable);
        return dataTable;
    }

    public bool RegisterMember(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
    {
        sqlConnection = new SqlConnection(connectionString);
        sqlCommand = new SqlCommand(
            "INSERT INTO ClubMembers(StudentID, FirstName, MiddleName, LastName, Age, Gender, Program) " +
            "VALUES(@StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)",
            sqlConnection);

        sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
        sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
        sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
        sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
        sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
        sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
        sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

        sqlConnection.Open();
        sqlCommand.ExecuteNonQuery();
        sqlConnection.Close();
        return true;
    }
    public bool UpdateMember(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
    {
        sqlConnection = new SqlConnection(connectionString);
        sqlCommand = new SqlCommand(
            "UPDATE ClubMembers SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, " +
            "Age=@Age, Gender=@Gender, Program=@Program WHERE StudentID=@StudentID",
            sqlConnection);

        sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
        sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
        sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
        sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
        sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
        sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
        sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

        sqlConnection.Open();
        sqlCommand.ExecuteNonQuery();
        sqlConnection.Close();
        return true;
    }
}
}