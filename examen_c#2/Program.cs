namespace examen_c_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var repo = new Data.DataRepository();

            Console.WriteLine("=== Вікторина ===");

            User? current = null;
            while (current == null)
            {
                Console.WriteLine("1) Увійти\t2) Зареєструватись\t0) Вихід");
                Console.Write("Вибір: ");
                var k = Console.ReadLine();
                if (k == "1") current = Auth.Login(repo);
                else if (k == "2") Auth.Register(repo);
                else if (k == "0") return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"Вітаємо, {current.Login}!");
                Console.WriteLine("1) Старт нової вікторини\n2) Переглянути минулі результати\n3) Топ-20 по вікторині\n4) Налаштування\n0) Вихід");
                Console.Write("Вибір: ");
                var choice = Console.ReadLine();
                if (choice == "1") QuizRunner.StartQuiz(repo, current);
                else if (choice == "2") ResultsViewer.ShowUserHistory(repo, current);
                else if (choice == "3") ResultsViewer.ShowTop20(repo);
                else if (choice == "4") SettingsMenu.Handle(repo, current);
                else if (choice == "0") break;
            }

            Console.WriteLine("Дякуємо за гру!");
        }
    }
}
