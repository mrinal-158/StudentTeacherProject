using Microsoft.EntityFrameworkCore;
using StudentTeacherProject.Models;

namespace StudentTeacherProject.Data
{
    public class StudentTeacherDB : DbContext
    {
        public StudentTeacherDB(DbContextOptions<StudentTeacherDB> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
    }
}
