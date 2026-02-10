using System;
using System.Collections.Generic;

namespace University_Course_Registration_System
{
    // =========================
    // Program (Menu-Driven)
    // =========================
    class Program
    {
        static void Main()
        {
            UniversitySystem system = new UniversitySystem();
            bool exit = false;

            Console.WriteLine("Welcome to University Course Registration System");

            while (!exit)
            {
                Console.WriteLine("\n1. Add Course");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Register Student for Course");
                Console.WriteLine("4. Drop Student from Course");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Display Student Schedule");
                Console.WriteLine("7. Display System Summary");
                Console.WriteLine("8. Exit");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            // Add Course
                            Console.WriteLine("Enter course code:");
                            string code = Console.ReadLine();

                            Console.WriteLine("Enter course name:");
                            string name = Console.ReadLine();

                            Console.WriteLine("Enter credits:");
                            int credits = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter max capacity:");
                            int capacity = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter prerequisites (comma separated):");
                            string prereq = Console.ReadLine();

                            List<string> prereqList = new List<string>(prereq.Split(','));

                            system.AddCourse(code, name, credits, capacity, prereqList);
                            Console.WriteLine("Course added.");
                            break;

                        case "2":
                            // Add Student
                            Console.WriteLine("Enter student ID:");
                            string studentId = Console.ReadLine();

                            Console.WriteLine("Enter student name:");
                            string studentName = Console.ReadLine();

                            Console.WriteLine("Enter major:");
                            string major = Console.ReadLine();

                            Console.WriteLine("Enter max credits:");
                            int maxCredits = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter completed courses (comma separated):");
                            string completed = Console.ReadLine();

                            List<string> completedList = new List<string>(completed.Split(','));

                            system.AddStudent(studentId, studentName, major, maxCredits, completedList);
                            Console.WriteLine("Student added.");
                            break;

                        case "3":
                            // Register Student for Course
                            Console.WriteLine("Enter student ID:");
                            string regStudentId = Console.ReadLine();

                            Console.WriteLine("Enter course code:");
                            string regCourseCode = Console.ReadLine();

                            system.RegisterStudentForCourse(regStudentId, regCourseCode);
                            break;

                        case "4":
                            // Drop Student from Course
                            Console.WriteLine("Enter student ID:");
                            string dropStudentId = Console.ReadLine();

                            Console.WriteLine("Enter course code:");
                            string dropCourseCode = Console.ReadLine();

                            system.DropStudentFromCourse(dropStudentId, dropCourseCode);
                            break;

                        case "5":
                            // Display All Courses
                            system.DisplayAllCourses();
                            break;

                        case "6":
                            // Display Student Schedule
                            Console.WriteLine("Enter student ID:");
                            string scheduleId = Console.ReadLine();

                            system.DisplayStudentSchedule(scheduleId);
                            break;

                        case "7":
                            // Display System Summary
                            system.DisplaySystemSummary();
                            break;

                        case "8":
                            exit = true;
                            Console.WriteLine("Exiting...");
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
