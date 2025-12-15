using ConsoleDI.Models;
using ConsoleDI.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ConsoleDI.Servic
{
    //Implement

    public class StudentsService : IStudentsService
    {
        private int nextId = 1; 
        //Dependent Injection
        private readonly IStudentsRepository _repository;
        public StudentsService(IStudentsRepository repository)
        {
            _repository = repository;
        }
        public void CreateStudent()
        {
            Console.Write("Enter name: ");
            String name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            _repository.Add(new Students { id = nextId++, name = name, age = age });
            Console.WriteLine("successfully!");
        }

        public void DeleteStudent()
        {
            Console.Write("Enter id: ");
            int id = int.Parse(Console.ReadLine());
            var student = _repository.GetById(id);
            if(student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }
            _repository.Delete(id);
            Console.WriteLine("successfully!");
        }

        public void ShowStudent()
        {
            var studentsList = _repository.GetAll();
            if (!studentsList.Any())
            {
                Console.WriteLine("Students list is empty!");
                return;
            }
            int nameWidth = studentsList.Max(s => s.name.Length) + 2;
            foreach (var student in studentsList)
            {
                Console.WriteLine($"{student.id,-3} | {student.name.PadRight(nameWidth)} | {student.age,-3} ");
            }
        }

        public void UpdateStudent()
        {
            Console.Write("Enter id: ");
            int id = int.Parse(Console.ReadLine());
            var student = _repository.GetById(id);
            if(student == null)
            {
                Console.WriteLine("Student is not found!");
                return;
            }
            Console.Write("Enter new name: ");
            student.name = Console.ReadLine();
            Console.Write("Enter new age: ");
            student.age = int.Parse(Console.ReadLine());
            _repository.Update(student);
            Console.WriteLine("successfully!"); 
        }
    }
}
