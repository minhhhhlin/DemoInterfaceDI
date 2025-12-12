using ConsoleDI.Repository;
using ConsoleDI.Servic;

class Program
{
    static void Main(string[] args)
    {
        IStudentsRepository repository = new StudentsRepository();
        IStudentsService service = new StudentsService(repository); //tiem dependentcy
        do
        {
            Console.WriteLine("1.Show all student");
            Console.WriteLine("2.Add new student");
            Console.WriteLine("3.Update student");
            Console.WriteLine("4.Delete student");
            Console.WriteLine("5.Quit");
            Console.Write("Choice: ");
            String choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    service.ShowStudent();
                    break;
                case "2":
                    service.CreateStudent();
                    break;
                case "3":
                    service.UpdateStudent();
                    break;
                case "4":
                    service.DeleteStudent();
                    break;
                case "5":
                    return;
            }
        } while (true);
    }
}


