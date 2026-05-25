using Microsoft.EntityFrameworkCore;
using SchoolManager_A2.Models;

namespace SchoolManager_A2.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new SchoolManager_A2Context(
                serviceProvider.GetRequiredService<DbContextOptions<SchoolManager_A2Context>>());

            if (context.Student.Any() || context.Course.Any())
            {
                return;
            }

            var students = new Student[]
            {
                new Student { Name = "Alice Johnson", Gender = "Female", DateOfBirth = new DateTime(2000, 1, 1), Email = "alice@example.com", PhoneNumber = "123-456-7890" },
                new Student { Name = "Bob Smith", Gender = "Male", DateOfBirth = new DateTime(1999, 2, 2), Email = "bob@example.com", PhoneNumber = "234-567-8901" },
                new Student { Name = "Charlie Brown", Gender = "Male", DateOfBirth = new DateTime(2001, 3, 3), Email = "charlie@example.com", PhoneNumber = "345-678-9012" },
                new Student { Name = "Diana Prince", Gender = "Female", DateOfBirth = new DateTime(1998, 4, 4), Email = "diana@example.com", PhoneNumber = "456-789-0123" },
                new Student { Name = "Evan White", Gender = "Male", DateOfBirth = new DateTime(2000, 5, 5), Email = "evan@example.com", PhoneNumber = "567-890-1234" },
                new Student { Name = "Fiona Green", Gender = "Female", DateOfBirth = new DateTime(1997, 6, 6), Email = "fiona@example.com", PhoneNumber = "678-901-2345" },
                new Student { Name = "George Black", Gender = "Male", DateOfBirth = new DateTime(1996, 7, 7), Email = "george@example.com", PhoneNumber = "789-012-3456" },
                new Student { Name = "Hannah Blue", Gender = "Female", DateOfBirth = new DateTime(2002, 8, 8), Email = "hannah@example.com", PhoneNumber = "890-123-4567" },
                new Student { Name = "Ian Gray", Gender = "Male", DateOfBirth = new DateTime(1995, 9, 9), Email = "ian@example.com", PhoneNumber = "901-234-5678" },
                new Student { Name = "Julia Red", Gender = "Female", DateOfBirth = new DateTime(1994, 10, 10), Email = "julia@example.com", PhoneNumber = "012-345-6789" },
            };
            context.Student.AddRange(students);
            context.SaveChanges();

            var courses = new Courses[]
            {
                new Courses { Title = "Mathematics", Description = "Basic Mathematics", Credits = 3, DateCreated = DateTime.Now },
                new Courses { Title = "Physics", Description = "Introduction to Physics", Credits = 4, DateCreated = DateTime.Now },
                new Courses { Title = "Chemistry", Description = "Basic Chemistry Concepts", Credits = 3, DateCreated = DateTime.Now },
                new Courses { Title = "Biology", Description = "Introduction to Biology", Credits = 4, DateCreated = DateTime.Now },
                new Courses { Title = "History", Description = "World History Overview", Credits = 3, DateCreated = DateTime.Now },
                new Courses { Title = "Computer Science", Description = "Fundamentals of Computer Science", Credits = 4, DateCreated = DateTime.Now },
                new Courses { Title = "Literature", Description = "English Literature Survey", Credits = 3, DateCreated = DateTime.Now },
                new Courses { Title = "Art", Description = "Introduction to Art Theory", Credits = 2, DateCreated = DateTime.Now },
                new Courses { Title = "Music", Description = "Basics of Music Theory", Credits = 3, DateCreated = DateTime.Now },
                new Courses { Title = "Geography", Description = "Understanding World Geography", Credits = 3, DateCreated = DateTime.Now },
            };
            context.Course.AddRange(courses);
            context.SaveChanges();
        }
    }
}