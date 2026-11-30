using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolerStudents.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronimyc { get; set; }
        List<string> AcademicList {  get; set; }
    }
}
