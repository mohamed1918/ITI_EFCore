using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ITI_EFCore
{
    
    public class Student
    {
        public int ID { get; set; }
        [Required, MaxLength(50)]
        public string FName { get; set; }
        [Required, MaxLength(50)]
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }

        public int Dept_ID { get; set; }
        public Department Department { get; set; }

        public ICollection<Stud_Course> StudCourses { get; set; }
    }

    public class Department
    {
        public int ID { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        public DateTime HiringDate { get; set; }

        public int? Manager_ID { get; set; }
        public Instructor Manager { get; set; }

        public ICollection<Student> Students { get; set; }
        public ICollection<Instructor> Instructors { get; set; }
    }

    
    public class Course
    {
        public int ID { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(250)]
        public string Description { get; set; }
        public int Duration { get; set; }

        public int Topic_ID { get; set; }
        public Topic Topic { get; set; }

        public ICollection<Stud_Course> StudCourses { get; set; }
        public ICollection<Course_Inst> CourseInsts { get; set; }
    }

    
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public decimal HourRateBouns { get; set; }

        public int Dept_ID { get; set; }
        public Department Department { get; set; }

        public Department ManagedDepartment { get; set; }

        public ICollection<Course_Inst> CourseInsts { get; set; }
    }

    
    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public ICollection<Course> Courses { get; set; }
    }

    
    public class Stud_Course
    {
        public int stud_ID { get; set; }
        public Student Student { get; set; }

        public int Course_ID { get; set; }
        public Course Course { get; set; }

        public int Grade { get; set; }
    }

    
    public class Course_Inst
    {
        public int inst_ID { get; set; }
        public Instructor Instructor { get; set; }

        public int Course_ID { get; set; }
        public Course Course { get; set; }

        public string Evaluate { get; set; }
    }
}
