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
            Console.WriteLine("Current Month: 9");

            if (currentMonth >= 1 - 5)
            {
                Console.WriteLine("Spring Term");
            }
            else if (currentMonth >= 6 - 7)
                Console.WriteLine("Summer Term");
            else
            {
                Console.WriteLine("Fall Term");
            }

            Console.WriteLine("Section B: Campus Access Check");
            int age;
            Console.WriteLine("Are you currently enrolled? (yes/no)");
            bool isEnrolled;
            Console.WriteLine("yes");
            Console.WriteLine("Do you have a valid student ID? (yes/no)");
            bool hasStudentId;
            Console.WriteLine("no");
            if (age <= 18)
                if (isEnrolled || hasStudentId)
                {
                    Console.WriteLine("Campus Access Granted");
                }
                else
                {
                    Console.WriteLine("Campus Access Denied");
                }

            Console.WriteLine("Section C: Semester Code Lookup");
            int semesterCode;
            Console.WriteLine("Enter a semester code (SP, SU, FA");
            switch ("semesterCode")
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
                default: Console.WriteLine("Invalid semester code");
            }
        }
    }
}
