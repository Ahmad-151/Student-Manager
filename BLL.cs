using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student_Maneger.DAL;
using System.Globalization;
using static Student_Maneger.Models.Models;
using static Student_Maneger.DAL.DAL;

namespace Student_Maneger.BLL
{
    internal class BLL
    {
        static public List<Student> B_GetAllStudents()
        {
            List<Student> students = D_GetAllStudents();
            return students;
        }

        static public Student Get_Student(int id)
        {
            List<Student> students = D_GetAllStudents();
            foreach (Student student in students)
            {
                if (student.Id == id)
                {
                    return student;
                }
            }
            return null;
        }
        public static string Validate_Data(Student student, Mode G, Undo_Mode U)
        {
            DateTime dob;
            if (student.Name.Length > 50 || string.IsNullOrWhiteSpace(student.Name))
                return "Sorry, the name is invalid.";
            else if (!DateTime.TryParseExact(student.Date_Birth, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob) || dob > DateTime.Today || dob < new DateTime(1900, 1, 1))
            { return "Sorry, the date of birth is invalid. Use yyyy-MM-dd and a realistic date."; }
            else if (student.Phone_Number.Length > 10 ||
                     student.Phone_Number.Length < 5 ||
                    !student.Phone_Number.All(char.IsDigit))
                return "Sorry, the phone number is invalid.";
            else if (student.Gender.ToUpper() != "M" && student.Gender.ToUpper() != "F")
                return "Sorry, the gender is invalid.";
            else
            {
                return D_Add_Update_Student(student, G,U);
            }
        }
        static public string B_AddNewStudent(Student student, Mode G, Undo_Mode U)
        {
            if (U == Undo_Mode.Clear_Students)
            {
                G = Mode.Add_Mode;
                return D_Add_Update_Student(student, G,U);
            }
            return Validate_Data(student,G,U);
        }

        static public string B_UpdateStudent(Student student, Mode G, Undo_Mode U)
        {
            if (U == Undo_Mode.Update_Student)
            {
                return  D_Add_Update_Student(student, G, U);
            }
            return Validate_Data(student,G,U);
        }

        static public string B_DeleteStudent(int ID, Mode G,Undo_Mode U)
        {
            Student existingStudent = Get_Student(ID);
            if (existingStudent == null)
            {
                return "Sorry, the student does not exist.";
            }
            else
            {
                return D_Add_Update_Student(existingStudent, G,U);
            }
        }

        static public string B_Clear_Students()
        {
             return D_Clear_Students();
        }
    }
}
