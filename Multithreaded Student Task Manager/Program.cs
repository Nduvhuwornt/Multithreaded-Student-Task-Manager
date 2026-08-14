//using System;
using System.Collections.Generic;
using System.Threading;

namespace StudentTaskManager
{
    // 1. Student class containing Name, Student Number, and Marks
    class Student
    {
        public string Name { get; set; }
        public string StudentNumber { get; set; }
        public double Marks { get; set; }

        public Student(string name, string studentNumber, double marks)
        {
            Name = name;
            StudentNumber = studentNumber;
            Marks = marks;
        }
    }

    class Program
    {
        // Shared list of students used by all the threads
        static List<Student> students = new List<Student>
        {
            new Student("Lefa", "ST001", 75),
            new Student("Naledi", "ST002", 62),
            new Student("Sipho", "ST003", 88),
            new Student("Amahle", "ST004", 54),
            new Student("Tumelo", "ST005", 91)
        };

        // A lock object so console output from different threads doesn't get jumbled
        static readonly object consoleLock = new object();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Multithreaded Student Task Manager ===\n");

            // 4. Create the threads for each task
            Thread infoThread = new Thread(DisplayStudentInformation);
            Thread averageThread = new Thread(CalculateAverageMark);
            Thread reportThread = new Thread(GenerateReport);

            // Give the threads readable names (useful for demonstrating concurrency)
            infoThread.Name = "InfoThread";
            averageThread.Name = "AverageThread";
            reportThread.Name = "ReportThread";

            // Start all three threads
            infoThread.Start();
            averageThread.Start();
            reportThread.Start();

            // Wait for all threads to finish before ending the program
            infoThread.Join();
            averageThread.Join();
            reportThread.Join();

            Console.WriteLine("\nAll tasks complete. Press any key to exit...");
            Console.ReadKey();
        }

        // Task 1: Display student information
        static void DisplayStudentInformation()
        {
            lock (consoleLock)
            {
                Console.WriteLine("Student Information Thread Started...");
            }

            foreach (Student s in students)
            {
                Thread.Sleep(200); // simulate work being done
                lock (consoleLock)
                {
                    Console.WriteLine($"Student: {s.Name}");
                    Console.WriteLine($"Student Number: {s.StudentNumber}");
                    Console.WriteLine($"Marks: {s.Marks}\n");
                }
            }
        }

        // Task 2: Calculate the average mark
        static void CalculateAverageMark()
        {
            lock (consoleLock)
            {
                Console.WriteLine("Calculating Average Thread Started...");
            }

            Thread.Sleep(300); // simulate work being done

            double total = 0;
            foreach (Student s in students)
            {
                total += s.Marks;
            }
            double average = total / students.Count;

            lock (consoleLock)
            {
                Console.WriteLine($"Average Mark: {average:F1}\n");
            }
        }

        // Task 3: Generate a report
        static void GenerateReport()
        {
            lock (consoleLock)
            {
                Console.WriteLine("Report Thread Started...");
            }

            Thread.Sleep(400); // simulate work being done

            lock (consoleLock)
            {
                Console.WriteLine("----- STUDENT REPORT -----");
                foreach (Student s in students)
                {
                    Console.WriteLine($"{s.StudentNumber} | {s.Name} | Marks: {s.Marks}");
                }
                Console.WriteLine("---------------------------");
                Console.WriteLine("Report Generation Complete.\n");
            }
        }
    }
}