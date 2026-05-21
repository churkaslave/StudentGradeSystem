using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grades {
    internal class Program {

        static int getInput()
        {
            int enter = int.Parse(Console.ReadLine());
            return enter;
        }



        static int[][] getGrades()
        {
            Console.WriteLine("Enter your number of students:");
            int studentCount = getInput();

            Console.WriteLine("Enter number of grades for each student:");
            int gradeCount = getInput();

            int[][] grades = new int[studentCount][];

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine($"Student number {i + 1}");

                grades[i] = new int[gradeCount];

                for (int j = 0; j < grades[i].Length; j++)
                {
                    Console.WriteLine($"Enter grade {j + 1}:");

                    int grade = getInput();

                    if (grade < 1 || grade > 5)
                    {
                        Console.WriteLine("Wrong grade! Enter from 1 to 5");
                        j--;
                    }
                    else
                    {
                        grades[i][j] = grade;
                    }
                }
            }

            return grades;
        }

        static double getStudentAvg(int[] grades)
        {
            int sum = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                sum += grades[i];
            }
            return (double) sum / grades.Length;
        }

        static int getWorseStudents(int[][] grades)
        {
            int worstIndex = 0;
            double worstAvg = getStudentAvg(grades[0]);
            for (int i = 1; i < grades.Length; i++)
            {
                double avg = getStudentAvg(grades[i]);
                if(avg < worstAvg)
                {
                    worstAvg = avg;
                    worstIndex = i;
                }
            }
            return worstIndex;
        }

        static double getGeneralAverage(int[][] grades)
        {
            int sum = 0;
            int count = 0;
            for(int i = 0; i < grades.Length; i++)
            {
                for (int j = 0; j < grades[i].Length; j++)
                {
                    sum += grades[i][j];
                    count++;
                }
            }
            return (double)sum / count;
        }


        static int getBestStudents(int[][] grades)
        {
            int bestIndex = 0;
            double bestAvg = getStudentAvg(grades[0]);
            for (int i = 1; i < grades.Length; i++)
            {
                double avg = getStudentAvg(grades[i]);
                if (avg > bestAvg)
                {
                    bestAvg = avg;
                    bestIndex = i;
                }
            }

                return bestIndex;

        }

       
        static void printStudents(int[][] grades, string[] names)
        {

            for (int i = 0; i < grades.Length; i++)
            {
                double avg = getStudentAvg(grades[i]);
                Console.WriteLine(names[i] + ": " + string.Join(", " , grades[i]) + " | Average = " + avg.ToString("F2");


            }

            int best = getBestStudents(grades);

            Console.WriteLine("Best students is: " + names[best]);
            Console.WriteLine("Grades: " + string.Join(", " , grades[best]));
            Console.WriteLine("Average Grades: " + getStudentAvg(grades[best]));
        }

        static string[] getNames(int count)
        {
            string[] names = new string[count];
            for (int i = 0; i< names.Length; i++)
            {
                Console.WriteLine($"Enter name for student {i + 1}:");
                names[i] = Console.ReadLine();
            }
            return names;
        }


        static void Main(string[] args)
        {
            int[][] grades = getGrades();
            string[] names = getNames(grades.Length);

            while(true)
            {
                Console.WriteLine("\n1 - Show all students");
                Console.WriteLine("2 - Show best student");
                Console.WriteLine("3 - Show worst student");
                Console.WriteLine("4 - Show general average");
                Console.WriteLine("5 - Exit");


                Console.WriteLine("Enter your choice:");
                int choice = getInput();


                if (choice == 1)
                {
                    printStudents(grades , names);
                }else if (choice == 2)
                {
                    int best = getBestStudents(grades);

                    Console.WriteLine("Best student is: " + names[best]);
                    Console.WriteLine("Grades: " + string.Join(", " , grades[best]));
                    Console.WriteLine("Average: " + getStudentAvg(grades[best]));
                }
                else if (choice == 3)
                {
                    int worst = getWorseStudents(grades);

                    Console.WriteLine("Worst student is: " + names[worst]);
                    Console.WriteLine("Grades: " + string.Join(", ", grades[worst]));
                    Console.WriteLine("Average: " + getStudentAvg(grades[worst]));
                }
                else if (choice == 4)
                {
                    double generalAvg = getGeneralAverage(grades);

                    Console.WriteLine("General average = " + generalAvg);
                }
                else if (choice == 5)
                {
                    break;
                }else
                {
                    Console.WriteLine("Wrong Choice");
                }
            }
        }
    }
}
