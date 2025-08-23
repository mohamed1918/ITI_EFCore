using System;
using System.Linq;

namespace ITI_EFCore
{
    class Program
    {
        static void Main(string[] args)
        {
            using var context = new ITIContext();

            #region Student CRUD
            Console.WriteLine(" Student CRUD ");
            var st = new Student { FName = "Ali", LName = "Ahmed", Address = "Cairo", Age = 22, Dep_Id = 1 };
            context.Students.Add(st);
            context.SaveChanges();

            foreach (var s in context.Students.ToList())
                Console.WriteLine($"{s.ID} - {s.FName} {s.LName}");

            var student = context.Students.First();
            student.Address = "Alexandria";
            context.SaveChanges();

            context.Students.Remove(student);
            context.SaveChanges();
            #endregion

            #region Department CRUD
            Console.WriteLine("\n Department CRUD ");
            var dep = new Department { Name = "Computer Science", Ins_ID = 1, HiringDate = DateTime.Now };
            context.Departments.Add(dep);
            context.SaveChanges();

            foreach (var d in context.Departments.ToList())
                Console.WriteLine($"{d.ID} - {d.Name}");

            var department = context.Departments.First();
            department.Name = "Information Technology";
            context.SaveChanges();

            context.Departments.Remove(department);
            context.SaveChanges();
            #endregion

            #region Course CRUD
            Console.WriteLine("\n Course CRUD ");
            var crs = new Course { Name = "C# Programming", Description = "Intro to C#", Duration = 60, Top_ID = 1 };
            context.Courses.Add(crs);
            context.SaveChanges();

            foreach (var c in context.Courses.ToList())
                Console.WriteLine($"{c.ID} - {c.Name}");

            var course = context.Courses.First();
            course.Description = "Advanced C#";
            context.SaveChanges();

            context.Courses.Remove(course);
            context.SaveChanges();
            #endregion

            #region Instructor CRUD
            Console.WriteLine("\n Instructor CRUD ");
            var inst = new Instructor { Name = "Mohamed", Salary = 10000, Adress = "Cairo", HourRateBouns = 150, Dept_ID = 1 };
            context.Instructors.Add(inst);
            context.SaveChanges();

            foreach (var i in context.Instructors.ToList())
                Console.WriteLine($"{i.ID} - {i.Name}");

            var instructor = context.Instructors.First();
            instructor.Salary = 12000;
            context.SaveChanges();

            context.Instructors.Remove(instructor);
            context.SaveChanges();
            #endregion

            #region Topic CRUD
            Console.WriteLine("\n Topic CRUD ");
            var topic = new Topic { Name = "Databases" };
            context.Topics.Add(topic);
            context.SaveChanges();

            foreach (var t in context.Topics.ToList())
                Console.WriteLine($"{t.ID} - {t.Name}");

            var top = context.Topics.First();
            top.Name = "Entity Framework";
            context.SaveChanges();

            context.Topics.Remove(top);
            context.SaveChanges();
            #endregion

            #region Stud_Course CRUD
            Console.WriteLine("\n Stud_Course CRUD ");
            var sc = new Stud_Course { stud_ID = 1, Course_ID = 1, Grade = 90 };
            context.StudCourses.Add(sc);
            context.SaveChanges();

            foreach (var s in context.StudCourses.ToList())
                Console.WriteLine($"Student {s.stud_ID} - Course {s.Course_ID} - Grade {s.Grade}");

            var studCourse = context.StudCourses.First();
            studCourse.Grade = 95;
            context.SaveChanges();

            context.StudCourses.Remove(studCourse);
            context.SaveChanges();
            #endregion

            #region Course_Inst CRUD
            Console.WriteLine("\n Course_Inst CRUD ");
            var ci = new Course_Inst { inst_ID = 1, Course_ID = 1, Evaluate = "Excellent" };
            context.CourseInsts.Add(ci);
            context.SaveChanges();

            foreach (var c in context.CourseInsts.ToList())
                Console.WriteLine($"Instructor {c.inst_ID} - Course {c.Course_ID} - Eval {c.Evaluate}");

            var courseInst = context.CourseInsts.First();
            courseInst.Evaluate = "Very Good";
            context.SaveChanges();

            context.CourseInsts.Remove(courseInst);
            context.SaveChanges();
            #endregion

           
        }
    }
}
