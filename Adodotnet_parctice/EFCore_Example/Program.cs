
using EFCore_Example;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello");

TrainingDbContext dbContext = new TrainingDbContext();

Student student = new Student
{
    Name = "Tanjib",
    Email="tanjibalamin99@gmail.com",
    Cgpa=3.5

};

Student student2 = new Student
{
    Name = "Rana",
    Email = "rana99@gmail.com",
    Cgpa = 3.6

};

Student student3 = new Student
{
    Name = "Aman",
    Email = "Aman99@gmail.com",
    Cgpa = 3.6

};
//dbContext.students.Add(student);
//dbContext.students.Add(student2);
//dbContext.students.Add(student3);


//List<Student> students= dbContext.students.ToList();
//Student student1 = dbContext.students.Where(s=> s.Id== 1).FirstOrDefault();
//student1.Cgpa = 6;

//dbContext.SaveChanges();


//if (student1 != null)
//{
//    Console.WriteLine($"Id: {student1.Id}");
//    Console.WriteLine($"Name: {student1.Name}");
//    Console.WriteLine($"Email: {student1.Email}");
//    Console.WriteLine($"CGPA: {student1.Cgpa}");
//}
//else
//{
//    Console.WriteLine("Student Not Found!");
//}
#region start insert
//var topics = new List<Topic>
//{
//    new Topic{Title="getting started", IsActive=true},
//    new Topic{Title="uderstand routing", IsActive=false},
//};

//var course = new Course
//{
//    Title = "Asp.net",
//    Fees=4000,
//    IsActive=true,
//    Topics= new List<Topic>
//{
//    new Topic{Title="getting started", IsActive=true},
//    new Topic{Title="uderstand routing", IsActive=false},
//}
//};

//dbContext.courses.Add(course);
//dbContext.SaveChanges();

#endregion  

#region update
var c1= dbContext.courses.Where(x => x.Id ==1)
    .Include(x=> x.Topics)
    .FirstOrDefault();

Console.WriteLine("hello");



#endregion

