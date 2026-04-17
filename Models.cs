using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Maneger.Models
{
    internal class Models
    {
        public enum Mode
        {
            Add_Mode ,
            Update_Mode,
            Delete_Mode,
            Clear_Mode,
        }
        public enum Undo_Mode
        {
            Add_New_Student ,
            Update_Student  ,
            Delete_Student ,
            Clear_Students ,
        }
        public static Student S_Undo = null;
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Date_Birth { get; set; }
            public string Phone_Number { get; set; }
            public string Gender { get; set; }

            public Student(string Name, string Date_Birth, string Phone_Number, string Gender, int ID = 1)
            {
                this.Id = ID;
                this.Name = Name;
                this.Date_Birth = Date_Birth;
                this.Phone_Number = Phone_Number;
                this.Gender = Gender;
            }
        }
    }
}
