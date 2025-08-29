using System;
using System.Linq;

namespace ITI_EFCore
{
    class Program
    {
        static void Main(string[] args)
        {
            using var context = new ITIContext();

            

            #region Insert Data

            var dept = new Department { Name = "CS", HiringDate = DateTime.Now };
            var manager = new Instructor { Name = "Dr. Ali", Salary = 15000, Address = "Cairo", HourRateBouns = 200, Department = dept };
            dept.Manager = manager;

            context.Departments.Add(dept);
            context.SaveChanges();

            var student = new Student { FName = "Omar", LName = "Khaled", Address = "Giza", Age = 21, Department = dept };
            context.Students.Add(student);
            context.SaveChanges();

            var topic = new Topic { Name = "Programming" };
            var course = new Course { Name = "C#", Description = "EF Core Course", Duration = 40, Topic = topic };
            context.Courses.Add(course);
            context.SaveChanges();

            var studCourse = new Stud_Course { Student = student, Course = course, Grade = 95 };
            context.StudCourses.Add(studCourse);
            context.SaveChanges();

            var courseInst = new Course_Inst { Instructor = manager, Course = course, Evaluate = "Excellent" };
            context.CourseInsts.Add(courseInst);
            context.SaveChanges();

            #endregion

            #region Queries

            Console.WriteLine("\nAll Students with Departments:");
            var students = context.Students.Select(s => new { s.FName, Dept = s.Department.Name }).ToList();
            foreach (var s in students)
                Console.WriteLine($"{s.FName} - {s.Dept}");

            Console.WriteLine("\nAll Courses with Topics:");
            var courses = context.Courses.Select(c => new { c.Name, Topic = c.Topic.Name }).ToList();
            foreach (var c in courses)
                Console.WriteLine($"{c.Name} - {c.Topic}");

            Console.WriteLine("\nStudent Courses:");
            var scs = context.StudCourses.Select(sc => new { StudentName = sc.Student.FName, CourseName = sc.Course.Name, sc.Grade }).ToList();
            foreach (var sc in scs)
                Console.WriteLine($"{sc.StudentName} - {sc.CourseName} - {sc.Grade}");

            Console.WriteLine("\nInstructor Courses:");
            var cis = context.CourseInsts
                .Select(ci => new { InstructorName = ci.Instructor.Name, CourseName = ci.Course.Name, ci.Evaluate })
                .ToList();
            foreach (var ci in cis)
                Console.WriteLine($"{ci.InstructorName} - {ci.CourseName} - {ci.Evaluate}");

            #endregion

            
        }
    }
}
