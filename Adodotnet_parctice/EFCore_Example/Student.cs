using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Example
{
    public class Student
    {
        public int Id { get; set; }
        public string  Name { get; set; }
        public string Email { get; set; }
        public double Cgpa {  get; set; }
        public List<CouseRegistration> courseRegistrations { get; set; }
    }
}
