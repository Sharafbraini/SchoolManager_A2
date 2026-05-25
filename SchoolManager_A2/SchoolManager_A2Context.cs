using Microsoft.EntityFrameworkCore;
using SchoolManager_A2.Models;

public class SchoolManager_A2Context(DbContextOptions<SchoolManager_A2Context> options) : DbContext(options)
{
    public DbSet<SchoolManager_A2.Models.Student> Student { get; set; } = default!;
    public DbSet<Courses> Course { get; set; }
}
