using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolerStudents.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public bool IsTeacher { get; set; }
    }
}
