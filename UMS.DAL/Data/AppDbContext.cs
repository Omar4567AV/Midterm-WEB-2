using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text;

namespace UMS.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<Models.CourseEntity> Courses { get; set; }
        public DbSet<Models.StudentEntity> Students { get; set; }
        public DbSet<Models.RegistrationEntity> Enrollments { get; set; }

        public DbSet<Models.SemesterEntity> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Models.CourseEntity>().ToTable("Courses");
            modelBuilder.Entity<Models.StudentEntity>().ToTable("Students");
            modelBuilder.Entity<Models.RegistrationEntity>().ToTable("Enrollments");
            modelBuilder.Entity<Models.SemesterEntity>().ToTable("Semesters");

        }
    }
}