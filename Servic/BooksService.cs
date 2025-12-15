using ConsoleDI.Servic;
using DemoInterfaceDI.Models;
using DemoInterfaceDI.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoInterfaceDI.Servic
{
    public class BooksService : IService
    {
        private int nextId = 1;
        private readonly IBooksRepository _booksRepository;
        public BooksService(IBooksRepository booksRepository)
        {
            _booksRepository = booksRepository;
        }
        public void Create()
        {
            Console.Write("Enter title: ");
            String title = Console.ReadLine();
            Console.Write("Enter author: ");
            String author = Console.ReadLine();
            Console.Write("Enter description: ");
            String description = Console.ReadLine();
            _booksRepository.Add(new Books { Id = nextId++, Title = title, Author = author, Description = description });
            Console.WriteLine("Successfully!!!");
        }

        public void Delete()
        {
            Console.Write("Enter id: ");
            int id = int.Parse(Console.ReadLine());
            var _books = _booksRepository.GetBook(id);
            if (_books == null)
            {
                Console.WriteLine("Book is not found!");
            }
            _booksRepository.Delete(id);
            Console.WriteLine("Successfully!!!");
        }

        public void Show()
        {
            var _books = _booksRepository.GetAllBooks();
            if (!_books.Any())
            {
                Console.WriteLine("Book list is empty!");
                return;
            }
            foreach (var b in _books)
            {
                Console.WriteLine($"| {b.Id,-3} | {b.Title,-3} | {b.Author,-3} | {b.Description,-4} |");
            }
        }

        public void Update()
        {
            Console.Write("Enter id: ");
            int id = int.Parse(Console.ReadLine());
            var _books = _booksRepository.GetBook(id);
            if (_books == null)
            {
                Console.WriteLine("Book is not found!");
            }
            Console.Write("Enter title: ");
            _books.Title = Console.ReadLine();
            Console.Write("Enter author: ");
            _books.Author = Console.ReadLine();
            Console.Write("Enter description: ");
            _books.Description = Console.ReadLine();
            _booksRepository.Update(_books);
            Console.WriteLine("Successfully!!!");
        }
    }
}
