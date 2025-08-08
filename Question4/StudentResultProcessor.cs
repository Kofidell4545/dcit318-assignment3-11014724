// DCIT 318 Assignment 3 - Question 4
// Grading System with File I/O and Exception Handling

using System;
using System.Collections.Generic;
using System.IO;

namespace Question4
{
    // a. Student class
    public class Student
    {
        public int Id;
        public string FullName;
        public int Score;
        public Student(int id, string fullName, int score)
        {
            Id = id; FullName = fullName; Score = score;
        }
        public string GetGrade()
        {
            if (Score >= 80) return "A";
            if (Score >= 70) return "B";
            if (Score >= 60) return "C";
            if (Score >= 50) return "D";
            return "F";
        }
        public override string ToString() => $"{FullName} (ID: {Id}): Score = {Score}, Grade = {GetGrade()}";
    }

    // b. Custom exceptions
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string msg) : base(msg) { }
    }
    public class MissingFieldException : Exception
    {
        public MissingFieldException(string msg) : base(msg) { }
    }

    // d. StudentResultProcessor
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();
            using var reader = new StreamReader(inputFilePath);
            string? line;
            int lineNum = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNum++;
                var parts = line.Split(',');
                if (parts.Length != 3)
                    throw new MissingFieldException($"Line {lineNum}: Missing fields.");
                if (!int.TryParse(parts[0].Trim(), out int id))
                    throw new InvalidScoreFormatException($"Line {lineNum}: Invalid ID format.");
                var name = parts[1].Trim();
                if (!int.TryParse(parts[2].Trim(), out int score))
                    throw new InvalidScoreFormatException($"Line {lineNum}: Invalid score format.");
                students.Add(new Student(id, name, score));
            }
            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using var writer = new StreamWriter(outputFilePath);
            foreach (var s in students)
                writer.WriteLine(s);
        }
    }

    public class Program
    {
        public static void Main()
        {
            try
            {
                var processor = new StudentResultProcessor();
                string input = "students.txt";
                string output = "report.txt";
                var students = processor.ReadStudentsFromFile(input);
                processor.WriteReportToFile(students, output);
                Console.WriteLine($"Report written to {output}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing field: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
