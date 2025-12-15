using DemoInterfaceDI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoInterfaceDI.Repository
{
    public class BooksRepository : IBooksRepository
    {
        public List<Books> books = new List<Books>();
        public void Add(Books book)
        {
            books.Add(book);
        }

        public void Delete(int id)
        {
            var _book = GetBook(id);
            if (_book != null)
            {
                books.Remove(_book);
            }
        }

        public void DeleteAll()
        {
            books.Clear();
        }

        public List<Books> GetAllBooks()
        {
            return books;
        }

        public Books GetBook(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        public void Update(Books book)
        {
            var _book = GetBook(book.Id);
            if (_book != null)
            {
                _book.Title = book.Title;
                _book.Author = book.Author;
                _book.Description = book.Description;
            }
        }
    }
}
