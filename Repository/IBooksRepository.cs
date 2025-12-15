using DemoInterfaceDI.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Reflection.Metadata.BlobBuilder;

namespace DemoInterfaceDI.Repository
{
    public interface IBooksRepository
    {
        List<Books> GetAllBooks();
        Books GetBook(int id);
        void Add(Books book);
        void Update(Books book);
        void Delete(int id);
        void DeleteAll();
    }
}
