using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Dictionaries
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate { get; set; }
    }
    public class Question
    {
        public string Text { get; set; }
        public List<string> options {  get; set; }
        public List<int> CorrectAnswers { get; set; }
    }
    public class Quiz
    {
        public string Name { get; set; }
        public List<Question> Questions { get; set; }
    }
    public class Result
    {
        public string LoginUser {  get; set; }
        public string QuizName {  get; set; }
        public int Score {  get; set; }
    }

    public class Program2
    {
        static List<User> users = new List<User>();
        static List<Result> results = new List<Result>();
        static List<Quiz> quizzes = new List<Quiz>();

        static User currentUser = null;

        static void Main(string[] args)
        {
            LoadData();
            SortQuiz();

            while (true)
            {
                Console.WriteLine("\n1 - Login");
                Console.WriteLine("2 - Register");
                Console.WriteLine("3 - Exit");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1) Login();
                else if (choice == 2) Register();
                else return;
            }
        }

        static void Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            var user = users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if(user == null)
            {
                Console.WriteLine("Wrong login or password");
                return;
            }
            currentUser = user;
            UserMenu();
        }

        static void Register()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            if(users.Any(u => u.Login == login))
            {
                Console.WriteLine("Login already exists!");
                return;
            }

            Console.Write("Password: ");
            string password = Console.ReadLine();

            Console.Write("Birthdate (YYYY-MM-DD): ");
            DateTime birthdate = DateTime.Parse(Console.ReadLine());

            users.Add(new User { Login = login, Password = password, BirthDate = birthdate });
            SaveData();

            Console.WriteLine("Registered successfully");
        }

        static void UserMenu()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Start quiz");
                Console.WriteLine("2 - My results");
                Console.WriteLine("3 - Top 20");
                Console.WriteLine("4 - Settings");
                Console.WriteLine("5 - Logout");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1) StartQuiz();
                else if (choice == 2) ShowResults();
                else if (choice == 3) ShowLeaderboard();
                else if (choice == 4) Settings();
                else return;
            }
        }

        static void StartQuiz()
        {
            Console.WriteLine("Choose quiz:");
            for (int i = 0; i < quizzes.Count; i++)
                Console.WriteLine($"{i} - {quizzes[i].Name}");

            int index = int.Parse(Console.ReadLine());
            var quiz = quizzes[index];

            int score = 0;

            foreach(var q in quiz.Questions)
            {
                Console.WriteLine("\n" + q.Text);

                for (int i = 0; i < q.options.Count; i++)
                    Console.WriteLine($"{i} - {q.options[i]}");

                Console.Write("Answer: ");
                var input = Console.ReadLine();
                var answers = input.Split(',').Select(int.Parse).ToList();

                if (answers.Count == q.CorrectAnswers.Count &&
                    !q.CorrectAnswers.Except(answers).Any())
                {
                    score++;
                }
            }

            Console.WriteLine($"Score: {score}/20");

            results.Add(new Result
            {
                LoginUser = currentUser.Login,
                QuizName = quiz.Name,
                Score = score,
            });
            SaveData();
        }

        static void ShowResults()
        {
            var res = results.Where(r => r.LoginUser == currentUser.Login);

            foreach(var r in res)
            {
                Console.WriteLine($"{r.QuizName} - {r.Score}");
            }
        }

        static void ShowLeaderboard()
        {
            Console.WriteLine("Quiz name:");
            string name = Console.ReadLine();

            var top = results.Where(r => r.QuizName == name).OrderByDescending(r => r.Score).Take(20);
            foreach(var r in top)
            {
                Console.WriteLine($"{r.LoginUser} - {r.Score}");
            }
        }

        static void Settings()
        {
            Console.WriteLine("1 - Change password");
            Console.WriteLine("2 - Change birthdate");

            int choice = int.Parse(Console.ReadLine());

            if(choice == 1)
            {
                Console.Write("New password: ");
                currentUser.Password = Console.ReadLine();
            }
            else if (choice == 2)
            {
                Console.Write("New birthdate: ");
                currentUser.BirthDate = DateTime.Parse(Console.ReadLine());
            }
            SaveData();
        }

        static void SaveData()
        {
            File.WriteAllText("users.json", JsonSerializer.Serialize(users));
            File.WriteAllText("results.json", JsonSerializer.Serialize(results));
        }

        static void LoadData()
        {
            if (File.Exists("users.json"))
            {
                users = JsonSerializer.Deserialize<List<User>>(File.ReadAllText("users.json"));
            }

            if (File.Exists("results.json"))
            {
                results = JsonSerializer.Deserialize<List<Result>>(File.ReadAllText("results.json"));
            }
        }

        static void SortQuiz()
        {
            if(quizzes.Count > 0) { return; }

            Quiz quiz = new Quiz
            {
                Name = "",
                Questions = new List<Question>()
            };

            for(int i = 1; i <= 20; i++)
            {
                quiz.Questions.Add(new Question
                {
                    Text = $"Question {i}",
                    options = new List<string> { "", "", "", "" },
                    CorrectAnswers = new List<int> { 1 }
                });
            }
            quizzes.Add(quiz);
        }
    }
}
