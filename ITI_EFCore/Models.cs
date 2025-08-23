using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITI_EFCore
{
    
    public class Student
    {
        public int ID { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
    }

    
    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Ins_ID { get; set; }

        [Column(TypeName = "date")]
        public DateTime HiringDate { get; set; }

        // One-to-One
        public Instructor Instructor { get; set; }
    }

    
    public class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }
    }

    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Adress { get; set; }
        public decimal HourRateBouns { get; set; }
        public int Dept_ID { get; set; }

        // One-to-One
        public Department Department { get; set; }
    }

    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class Stud_Course
    {
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }
        public int Grade { get; set; }
    }

    public class Course_Inst
    {
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string Evaluate { get; set; }
    }
}
