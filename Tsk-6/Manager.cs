using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsk_6
{
    internal class Manager
    {
        List<Student> students = new List<Student>();

        public void AddStudent()
        {
            students.Add(
                new Student()
                {
                    Id = 1,
                    Name ="thasmeer",
                    Course = ".Net",
                    Age = 22

                });

            students.Add(
                new Student()
                {
                    Id = 2,
                    Name = "Fami",
                    Course ="Mern",
                    Age = 21
                });
        }

        public void ViewStudent()
        {
            foreach(Student view in students)
            {
                Console.WriteLine($"ID = {view.Id}");
                Console.WriteLine($"NAME = {view.Name}");
                Console.WriteLine($"COURSE = {view.Course}");
                Console.WriteLine($"AGE = {view.Age}");
            }
        }

        public void Search()
        {
            Console.WriteLine("Enter ID to Search it");
            int id = Convert.ToInt32(Console.ReadLine());

            var Result = students.FirstOrDefault(n => n.Id == id);
            
            if(Result != null)
            {
                Console.WriteLine(Result.Name);
            }
        }

        public void Update()
        {
            foreach(Student update in students)
            {
                if(update.Id == 2)
                {
                    update.Name = "famil";
                }
            }
        }

        public void Delete()
        {
            students.RemoveAt(1);
        }
    }
}
