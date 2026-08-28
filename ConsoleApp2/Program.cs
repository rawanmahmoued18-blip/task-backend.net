using System;
   
namespace MyProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name : ");
            string name = Console.ReadLine();
            Console.Write("Enter your Exam Score : ");
            double score = double.Parse(Console.ReadLine());

            while (score < 0 || score > 100)
            {
                Console.WriteLine("invalid score");
                Console.Write("Enter your Exam Score : ");
                 score = double.Parse(Console.ReadLine());

            }
            Console.Write("Enter yor attendance rate : ");
            double rate = double.Parse(Console.ReadLine());
            while (rate < 0 || rate > 100)
            {
                Console.WriteLine("invalid rate");
                Console.Write("Enter yor attendance rate : ");
                 rate = double.Parse(Console.ReadLine());
            }
            if (rate < 75)
            {
                Console.WriteLine("Status: Failed - Reason: Low Attendance Rate");
                return;
            }
           
                if (score >= 90 )
                {
                    Console.WriteLine(" Grade: A (Excellent)");
                }else if (score >= 80)
                {
                    Console.WriteLine("B (Very Good)");
                }
                else if (score >= 70)
                {
                    Console.WriteLine(" Grade: C (Good)");
                }
                else if (score >= 50)
                {
                    Console.WriteLine(" Grade: D (Pass)");
                }
                else
                {
                    Console.WriteLine("Grade: F(Fail)");
                }        
        }
    }
}