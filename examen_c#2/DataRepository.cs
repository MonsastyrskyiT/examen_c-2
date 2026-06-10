using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace examen_c_2.Data
{
    using static System.Environment;
    using examen_c_2;

    public class DataRepository
    {
        private readonly string dataDir;
        private readonly string usersFile;
        private readonly string quizzesFile;
        private readonly string resultsFile;

        public List<User> Users { get; private set; } = new List<User>();
        public List<Quiz> Quizzes { get; private set; } = new List<Quiz>();
        public List<Result> Results { get; private set; } = new List<Result>();

        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        public DataRepository()
        {
            dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
            Directory.CreateDirectory(dataDir);
            usersFile = Path.Combine(dataDir, "users.json");
            quizzesFile = Path.Combine(dataDir, "quizzes.json");
            resultsFile = Path.Combine(dataDir, "results.json");

            LoadAll();
        }

        private void LoadAll()
        {
            Users = ReadFile<List<User>>(usersFile) ?? new List<User>();
            Quizzes = ReadFile<List<Quiz>>(quizzesFile) ?? CreateAndSaveSampleQuizzes();
            Results = ReadFile<List<Result>>(resultsFile) ?? new List<Result>();
            SaveUsers();
            SaveQuizzes();
            SaveResults();
        }

        private T? ReadFile<T>(string path)
        {
            if (!File.Exists(path)) return default;
            try
            {
                var s = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T>(s);
            }
            catch { return default; }
        }

        private void WriteFile<T>(string path, T data)
        {
            var s = JsonSerializer.Serialize(data, jsonOptions);
            File.WriteAllText(path, s);
        }

        public void SaveUsers() => WriteFile(usersFile, Users);
        public void SaveQuizzes() => WriteFile(quizzesFile, Quizzes);
        public void SaveResults() => WriteFile(resultsFile, Results);

        public void AddUser(User u)
        {
            Users.Add(u);
            SaveUsers();
        }

        public void UpdateUser(User u)
        {
            var idx = Users.FindIndex(x => x.Login == u.Login);
            if (idx >= 0) Users[idx] = u;
            SaveUsers();
        }

        public void AddResult(Result r)
        {
            Results.Add(r);
            SaveResults();
        }

        private List<Quiz> CreateAndSaveSampleQuizzes()
        {
            var rnd = new Random();
            var categories = new[] { "Історія", "Географія", "Біологія" };
            var quizzes = new List<Quiz>();
            foreach (var cat in categories)
            {
                var qz = new Quiz { Id = Guid.NewGuid().ToString(), Title = cat };
                for (int i = 1; i <= 20; i++)
                {
                    var q = new Question { Text = $"{cat}: Питання {i}?" };
                    var correctCount = (i % 5 == 0) ? 2 : 1; 
                    for (int a = 1; a <= 4; a++)
                    {
                        var ans = new Answer { Text = $"Варіант {a}", IsCorrect = false };
                        q.Answers.Add(ans);
                    }
                    
                    var indices = Enumerable.Range(0, 4).OrderBy(_ => rnd.Next()).Take(correctCount).ToList();
                    foreach (var idx in indices) q.Answers[idx].IsCorrect = true;
                    qz.Questions.Add(q);
                }
                quizzes.Add(qz);
            }

            WriteFile(quizzesFile, quizzes);
            return quizzes;
        }
    }
}
