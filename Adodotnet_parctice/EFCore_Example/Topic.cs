using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Example
{
    public class Topic
    {
        public int Id { get; set; }
        public string   Title { get; set; }
        public bool IsActive { get; set; }
        public int CoursId { get; set; }
        public Course Course { get; set; }
    }
}
