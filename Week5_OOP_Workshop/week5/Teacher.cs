using System;
namespace Week5_OOP_Workshop
{
    public class Teacher
    {
        public string Name { get; set; }

        public Teacher(string name)
        {
            Name = name;
        }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: Standard teacher salary structure applies.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public NepaliTeacher(string name) : base(name) { }

        public override void Teaching()
        {
            Console.WriteLine($"{Name} teaches in Nepali.");
        }
    }

    public class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name) { }
    }
}