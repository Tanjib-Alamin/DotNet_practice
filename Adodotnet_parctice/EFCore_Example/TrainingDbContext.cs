using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Example
{
    public class TrainingDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=TanjibAlamin\SQLEXPRESS;Database=DotNetTest_App;User Id=sa;Password=Ta364055@sql.com;TrustServerCertificate=True;");
            }
           
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Topic>().ToTable("Topics");
            modelBuilder.Entity<CouseRegistration>().ToTable("CouseRegistrations");
            modelBuilder.Entity<CouseRegistration>().HasKey(cr => new { cr.courseId, cr.studentId });
        }

        public  DbSet<Student> students {  get; set; }
        public  DbSet<Course> courses {  get; set; }

    }
}
