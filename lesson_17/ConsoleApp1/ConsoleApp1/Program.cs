using System.Text.Json;
using System.Linq;

namespace ConsoleApp1
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Student(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public override string ToString()
        {
            return $"Id: {Id} Name: {Name}";
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(1, "Alex"),
                new Student(2, "Tom"),
                new Student(3, "Bob")
            };
            string json_users = JsonSerializer.Serialize(students);
            //Console.WriteLine(json_users);
            //var students_from_json = JsonSerializer.Deserialize<List<Student>>(json_users);

            //foreach(var s in students_from_json)
            //{
            //    Console.WriteLine(s);
            //}

            string path = Path.Combine(Directory.GetCurrentDirectory(), "users.json");
            File.WriteAllText(path, json_users);

            try
            {
                string read = File.ReadAllText(path);
                Console.WriteLine(read);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            UpdateStudentInFile(path, 2, "-----");
            DeleteStudentFromFile(path, 3);
        }

        static void UpdateStudentInFile(string path, int id, string NewName)
        {
            try
            {
                string json_format = File.ReadAllText(path);

                List<Student>? students = JsonSerializer.Deserialize<List<Student>>(json_format);

                if (students == null) { Console.WriteLine("list is empty"); return; }

                Student? student = students.FirstOrDefault(s => s.Id == id);

                if (student == null) { Console.WriteLine("Student not found"); return; }

                student.Name = NewName;
                string update = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true});
                File.WriteAllText(path, update);

                Console.WriteLine("updated");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void DeleteStudentFromFile(string path, int id)
        {
            try
            {
                string json_format = File.ReadAllText(path);

                List<Student>? students = JsonSerializer.Deserialize<List<Student>>(json_format);

                if (students == null) { Console.WriteLine("list is empty"); return; }

                Student? student = students.FirstOrDefault(s => s.Id == id);

                if (student == null) { Console.WriteLine("Student not found"); return; }

                students.Remove(student);
                string update = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, update);

                Console.WriteLine("updated");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
