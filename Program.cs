using ConsoleDI.Repository;
using ConsoleDI.Servic;
using DemoInterfaceDI.Repository;
using DemoInterfaceDI.Servic;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        //Dependentcy Injection
        //Polymorphism
        IStudentsRepository repository = new StudentsRepository();
        IService service = new StudentsService(repository);
        IBooksRepository _repository = new BooksRepository();
        IService _service = new BooksService(_repository);
        do
        {
            Console.WriteLine("1.Students management");
            Console.WriteLine("2.Books management");
            Console.WriteLine("3.Exit");
            Console.Write("choice: ");
            try
            {
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        StudentsMenu(service);
                        break;
                    case 2:
                        BooksMenu(_service);
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Please, Enter number!");
            }

        } while (true);
    }
    static void StudentsMenu(IService service)
    {
        do
        {
            Console.WriteLine("1.Show all student");
            Console.WriteLine("2.Add new student");
            Console.WriteLine("3.Update student");
            Console.WriteLine("4.Delete student");
            Console.WriteLine("5.Exit");
            Console.Write("Choice: ");
            //Exception
            try
            {
                int choice2 = int.Parse(Console.ReadLine());
                switch (choice2)
                {
                    case 1:
                        service.Show();
                        break;
                    case 2:
                        service.Create();
                        break;
                    case 3:
                        service.Update();
                        break;
                    case 4:
                        service.Delete();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Please, Enter number!");
            }
        } while (true);
    }

    static void BooksMenu(IService service)
    {
        do
        {
            Console.WriteLine("1.Show all book");
            Console.WriteLine("2.Add new book");
            Console.WriteLine("3.Update book");
            Console.WriteLine("4.Delete book");
            Console.WriteLine("5.Exit");
            Console.Write("Choice: ");
            try
            {
                int choice2 = int.Parse(Console.ReadLine());
                switch (choice2)
                {
                    case 1:
                        service.Show();
                        break;
                    case 2:
                        service.Create();
                        break;
                    case 3:
                        service.Update();
                        break;
                    case 4:
                        service.Delete();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Please, Enter number!");
            }
        } while (true);
    }
}


