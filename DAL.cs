using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student_Maneger.Models;
using System.Configuration;
using static Student_Maneger.Models.Models;

namespace Student_Maneger.DAL
{
    internal class DAL
    {
        public static string cs = ConfigurationManager.ConnectionStrings["StudentDB"].ConnectionString;

        public static List<Student> D_GetAllStudents()
        {
            string query = "SELECT * FROM Students";

            List<Student> students = new List<Student>();
            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int ID = (int)(reader["Student_ID"]);
                            string Name = (string)(reader["StName"]);
                            string Phone_Number = (string)(reader["StPhoneNumber"]);
                            string gender = (string)(reader["StGender"]);
                            string date = (string)(reader["StDateBirth"]);
                            students.Add(new Student(Name, date, Phone_Number, gender, ID));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return students;
        }

        public static string D_Add_Update_Student(Student student, Mode G, Undo_Mode U)
        {
            int ID = student.Id;
            string Name = student.Name;
            string DateBirth = student.Date_Birth;
            string PhoneNumber = student.Phone_Number;
            string Genderr = student.Gender;
            string query = "";
            bool Succeeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    conn.Open();

                    if (G == Mode.Add_Mode)
                    {
                        query = "INSERT INTO Students (StName, StDateBirth, StGender, StPhoneNumber) " +
                                "VALUES (@Name, @DateBirth, @Gender, @PhoneNumber); SELECT CAST(SCOPE_IDENTITY() AS int);";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", Name);
                            cmd.Parameters.AddWithValue("@DateBirth", DateBirth);
                            cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                            cmd.Parameters.AddWithValue("@Gender", Genderr);

                            object result = cmd.ExecuteScalar();
                            if (result != null && int.TryParse(result.ToString(), out int newId))
                            {
                                student.Id = newId;
                                Succeeded = true;
                            }
                            else
                            {
                                Succeeded = false;
                            }
                        }
                    }
                    else if (G == Mode.Update_Mode)
                    {
                        query = "UPDATE Students SET StName = @Name, StDateBirth = @DateBirth, " +
                                "StGender = @Gender, StPhoneNumber = @PhoneNumber WHERE Student_ID = @ID;";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", Name);
                            cmd.Parameters.AddWithValue("@DateBirth", DateBirth);
                            cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                            cmd.Parameters.AddWithValue("@Gender", Genderr);
                            cmd.Parameters.AddWithValue("@ID", ID);
                            int rows = cmd.ExecuteNonQuery();
                            Succeeded = (rows > 0);
                        }
                    }
                    else if (G == Mode.Delete_Mode)
                    {
                        query = "DELETE FROM Students WHERE Student_ID = @ID;";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", ID);
                            int rows = cmd.ExecuteNonQuery();
                            Succeeded = (rows > 0);
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error :  " + ex.Message); }

            if (Succeeded && G == Mode.Add_Mode)
                return "The Student Added Successfully\n";
            else if (!Succeeded && G == Mode.Add_Mode)
                return "The Student Can't be Add\n";
            else if (Succeeded && G == Mode.Update_Mode)
                return "The Student Updated Successfully\n";
            else if (!Succeeded && G == Mode.Update_Mode)
                return "The Student Can't be Updated\n";
            else if (Succeeded && G == Mode.Delete_Mode)
                return "The Student Deleted Successfully\n";
            else if (!Succeeded && G == Mode.Delete_Mode)
                return "The Student Can't be Deleted\n";
            else
                return "Unknown Operation\n";
        }

        public static string D_Clear_Students()
        {
                       SqlConnection conn = new SqlConnection(cs);
            string query = "DELETE FROM Students;" +
                           "DBCC CHECKIDENT ('Students', RESEED, 0);";
            SqlCommand cmd = new SqlCommand(query, conn);
            bool Succeeded = false;
            try
            {
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                Succeeded = (rows > 0);
            }
            catch (Exception ex) { Console.WriteLine("Error :  " + ex.Message); }
            finally
            {
                conn.Close();
            }
            if (Succeeded)
                return "All Students Cleared Successfully\n";
            else
                return "No Students to Clear or an error occurred\n";
        }
    }
}