using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Student_Maneger.Main_Screen;
using static Student_Maneger.Models.Models;

namespace Student_Maneger
{
    internal class Main_Screen
    {
        static public string Options()
        {
            Console.WriteLine("\t\t\t\tPlease Choose An Option :\n" +
             "\t\t\t-----------------------------------------\n" +
             " \t\t\t|\t   1- Get All Students\t\t|\n" +
             " \t\t\t|\t   2- Add New Student\t\t|\n" +
             " \t\t\t|\t   3- Update Student\t\t|\n" +
             " \t\t\t|\t   4- Delete Student\t\t|\n" +
             " \t\t\t|\t   5- Clear Students\t\t|\n" +
             " \t\t\t|\t   6- Exit\t\t\t|\n" +
             " \t\t\t|\t\t                        |\n" +
             " \t\t\t|\t   Press (*) To Undo  \t\t|\n" +
             "\t\t\t-----------------------------------------");
            string option = Console.ReadLine();
            return option;
        }
        static public void Choose_Option()
        {
            Mode G = Mode.Add_Mode;
            string O = Options();
           
            if (O == "2") { G = Mode.Add_Mode; }
            else if (O == "3") { G = Mode.Update_Mode; }
            else if (O == "4") { G = Mode.Delete_Mode; } 
             else if (O == "5") { G = Mode.Clear_Mode; }
            switch (O)
             {
                case "1":
                     Program.Methods.Get_All_Students(G);
                     break;
                case "2":
                     Program.Methods.Add_New_Student(G);
                     break;
                case "3":
                     Program.Methods.Update_Student(G);
                     break;
                case "4":
                     Program.Methods.Delete_Student(G); 
                     break;
                case "5":
                     Program.Methods.Clear_Students(G);
                     break;
                case "6":
                     Console.WriteLine("Exiting the program. Goodbye!");
                     Environment.Exit(0);
                     break;
                case "*":
                     Program.Methods.Undo_Last_Action(G);
                    break;
                default:
                     Console.WriteLine("Invalid Option, Please Try Again.");
                     break;
             }
        }
    }
}
