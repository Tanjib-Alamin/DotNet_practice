using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Example
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double Fees { get; set; }
        public bool IsActive { get; set; }
        public List<Topic> Topics{ get; set; }
        public List<CouseRegistration> courseRegistrations { get; set; }
    }
}
