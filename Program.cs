using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student_Maneger.Models;
using static Student_Maneger.BLL.BLL;
using static Student_Maneger.DAL.DAL;
using static Student_Maneger.Models.Models;
using static Student_Maneger.Main_Screen;
using System.Security.Policy;
using System.Xml.Serialization;

namespace Student_Maneger
{
    internal class Program
    {
        public static void Start()
        {
            Main_Screen.Choose_Option();
            Console.WriteLine("\t\t\tPress Any Key For Back To Main Screen\n");
            Console.ReadKey();
            Console.Clear();
        }

        public static Undo_Mode U;
        public static List<Student> S1 = new List<Student>();
        public static class Methods
        {
            static public void Get_All_Students(Mode G)
            {
                List<Student> students = B_GetAllStudents();
                foreach (Student student in students)
                {
                    Console.WriteLine($"\n\t\t\t\tStudent ID : {student.Id}\n" +
                                      $"\t\t\t\tName: {student.Name}\n" +
                                      $"\t\t\t\tDate of Birth: {student.Date_Birth}\n" +
                                      $"\t\t\t\tPhone Number: {student.Phone_Number}\n" +
                                      $"\t\t\t\tGender : {((student.Gender.ToUpper() == "F") ? "Female" : "Male")}  \n");
                    Console.WriteLine("\t\t--------------------------------------------------------");
                }
            }
            static public void Add_New_Student(Mode G)
            {
                U = Undo_Mode.Add_New_Student;
                string Name, Phone, Geneder, Date;
                Console.WriteLine("Please Enter The Name :");
                Name = Console.ReadLine();
                Console.WriteLine("Please Enter The Phone Number :");
                Phone = Console.ReadLine();
                Console.WriteLine("Please Enter The Gender :");
                Geneder = Console.ReadLine();
                Console.WriteLine("Please Enter The date OF Birth :");
                Date = Console.ReadLine();

                string Ans = "";
                Console.WriteLine("Do You Want To Add This Student ??" +
                    " IF Yes Press Any Key IF Not Press (N or n) :");
                Ans = Console.ReadLine();
                if (Ans == "N" || Ans == "n")
                {
                    Console.WriteLine("The Student Not Added\n");

                }

                else
                {
                    Student student = new Student(Name, Date, Phone, Geneder);
                    S_Undo = student;
                    string Result = B_AddNewStudent(student,G,U);
                    Console.WriteLine(Result);
                }

            }
            static private int _ReadValidId()
            {
                while (true)
                {
                    string input = Console.ReadLine()?.Trim() ?? string.Empty;
                    if (int.TryParse(input, out int id) && id > 0)
                    {
                        return id;
                    }
                    Console.WriteLine("Invalid ID. Please enter a positive numeric ID (digits only). Try again:");
                }
            }
            static public void Update_Student(Mode G)
            {
                U = Undo_Mode.Update_Student;
                Console.WriteLine("Enter The Student 'ID' To Update : ");
                int ID = _ReadValidId();
                Student students = Get_Student(ID);
                if (students == null)
                {
                    Console.WriteLine("Sorry , The Student Is't Exist :(\n");
                }
                else
                {
                    S_Undo = new Student(students.Name, students.Date_Birth, students.Phone_Number, students.Gender, students.Id);

                    string Name, Phone, Geneder, Date;
                    Console.WriteLine("Please Enter The Name :");
                    Name = Console.ReadLine();
                    Console.WriteLine("Please Enter The Phone Number :");
                    Phone = Console.ReadLine();
                    Console.WriteLine("Please Enter The Gender (F,M) :");
                    Geneder = Console.ReadLine();
                    Console.WriteLine("Please Enter The date OF Birth :");
                    Date = Console.ReadLine();

                    string Ans = "";
                    Console.WriteLine("Do You Want To Update This Student ??" +
                        " IF Yes Press Any Key IF Not Press (N or n) :");
                    Ans = Console.ReadLine();
                    if (Ans == "N" || Ans == "n")
                    {
                        Console.WriteLine("The Student Not Updated\n");
                    }

                    else
                    {
                        Student updatedStudent = new Student(Name, Date, Phone, Geneder, ID);
                        string Result = B_UpdateStudent(updatedStudent, G,U);
                        Console.WriteLine(Result);
                    }
                }

            }
            static public void Delete_Student(Mode G)
            {
                U = Undo_Mode.Delete_Student;
                Console.WriteLine("Enter The Student 'ID' To Delete : ");
                int ID = int.Parse(Console.ReadLine());

                S_Undo = Get_Student(ID);
                Console.WriteLine(B_DeleteStudent(ID, G,U));
            }
            static public void Undo_Last_Action(Mode G)
            {
                if (S_Undo == null)
                {
                    Console.WriteLine("No action to undo.");
                    return;
                }
                switch (U)
                {
                    case Undo_Mode.Add_New_Student:
                        {
                            Console.WriteLine(B_DeleteStudent(S_Undo.Id, Mode.Delete_Mode, U));
                        }
                    break;

                    case Undo_Mode.Delete_Student:
                        {
                            Console.WriteLine(B_AddNewStudent(S_Undo, Mode.Add_Mode, U));
                        }
                    break;

                    case Undo_Mode.Update_Student:
                       {
                            Console.WriteLine(B_UpdateStudent(S_Undo, Mode.Update_Mode, U));
                       }
                    break;
                    case Undo_Mode.Clear_Students:
                        {
                            foreach (Student S2 in S1)
                            {
                                B_AddNewStudent(S2, Mode.Add_Mode, U);
                            }
                            Console.Clear();
                            Console.WriteLine("The Students Are Restored :)\n");
                        }   
                    break;

                }

            }
            static public void Clear_Students(Mode G)
            {
                U = Undo_Mode.Clear_Students;
                Console.WriteLine("Are You Sure You Want To Clear All Students ??\n" +
                    " IF Yes Press Any Key IF Not Press (N or n) :");
                string Ans = Console.ReadLine();
                if (Ans == "N" || Ans == "n")
                {
                    Console.WriteLine("The Students Not Cleared\n");
                }
                else
                {
                    S1 = B_GetAllStudents();
                    Console.WriteLine(B_Clear_Students());
                }
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Start();
            }
        }
    }
}
