using System.Data;
using Microsoft.Data.SqlClient;

namespace ADSE2509_Edulink_Student_Staff_WPF_DB
{
    public class SqlServerStaffRepository
    {
        // Method to get all staff from the staff table in the college DB
        public List<Staff> GetAll()
        {
            var students = new List<Staff>();

            using var connection = new SqlConnection(DatabaseSettings.ConnectionString);
            using var command = new SqlCommand(
                """
                SELECT StaffID, Names, BirthDate, Gender,
                        Email, Nationality, EmploymentDate, Designation, PhoneNo
                FROM staff
                ORDER BY staffID
                """,
                connection
                );

            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                students.Add(MapStaff(reader));
            }
            return students;
        }

        private Staff MapStaff(SqlDataReader reader)
        {
            var genderValue = reader["Gender"]?.ToString() ?? "M";

            return new Staff
            {
                StaffID = reader["StaffID"]?.ToString() ?? "",
                Names = reader["Names"]?.ToString() ?? string.Empty,
                BirthDate = reader["BirthDate"] is DateTime birthdate ? birthdate : DateTime.MinValue,
                Gender = genderValue.Length > 0 ? genderValue[0] : 'M',
                Email = reader["Email"]?.ToString() ?? string.Empty,
                Nationality = reader["Nationality"]?.ToString() ?? string.Empty,
                EmploymentDate = reader["EmploymentDate"] is DateTime employmentDate ? employmentDate : DateTime.MinValue,
                Designation = reader["Designation"]?.ToString() ?? string.Empty,
                PhoneNo = reader["PhoneNo"]?.ToString() ?? string.Empty
            };
        }

        //=========================================================
        // STAFF CRUD METHODS
        //=========================================================
        // Method to insert/add a staff record/tuple/row to the Staff table
        public void Add(Staff staff)
        {
            using var connection = new SqlConnection(DatabaseSettings.ConnectionString);
            using var command = new SqlCommand(
                """
                INSERT INTO Staff
                (
                    StaffID, Names, BirthDate, Gender, Email, Nationality,EmploymentDate, Designation, PhoneNo
                )
                VALUES
                (
                    @StaffID,
                    @Names,
                    @BirthDate,
                    @Gender,
                    @Email,
                    @Nationality,
                    @EmploymentDate,
                    @Designation,
                    @PhoneNo
                );
                """, connection);
            AddParameters(command, staff);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // Method to update a staff's record in the Staff table
        public void Update(Staff staff)
        {
            using var connection = new SqlConnection(DatabaseSettings.ConnectionString);
            using var command = new SqlCommand(
                """
                UPDATE Staff
                SET   
                    Names = @Names,
                    BirthDate = @BirthDate,
                    Gender = @Gender,
                    Email = @Email,
                    Nationality = @Nationality,
                    EmploymentDate = @EmploymentDate
                    Designation = @Designation,
                    PhoneNo = @PhoneNo
                WHERE StaffID = @StaffID;
                """, connection);
            AddParameters(command, staff);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // Method to delete a staff's record from the Staff table in the college database
        public void Delete(Staff staff)
        {
            using var connection = new SqlConnection(DatabaseSettings.ConnectionString);
            using var command = new SqlCommand(
                "DELETE FROM Staff " +
                "WHERE StaffID = @StaffID;",
                connection);
            command.Parameters.Add("@StaffID", SqlDbType.NVarChar, 50).Value = staff.StaffID;
            connection.Open();
            command.ExecuteNonQuery();
        }

        private void AddParameters(SqlCommand command, Staff staff)
        {
            command.Parameters.Add("@StaffID", System.Data.SqlDbType.NVarChar, 15).Value = staff.StaffID;
            command.Parameters.Add("@Names", System.Data.SqlDbType.NVarChar, 150).Value = staff.Names;
            command.Parameters.Add("@BirthDate", System.Data.SqlDbType.Date).Value = staff.BirthDate;
            command.Parameters.Add("@Gender", System.Data.SqlDbType.NChar, 1).Value = staff.Gender.ToString();
            command.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 80).Value = staff.Email;
            command.Parameters.Add("@Nationality", System.Data.SqlDbType.NVarChar, 100).Value = staff.Nationality;
            command.Parameters.Add("@EmploymentDate", System.Data.SqlDbType.Date).Value = staff.EmploymentDate;
            command.Parameters.Add("@Designation", System.Data.SqlDbType.NVarChar, 100).Value = staff.Designation;
            command.Parameters.Add("@PhoneNo", System.Data.SqlDbType.NVarChar,20).Value = staff.PhoneNo;
        }
    }
}
