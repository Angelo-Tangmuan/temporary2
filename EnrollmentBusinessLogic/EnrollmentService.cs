using System.Data;
using EnrollmentDataLayer;

namespace EnrollmentBusinessLogic
{
    // The rules of the system. An ArgumentException means a rule was broken.
    public class EnrollmentService
    {
        private readonly StudentData data = new StudentData();

        // Returns the new student number.
        public string AddStudent(string firstName, string middleName, string lastName,
            string program, string yearLevel, string section)
        {
            firstName = firstName.Trim();
            middleName = middleName.Trim();
            lastName = lastName.Trim();

            if (firstName == "" || lastName == "")
                throw new ArgumentException("Please enter the first name and last name.");

            if (program == "" || yearLevel == "" || section == "")
                throw new ArgumentException("Please select the program, year and section.");

            int next = data.GetLastStudentSequence() + 1;
            string studentNumber = $"{DateTime.Now.Year}-{next:D5}-BN-0";

            data.InsertStudent(studentNumber, firstName, middleName, lastName,
                program, int.Parse(yearLevel), section);
            return studentNumber;
        }

        public DataTable GetSubjects()
        {
            return data.GetSubjects();
        }

        public void EnrollSubjects(string studentNumber, List<string> subjectCodes)
        {
            studentNumber = CheckStudent(studentNumber);

            if (subjectCodes.Count == 0)
                throw new ArgumentException("Please check at least one subject.");

            List<string> enrolled = data.GetEnrolledSubjects(studentNumber).Rows
                .Cast<DataRow>()
                .Select(row => (string)row["SubjectCode"])
                .ToList();

            List<string> duplicates = subjectCodes.Where(code => enrolled.Contains(code)).ToList();
            if (duplicates.Count > 0)
                throw new ArgumentException("Already enrolled in: " + string.Join(", ", duplicates));

            data.InsertEnrollments(studentNumber, subjectCodes);
        }

        public DataTable GetEnrolledSubjects(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);
            return data.GetEnrolledSubjects(studentNumber);
        }

        // Checks the student number and returns a line describing the student.
        // Throws an ArgumentException if the number is blank or not found.
        public string GetStudentDetails(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);
            DataRow row = data.GetStudent(studentNumber).Rows[0];

            string middle = row["MiddleName"] == DBNull.Value ? "" : " " + (string)row["MiddleName"];
            return $"{row["FirstName"]}{middle} {row["LastName"]} - {row["Program"]}, Year {row["YearLevel"]}, Section {row["Section"]}";
        }

        private string CheckStudent(string studentNumber)
        {
            studentNumber = studentNumber.Trim().ToUpper();

            if (studentNumber == "")
                throw new ArgumentException("Please enter a student number.");

            if (!data.StudentExists(studentNumber))
                throw new ArgumentException("Student number not found.");

            return studentNumber;
        }
    }
}
