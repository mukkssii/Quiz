using System.Text.Json;

namespace quiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserManager userManager = new UserManager();
            QuizManager quizManager = new QuizManager();

            while (true)
            {
                Console.WriteLine("\n=== Qiiz ===");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Quiz Editor");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    User user = userManager.Login();

                    if (user != null)
                    {
                        UserMenu(user, userManager, quizManager);
                    }
                }
                else if (choice == "2")
                {
                    userManager.Register();
                }
                else if (choice == "3")
                {
                    QuizEditor.Login(quizManager.GetQuizzes() );
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }

        static void UserMenu(User user, UserManager userManager,
            QuizManager quizManager)
        {
            while (true)
            {
                Console.WriteLine("\n===== User Menu =====");
                Console.WriteLine("1. Start New Quiz");
                Console.WriteLine("2. My Results");
                Console.WriteLine("3. Top 20");
                Console.WriteLine("4. Settings");
                Console.WriteLine("0. Log Out");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    quizManager.StartQuiz(user);
                }
                else if (choice == "2")
                {
                    quizManager.ShowHistory(user);
                }
                else if (choice == "3")
                {
                    quizManager.ShowTop20();
                }
                else if (choice == "4")
                {
                    userManager.Settings(user);
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}
