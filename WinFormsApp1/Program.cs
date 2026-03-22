using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var context = new AppContext())
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                var teacher1 = new Teacher
                {
                    Name = "igor vintonisin",
                    ExperienceYears = 2,
                    Email = "vintonisin_i@itstep.academy"
                };

                var course1 = new Course
                {
                    Title = "ef core",
                    Description = "the worst course in it step",
                    Price = 1500,
                    Duration = 30,
                    Teacher = teacher1
                };

                var course2 = new Course
                {
                    Title = "csharp",
                    Description = "basic course so not the best",
                    Price = 2000,
                    Duration = 45,
                    Teacher = teacher1
                };

                var student1 = new Student
                {
                    FirstName = "vitalya",
                    LastName = "havdey",
                    Email = "gavdejvitalij8@gmail.com"
                };

                var student2 = new Student
                {
                    FirstName = "egor",
                    LastName = "nosov",
                    Email = "nosov.egor4@email.com"
                };

                context.enrollments.AddRange(
                    new Enrollment {
                        Student = student1,
                        Course = course1,
                        EnrollmentDate = DateTime.Now,
                        Progress = 0
                    },

                    new Enrollment {
                        Student = student1,
                        Course = course2,
                        EnrollmentDate = DateTime.Now,
                        Progress = 0
                    },

                    new Enrollment {
                        Student = student2,
                        Course = course1,
                        EnrollmentDate = DateTime.Now,
                        Progress = 10
                    }
                );

                context.SaveChanges();

                var studentsData = context.students
                    .Include(s => s.enrollments)
                        .ThenInclude(e => e.Course)
                    .ToList();

            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
