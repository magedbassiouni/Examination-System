 namespace Examination_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Doctor doctor = new Doctor();
            Student student = new Student();

            while (true)
            {
                Console.WriteLine("\n===== Examination System =====");
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");
                Console.Write("Choose: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        doctor.DoctorMode();
                        break;

                    case 2:
                        student.StudentMode(doctor.Questions);
                        break;

                    case 3:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
    
}
