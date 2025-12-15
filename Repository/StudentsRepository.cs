using ConsoleDI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleDI.Repository
{
    //Implement
    public class StudentsRepository : IStudentsRepository
    {
        private List<Students> students = new();//Generics
        public void Add(Students student)
        {
            students.Add(student);
        }

        public void Delete(int id)
        {
            var _student = GetById(id);
            if (_student != null)
            {
                students.Remove(_student);
            }
        }
        public List<Students> GetAll()//Generics
        {
            return students;
        }

        public Students GetById(int id)
        {
            return students.FirstOrDefault(s => s.id == id);
        }

        public void Update(Students student)
        {
            var _student = GetById(student.id);
            if( _student != null)
            {
                _student.name = _student.name;
                _student.age = _student.age;
            }

        }
    }
}
