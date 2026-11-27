using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Example
{
    public class CouseRegistration
    {
        public int courseId { get; set; }
        public Course courses { get; set; }
        public int studentId { get; set; }
        public Student students { get; set; }
        public DateTime registrationDate { get; set; }

    }
}
