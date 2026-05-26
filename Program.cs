using System;

namespace GradeCalculator
{
    class Student
    {
        // Function to calculate average
        public double CalculateAverage(int maths, int physics, int chemistry, int cs)
        {
            return (maths + physics + chemistry + cs) / 4.0;
        }

        // Function to calculate grade
        public char CalculateGrade(double average)
        {
            if (average >= 80)
                return 'A';
            else if (average >= 70)
                return 'B';
            else if (average >= 60)
                return 'C';
            else if (average >= 50)
                return 'D';
            else
                return 'F';
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input marks
                Console.Write("Enter Maths marks: ");
                int maths = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Physics marks: ");
                int physics = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Chemistry marks: ");
                int chemistry = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Computer Science marks: ");
                int cs = Convert.ToInt32(Console.ReadLine());

                // Create object
                Student s = new Student();

                // Calculate average and grade
                double average = s.CalculateAverage(maths, physics, chemistry, cs);
                char grade = s.CalculateGrade(average);

                Console.WriteLine("\nAverage Marks: " + average);
                Console.WriteLine("Grade: " + grade);

                // Switch statement
                switch (grade)
                {
                    case 'A':
                        Console.WriteLine("Excellent! Your grade is A");
                        break;

                    case 'B':
                        Console.WriteLine("Good! Your grade is B");
                        break;

                    case 'C':
                        Console.WriteLine("Satisfactory. Your grade is C");
                        break;

                    case 'D':
                        Console.WriteLine("Pass. Your grade is D");
                        break;

                    default:
                        Console.WriteLine("Fail. Your grade is F");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid Input: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}