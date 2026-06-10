using System;
using System.Collections.Generic;
using System.Linq;
using examen_c_2.Data;

namespace examen_c_2
{
    static class Auth
    {
        public static void Register(DataRepository repo)
        {
            Console.Write("Логін: ");
            var login = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(login)) { Console.WriteLine("Невірний логін"); return; }
            if (repo.Users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            { Console.WriteLine("Такий логін вже існує"); return; }
            Console.Write("Пароль: ");
            var pwd = Console.ReadLine() ?? "";
            Console.Write("Дата народження (yyyy-mm-dd): ");
            var dobS = Console.ReadLine();
            if (!DateTime.TryParse(dobS, out var dob)) { Console.WriteLine("Невірна дата"); return; }

            var u = new User { Login = login, Password = pwd, DateOfBirth = dob };
            repo.AddUser(u);
            Console.WriteLine("Реєстрацію завершено.");
        }

        public static User? Login(DataRepository repo)
        {
            Console.Write("Логін: ");
            var login = Console.ReadLine()?.Trim();
            Console.Write("Пароль: ");
            var pwd = Console.ReadLine() ?? "";
            var user = repo.Users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) && u.Password == pwd);
            if (user == null) Console.WriteLine("Невірні дані");
            return user;
        }
    }

    static class QuizRunner
    {
        public static void StartQuiz(DataRepository repo, User user)
        {
            Console.WriteLine("Оберіть розділ:");
            for (int i = 0; i < repo.Quizzes.Count; i++) Console.WriteLine($"{i+1}) {repo.Quizzes[i].Title}");
            Console.WriteLine($"{repo.Quizzes.Count+1}) Змішана вікторина");
            Console.Write("Вибір: ");
            if (!int.TryParse(Console.ReadLine(), out var sel)) return;
            List<Question> questions = new List<Question>();
            string quizId = "mixed";
            string quizTitle = "Змішана";
            var rnd = new Random();
            if (sel >= 1 && sel <= repo.Quizzes.Count)
            {
                var qz = repo.Quizzes[sel - 1];
                quizId = qz.Id; quizTitle = qz.Title;
                questions = qz.Questions.OrderBy(_ => rnd.Next()).Take(20).ToList();
            }
            else
            {
                var pool = repo.Quizzes.SelectMany(q => q.Questions).ToList();
                questions = pool.OrderBy(_ => rnd.Next()).Take(20).ToList();
            }

            int correct = 0;
            int qnum = 0;
            foreach (var q in questions)
            {
                qnum++;
                Console.WriteLine();
                Console.WriteLine($"{qnum}. {q.Text}");
                var answers = q.Answers.OrderBy(_ => rnd.Next()).ToList();
                for (int i = 0; i < answers.Count; i++) Console.WriteLine($"  {IndexToLetter(i)}) {answers[i].Text}");
                var correctCount = answers.Count(a => a.IsCorrect);
                if (correctCount > 1) Console.WriteLine($"(Вкажіть {correctCount} варіанти через кому)");
                Console.Write("Ваша відповідь: ");
                var line = Console.ReadLine() ?? "";
                var parts = line.Split(new[] {',',' '}, StringSplitOptions.RemoveEmptyEntries);
                var chosen = new HashSet<int>();
                foreach (var p in parts)
                {
                    var c = p.Trim().ToUpper();
                    if (c.Length==1 && c[0]>='A' && c[0]<('A'+answers.Count)) chosen.Add(c[0]-'A');
                }
                var correctSet = new HashSet<int>(answers.Select((ans, idx) => new { ans, idx }).Where(x => x.ans.IsCorrect).Select(x => x.idx));
                if (chosen.SetEquals(correctSet)) correct++;
            }

            Console.WriteLine($"\nКількість правильних відповідей: {correct} з {questions.Count}");
            var result = new Result { UserLogin = user.Login, QuizId = quizId, QuizTitle = quizTitle, Date = DateTime.Now, Score = correct, QuestionsCount = questions.Count };
            repo.AddResult(result);

            var scores = repo.Results.Where(r => r.QuizId == quizId).OrderByDescending(r=>r.Score).ThenBy(r=>r.Date).ToList();
            var position = scores.FindIndex(r => r==result) + 1;
            Console.WriteLine($"Ваше місце у таблиці: {position} / {scores.Count}");
        }

        private static char IndexToLetter(int i) => (char)('A' + i);
    }

    static class ResultsViewer
    {
        public static void ShowUserHistory(DataRepository repo, User user)
        {
            var hs = repo.Results.Where(r => r.UserLogin == user.Login).OrderByDescending(r => r.Date).ToList();
            if (!hs.Any()) { Console.WriteLine("Результатів немає"); return; }
            foreach (var r in hs) Console.WriteLine($"{r.Date:yyyy-MM-dd HH:mm} - {r.QuizTitle} - {r.Score}/{r.QuestionsCount}");
        }

        public static void ShowTop20(DataRepository repo)
        {
            Console.WriteLine("Оберіть вікторину для перегляду Топ-20:");
            for (int i = 0; i < repo.Quizzes.Count; i++) Console.WriteLine($"{i+1}) {repo.Quizzes[i].Title}");
            Console.Write("Вибір: ");
            if (!int.TryParse(Console.ReadLine(), out var sel)) return;
            if (sel < 1 || sel > repo.Quizzes.Count) return;
            var q = repo.Quizzes[sel - 1];
            var top = repo.Results.Where(r => r.QuizId == q.Id).OrderByDescending(r => r.Score).ThenBy(r => r.Date).Take(20).ToList();
            if (!top.Any()) { Console.WriteLine("Поки що немає результатів"); return; }
            int pos = 0;
            foreach (var r in top)
            {
                pos++;
                Console.WriteLine($"{pos}. {r.UserLogin} - {r.Score}/{r.QuestionsCount} - {r.Date:yyyy-MM-dd}");
            }
        }
    }

    static class SettingsMenu
    {
        public static void Handle(DataRepository repo, User user)
        {
            Console.WriteLine("1) Змінити пароль\n2) Змінити дату народження\n0) Назад");
            Console.Write("Вибір: ");
            var c = Console.ReadLine();
            if (c == "1")
            {
                Console.Write("Новий пароль: ");
                var np = Console.ReadLine() ?? "";
                user.Password = np;
                repo.UpdateUser(user);
                Console.WriteLine("Пароль змінено.");
            }
            else if (c == "2")
            {
                Console.Write("Нова дата (yyyy-mm-dd): ");
                var s = Console.ReadLine();
                if (DateTime.TryParse(s, out var d)) { user.DateOfBirth = d; repo.UpdateUser(user); Console.WriteLine("Дата оновлена."); }
                else Console.WriteLine("Невірна дата");
            }
        }
    }
}
