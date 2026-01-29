using System.ComponentModel;
using System.ComponentModel.Design;
using System.Transactions;

namespace COMP003A.LectureActivity3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Section A - Academic Term Identification");
            int currentMonth;
            currentMonth = DateTime.Now.Month;
            Console.Write("Current Month: ");
            Console.WriteLine("9");

            if (currentMonth >= 8 - 12)
            {
                Console.WriteLine("Fall Term");
            }
            else if (currentMonth >= 6 - 7)
                Console.WriteLine("Summer Term");
            else
            {
                Console.WriteLine("Spring Term");
            }

            Console.WriteLine("Section B: Campus Access Check");
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Are you currently enrolled? (yes/no) no");
            bool isEnrolled = Console.ReadLine() == ("no");
            Console.WriteLine("Do you have a valid student ID? (yes/no) yes");
            bool hasStudentId = Console.ReadLine() == ("yes");
            if (age >= 18)
                if (isEnrolled || hasStudentId)
                {
                    Console.WriteLine("Campus Access Denied");
                }
                else
                {
                    Console.WriteLine("Campus Access Granted");
                }

            Console.WriteLine("Section C: Semester Code Lookup");
            Console.WriteLine("Enter a semester code: (SP, SU, FA): FA");
            int semesterCode = int.Parse(Console.ReadLine());
            switch (semesterCode)
            {
                case 1:
                    Console.WriteLine("Spring");
                    break;
                case 2:
                    Console.WriteLine("Summer");
                    break;
                case 3:
                    Console.WriteLine("Fall");
                    break;
                default:
                    Console.WriteLine("Invalid semester code");
                    break;
            }
        }
    }
}
