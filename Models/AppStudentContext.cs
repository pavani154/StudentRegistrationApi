using Microsoft.EntityFrameworkCore;
namespace StudentRegistrationApi.Models
{
    public class AppStudentContext:DbContext
    {
        public AppStudentContext(DbContextOptions<AppStudentContext> options) : base(options) { }
        public DbSet <StudentInfo> Users { get; set; }

    }

    
}
