using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
   


        // =========================
        // University System Class
        // =========================
       
            public class UniversitySystem
            {
                public Dictionary<string, Course> AvailableCourses { get; private set; }
                public Dictionary<string, Student> Students { get; private set; }

                public UniversitySystem()
                {
                    AvailableCourses = new Dictionary<string, Course>();
                    Students = new Dictionary<string, Student>();
                }

                public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
                {
                    // 1. Throw ArgumentException if course code exists
                    if (AvailableCourses.ContainsKey(code))
                        throw new ArgumentException("Course already exists.");

                    // 2. Create Course object
                    Course course = new Course(code, name, credits, maxCapacity, prerequisites);

                    // 3. Add to AvailableCourses
                    AvailableCourses.Add(code, course);
                }

                public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
                {
                    // 1. Throw ArgumentException if student ID exists
                    if (Students.ContainsKey(id))
                        throw new ArgumentException("Student already exists.");

                    // 2. Create Student object
                    Student student = new Student(id, name, major, maxCredits, completedCourses);

                    // 3. Add to Students dictionary
                    Students.Add(id, student);
                }

                public bool RegisterStudentForCourse(string studentId, string courseCode)
                {
                    // 1. Validate student and course existence
                    if (!Students.ContainsKey(studentId))
                    {
                        Console.WriteLine("Student not found.");
                        return false;
                    }

                    if (!AvailableCourses.ContainsKey(courseCode))
                    {
                        Console.WriteLine("Course not found.");
                        return false;
                    }

                    // 2. Call student.AddCourse(course)
                    if (Students[studentId].AddCourse(AvailableCourses[courseCode]))
                    {
                        // 3. Display meaningful messages
                        Console.WriteLine("Course registered successfully.");
                        return true;
                    }

                    Console.WriteLine("Course registration failed.");
                    return false;
                }

                public bool DropStudentFromCourse(string studentId, string courseCode)
                {
                    // 1. Validate student existence
                    if (!Students.ContainsKey(studentId))
                    {
                        Console.WriteLine("Student not found.");
                        return false;
                    }

                    // 2. Call student.DropCourse(courseCode)
                    return Students[studentId].DropCourse(courseCode);
                }

                public void DisplayAllCourses()
                {
                    // Display course code, name, credits, enrollment info
                    if (AvailableCourses.Count == 0)
                    {
                        Console.WriteLine("No courses available.");
                        return;
                    }

                    foreach (Course course in AvailableCourses.Values)
                    {
                        Console.WriteLine(
                            $"{course.CourseCode} - {course.CourseName} | " +
                            $"Credits: {course.Credits} | " +
                            $"Enrolled: {course.EnrolledStudents}/{course.MaxCapacity}"
                        );
                    }
                }

                public void DisplayStudentSchedule(string studentId)
                {
                    // Validate student existence
                    if (!Students.ContainsKey(studentId))
                    {
                        Console.WriteLine("Student not found");
                        return;
                    }

                    // Call student.DisplaySchedule()
                    Students[studentId].DisplaySchedule();
                }

                public void DisplaySystemSummary()
                {
                    // Display total students, total courses, average enrollment
                    int totalEnrollments = 0;

                    foreach (Course course in AvailableCourses.Values)
                    {
                        totalEnrollments += course.EnrolledStudents;
                    }

                    Console.WriteLine($"Total Students: {Students.Count}");
                    Console.WriteLine($"Total Courses: {AvailableCourses.Count}");
                    Console.WriteLine($"Average Enrollment per Course: " + $"{(AvailableCourses.Count == 0 ? 0 : (double)totalEnrollments / AvailableCourses.Count):F2}");
                }
            }
        }
    
