using System;
using System.Collections.Generic;
using System.IO;
using Mini_Student_Management_System.Models;

namespace Mini_Student_Management_System.Helpers
{
    public static class TxtFileHelper
    {
        // ============================
        // USER ƏMƏLİYYATLARI
        // ============================

        public static List<User> ReadUsers(string path)
        {
            var users = new List<User>();

            if (!File.Exists(path))
                return users;

            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 3)
                {
                    users.Add(new User
                    {
                        Username = parts[0],
                        Password = parts[1],
                        Email = parts[2]
                    });
                }
            }

            return users;
        }

        public static void AddUser(string path, User user)
        {
            string line = $"{user.Username}|{user.Password}|{user.Email}";
            File.AppendAllText(path, line + Environment.NewLine);
        }


        // ============================
        // STUDENT ƏMƏLİYYATLARI
        // ============================

        public static List<Student> ReadStudents(string path)
        {
            var students = new List<Student>();

            if (!File.Exists(path))
                return students;

            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 3)
                {
                    students.Add(new Student
                    {
                        Name = parts[0],
                        Surname = parts[1],
                        Number = parts[2]
                    });
                }
            }

            return students;
        }

        public static void AddStudent(string path, Student student)
        {
            string line = $"{student.Name}|{student.Surname}|{student.Number}";
            File.AppendAllText(path, line + Environment.NewLine);
        }
        public static void WriteStudents(string path, List<Student> students)
        {
            var lines = new List<string>();

            foreach (var s in students)
                lines.Add($"{s.Name}|{s.Surname}|{s.Number}");

            File.WriteAllLines(path, lines);
        }
    }
}