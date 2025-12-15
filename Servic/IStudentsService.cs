using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleDI.Servic
{
    //Interface
    public interface IStudentsService
    {
        void CreateStudent();
        void ShowStudent();
        void UpdateStudent();
        void DeleteStudent();
    }
}
