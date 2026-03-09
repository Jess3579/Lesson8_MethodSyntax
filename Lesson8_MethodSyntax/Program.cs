using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment8Exercise2
{
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
        public double Tuition { get; set; }
    }

    public class StudentClubs
    {
        public int StudentID { get; set; }
        public string ClubName { get; set; }
    }

    public class StudentGPA
    {
        public int StudentID { get; set; }
        public double GPA { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IList<Student> studentList = new List<Student>() {
                new Student() { StudentID = 1, StudentName = "Frank Furter", Age = 55, Major="Hospitality", Tuition=3500.00} ,
                new Student() { StudentID = 2, StudentName = "Gina Host", Age = 21, Major="Hospitality", Tuition=4500.00 } ,
                new Student() { StudentID = 3, StudentName = "Cookie Crumb",  Age = 21, Major="CIT", Tuition=2500.00 } ,
                new Student() { StudentID = 4, StudentName = "Ima Script",  Age = 48, Major="CIT", Tuition=5500.00 } ,
                new Student() { StudentID = 5, StudentName = "Cora Coder",  Age = 35, Major="CIT", Tuition=1500.00 } ,
                new Student() { StudentID = 6, StudentName = "Ura Goodchild" , Age = 40, Major="Marketing", Tuition=500.00} ,
                new Student() { StudentID = 7, StudentName = "Take Mewith" , Age = 29, Major="Aerospace Engineering", Tuition=5500.00 }
            };

            IList<StudentGPA> studentGPAList = new List<StudentGPA>() {
                new StudentGPA() { StudentID = 1,  GPA=4.0} ,
                new StudentGPA() { StudentID = 2,  GPA=3.5} ,
                new StudentGPA() { StudentID = 3,  GPA=2.0 } ,
                new StudentGPA() { StudentID = 4,  GPA=1.5 } ,
                new StudentGPA() { StudentID = 5,  GPA=4.0 } ,
                new StudentGPA() { StudentID = 6,  GPA=2.5} ,
                new StudentGPA() { StudentID = 7,  GPA=1.0 }
            };

            IList<StudentClubs> studentClubList = new List<StudentClubs>() {
                new StudentClubs() {StudentID=1, ClubName="Photography" },
                new StudentClubs() {StudentID=1, ClubName="Game" },
                new StudentClubs() {StudentID=2, ClubName="Game" },
                new StudentClubs() {StudentID=5, ClubName="Photography" },
                new StudentClubs() {StudentID=6, ClubName="Game" },
                new StudentClubs() {StudentID=7, ClubName="Photography" },
                new StudentClubs() {StudentID=3, ClubName="PTK" },
            };

            var queryA = studentGPAList.GroupBy(g => g.GPA);

            Console.WriteLine("Group by GPA and display the student's IDs");
            foreach (var group in queryA)
            {
                Console.WriteLine("GPA Group: " + group.Key);
                foreach (var student in group)
                {
                    Console.WriteLine("Student ID: " + student.StudentID);
                }
                Console.WriteLine();
            }

            var queryB = studentClubList.OrderBy(c => c.ClubName)
                                        .GroupBy(c => c.ClubName);

            Console.WriteLine("Sort by Club, then group by Club and display the student's IDs");
            foreach (var group in queryB)
            {
                Console.WriteLine("Club: " + group.Key);
                foreach (var student in group)
                {
                    Console.WriteLine("Student ID: " + student.StudentID);
                }
                Console.WriteLine();
            }

            int queryC = studentGPAList.Count(g => g.GPA >= 2.5 && g.GPA <= 4.0);

            Console.WriteLine("Count the number of students with a GPA between 2.5 and 4.0");
            Console.WriteLine(queryC);
            Console.WriteLine();

            double queryD = studentList.Average(s => s.Tuition);

            Console.WriteLine("Average all student's tuition");
            Console.WriteLine(queryD.ToString("C"));
            Console.WriteLine();

            double highestTuition = studentList.Max(s => s.Tuition);

            Console.WriteLine("Find the student paying the most tuition");
            foreach (var student in studentList)
            {
                if (student.Tuition == highestTuition)
                {
                    Console.WriteLine($"Name: {student.StudentName}");
                    Console.WriteLine($"Major: {student.Major}");
                    Console.WriteLine($"Tuition: {student.Tuition:C}");
                    Console.WriteLine();
                }
            }

            var queryF = studentList.Join(studentGPAList,
                                          s => s.StudentID,
                                          g => g.StudentID,
                                          (s, g) => new
                                          {
                                              s.StudentName,
                                              s.Major,
                                              g.GPA
                                          });

            Console.WriteLine("Join the student list and student GPA list on student ID");
            foreach (var student in queryF)
            {
                Console.WriteLine($"Name: {student.StudentName}");
                Console.WriteLine($"Major: {student.Major}");
                Console.WriteLine($"GPA: {student.GPA}");
                Console.WriteLine();
            }

            var queryG = studentList.Join(studentClubList,
                                          s => s.StudentID,
                                          c => c.StudentID,
                                          (s, c) => new
                                          {
                                              s.StudentName,
                                              c.ClubName
                                          })
                                    .Where(x => x.ClubName == "Game");

            Console.WriteLine("Names of students in the Game club");
            foreach (var student in queryG)
            {
                Console.WriteLine(student.StudentName);
            }
            Console.WriteLine();
        }
    }
}