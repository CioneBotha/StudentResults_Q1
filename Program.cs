using System;

namespace StudentResults_Q1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declaring my variables
            string studentName;
            double mark1, mark2, mark3;
            double total, average;
            string result;

            // I prompt the user for their name 
            Console.Write("Enter student name: ");
            studentName = Console.ReadLine();

            // I prompt the user to enter their marks for their 3 subjects
            mark1 = GetValidMark("Enter mark for Subject 1: ");
            mark2 = GetValidMark("Enter mark for Subject 2: ");
            mark3 = GetValidMark("Enter mark for Subject 3: ");

            // Here I calculated their average marks
            total = mark1 + mark2 + mark3;
            average = total / 3;

            // Here I determine if the student passed or failed
            result = (average >= 50) ? "PASS" : "FAIL";

            // This will be the output of the program after prompting the user and calculations
            Console.WriteLine("\n===== STUDENT RESULTS =====");
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Total Marks: " + total);
            Console.WriteLine("Average Marks: " + average.ToString("F1"));
            Console.WriteLine("Result: " + result);
            Console.WriteLine("Result Issued At: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // This method ensures that only numeric values are entered
        static double GetValidMark(string message)
        {
            double mark;

            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out mark))
                {
                    return mark;
                }
                else
                {
                    //If they don't enter a numeric value this error message will appear 
                    Console.WriteLine("Invalid input! Please enter a numeric value.");
                }
            }
        }
    }
}