using ConsoleDI.Repository;
using ConsoleDI.Servic;

class Program
{
    static void Main(string[] args)
    {
        IStudentsRepository repository = new StudentsRepository();
        IStudentsService service = new StudentsService(repository); //Dependentcy Injection
            do
            {
                Console.WriteLine("1.Show all student");
                Console.WriteLine("2.Add new student");
                Console.WriteLine("3.Update student");
                Console.WriteLine("4.Delete student");
                Console.WriteLine("5.Quit");
                Console.Write("Choice: ");
            //Exception
            try
            {
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        service.ShowStudent();
                        break;
                    case 2:
                        service.CreateStudent();
                        break;
                    case 3:
                        service.UpdateStudent();
                        break;
                    case 4:
                        service.DeleteStudent();
                        break;
                    case 5:
                        return;
                }
            }catch (Exception ex)
            {
                Console.WriteLine("Please, Enter number!"); 
            }
            } while (true);
    }
}


