using ConsoleDI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleDI.Repository
{
    //Interface
    public interface IStudentsRepository
    {
        List<Students> GetAll();
        Students GetById(int id);
        void Add(Students student);
        void Update(Students student);
        void Delete(int id);

    }
}
