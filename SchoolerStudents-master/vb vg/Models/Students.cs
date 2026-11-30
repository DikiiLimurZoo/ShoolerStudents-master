using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SchoolerStudents.Models
{
    public class Students
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronimyc { get; set; }
        public double Avg_grade { get; set; }
        public int Age { get; set; }
        public Group Group { get; set; }
        public List<int> Grades { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool isMale { get; set; } //Male муж, female жен

        public Students(string name, string surname, string patronimyc, DateTime dob, bool isMale)
        {
            Name = name;
            Surname = surname;
            Patronimyc = patronimyc;
            DateOfBirth = dob;
            this.isMale = isMale;
            Age = DateTime.Now.Year - dob.Year;
        }
    }
}
