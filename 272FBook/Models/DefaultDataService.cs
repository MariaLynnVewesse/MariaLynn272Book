using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT ID, FirstName, LastName, Sex, Grade FROM Students WHERE Grade BETWEEN @min AND @max";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@min", min);
                cmd.Parameters.AddWithValue("@max", max);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ID = (int)reader["ID"],
                        FirstName = reader["FirstName"].ToString(),
                        Surname = reader["LastName"].ToString(),
                        Sex = reader["Sex"].ToString(),
                        Grade = (int)reader["Grade"]
                    });
                }
            }
            return students;
        }

        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT ID, FirstName, LastName, Sex, Grade FROM Students WHERE Sex = @sex AND Grade BETWEEN @min AND @max";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sex", sex);
                cmd.Parameters.AddWithValue("@min", min);
                cmd.Parameters.AddWithValue("@max", max);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ID = (int)reader["ID"],
                        FirstName = reader["FirstName"].ToString(),
                        Surname = reader["LastName"].ToString(),
                        Sex = reader["Sex"].ToString(),
                        Grade = (int)reader["Grade"]
                    });
                }
            }
            return students;
        }

        public List<Image> getAllImages()
        {
            List<Image> images = new List<Image>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT StudentID, B64Image FROM Images";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    images.Add(new Image
                    {
                        StudentID = (int)reader["StudentID"],
                        ImageRaw = reader["B64Image"].ToString()
                    });
                }
            }
            return images;
        }
    }
}
