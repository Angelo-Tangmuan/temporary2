using System.Data;
using Microsoft.Data.SqlClient;

namespace EnrollmentDataLayer
{
    // Only this class talks to the database.
    public class StudentData
    {
        // Change Server= to match the SQL Server on your computer.
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=EnrollmentDB;Integrated Security=True;TrustServerCertificate=True;";

        private static SqlConnection Open()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public int GetLastStudentSequence()
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(StudentNumber, 6, 5) AS INT)), 0) FROM Students", connection);
            return (int)command.ExecuteScalar()!;
        }

        public void InsertStudent(string studentNumber, string firstName, string middleName,
            string lastName, string program, int yearLevel, string section)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                @"INSERT INTO Students (StudentNumber, FirstName, MiddleName, LastName, Program, YearLevel, Section)
                  VALUES (@StudentNumber, @FirstName, @MiddleName, @LastName, @Program, @YearLevel, @Section)", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@MiddleName", middleName == "" ? DBNull.Value : middleName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Program", program);
            command.Parameters.AddWithValue("@YearLevel", yearLevel);
            command.Parameters.AddWithValue("@Section", section);
            command.ExecuteNonQuery();
        }

        public bool StudentExists(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE StudentNumber = @StudentNumber", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return (int)command.ExecuteScalar()! > 0;
        }

        public DataTable GetStudent(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT FirstName, MiddleName, LastName, Program, YearLevel, Section
                  FROM Students WHERE StudentNumber = @StudentNumber", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return Load(command);
        }

        public DataTable GetSubjects()
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT SubjectCode, SubjectTitle, Units FROM Subjects ORDER BY SubjectCode", connection);
            return Load(command);
        }

        public DataTable GetEnrolledSubjects(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT s.SubjectCode, s.SubjectTitle, s.Units
                  FROM Enrollments e
                  INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode
                  WHERE e.StudentNumber = @StudentNumber
                  ORDER BY s.SubjectCode", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return Load(command);
        }

        public void InsertEnrollments(string studentNumber, List<string> subjectCodes)
        {
            using SqlConnection connection = Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            foreach (string subjectCode in subjectCodes)
            {
                using SqlCommand command = new SqlCommand(
                    "INSERT INTO Enrollments (StudentNumber, SubjectCode) VALUES (@StudentNumber, @SubjectCode)",
                    connection, transaction);
                command.Parameters.AddWithValue("@StudentNumber", studentNumber);
                command.Parameters.AddWithValue("@SubjectCode", subjectCode);
                command.ExecuteNonQuery();
            }

            // Saves all subjects together, or none if one of them fails.
            transaction.Commit();
        }

        private static DataTable Load(SqlCommand command)
        {
            DataTable table = new DataTable();
            using SqlDataReader reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
