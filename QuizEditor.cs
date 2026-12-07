using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace quiz
{
    internal class QuizEditor
    {
        public static void Login(List<Quiz> quizzes)
        {
            Console.WriteLine("\n=== Editor ===");
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            if (username != "admin" || password != "admin123")
            {
                Console.WriteLine("Wrong username or password");
                return;
            }
            Console.WriteLine("Log in successfull");
            EditorMenu(quizzes);
        }
        static void SaveQuizzes(List<Quiz> quizzes)
        {
            File.WriteAllText("quizzes.json", JsonSerializer.Serialize(quizzes));
        }

        static void EditorMenu(List<Quiz> quizzes)
        {
            while (true)
            {
                Console.WriteLine("\n=== Quiz Editor ===");
                Console.WriteLine("1. Create a Quiz");
                Console.WriteLine("2. Edit a Quiz");
                Console.WriteLine("3. Add a Question");
                Console.WriteLine("4. Edit a Question");
                Console.WriteLine("5. Delete a Question");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    CreateQuiz(quizzes);
                }
                else if (choice == "2")
                {
                    EditQuiz(quizzes);
                }
                else if (choice == "3")
                { 
                    AddQuestion(quizzes);
                }
                else if (choice == "4")
                {
                    EditQuestion(quizzes);
                }
                else if (choice == "5")
                {
                    DeleteQuestion(quizzes);
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }

        static void ShowQuizzes(List<Quiz> quizzes)
        {
            if (quizzes.Count == 0)
            {
                Console.WriteLine("No quizzes yet");
                return;
            }

            for (int i = 0; i < quizzes.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {quizzes[i].Name} ({quizzes[i].Questions.Count} Questions)");
            }
        }


        static Quiz SelectQuiz(List<Quiz> quizzes)
        {
            ShowQuizzes(quizzes);
            if (quizzes.Count == 0)
            {
                return null;
            }
            Console.Write("Choose a quiz: ");
            int choice;
            try
            {
                choice = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Invalid input");
                return null;
            }
            if (choice < 1 || choice > quizzes.Count)
            {
                return null;
            }
            return quizzes[choice - 1];
        }

        static void CreateQuiz(List<Quiz> quizzes)
        {
            Console.Write("\nQuiz Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty");
                return;
            }
            int id = 1;
            for (int i = 0; i < quizzes.Count; i++)
            {
                if (quizzes[i].Id >= id)
                {
                    id = quizzes[i].Id + 1;
                }
            }
            quizzes.Add(new Quiz(id, name));
            SaveQuizzes(quizzes);
            Console.WriteLine("Quiz Created!");
        }

        static void EditQuiz(List<Quiz> quizzes)
        {
            Quiz quiz = SelectQuiz(quizzes);
            if (quiz == null)
            {
                Console.WriteLine("Could not find the Quiz");
                return;
            }
            Console.Write("New name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty");
                return;
            }
            quiz.Name = name;
            SaveQuizzes(quizzes);
            Console.WriteLine("Name changed");
        }

        static Question CreateQuestion()
        {
            Console.Write("\nQuestion: ");
            string text = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Question cannot be empty");
                return null;
            }

            List<string> answers = new List<string>();
            Console.WriteLine("Enter answer(s)");
            Console.WriteLine("To end, enter an empty line");
            while (true)
            {
                Console.Write($"Answer {answers.Count + 1}: ");
                string answer = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(answer))
                {
                    if (answers.Count >= 1)
                    {
                        break;
                    }
                    Console.WriteLine("At least one answer required");
                    continue;
                }
                answers.Add(answer);
            } 

            Console.WriteLine("\nEnter right answers' numbers (with space in between)");
            Console.Write("Correct answers: ");

            string input = Console.ReadLine();

            List<int> correctAnswers = new List<int>();

            if (!string.IsNullOrWhiteSpace(input))
            {
                foreach (string value in input.Split(' '))
                {
                    try
                    {
                        int answer = int.Parse(value);
                        if (answer >= 1 && answer <= answers.Count)
                        {
                            correctAnswers.Add(answer - 1);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            correctAnswers = correctAnswers.Distinct().ToList();
            if (correctAnswers.Count == 0)
            {
                Console.WriteLine("Need to enter the right answer");
                return null;
            }

            return new Question(text, answers, correctAnswers);
        }

        static void AddQuestion(List<Quiz> quizzes)
        {
            Quiz quiz = SelectQuiz(quizzes);
            if (quiz == null)
            {
                Console.WriteLine("Quiz not found");
                return;
            }
            Question question = CreateQuestion();

            if (question == null)
            {
                return;
            }

            quiz.Questions.Add(question);

            SaveQuizzes(quizzes);

            Console.WriteLine("Question added");
        }

        static void EditQuestion(List<Quiz> quizzes)
        {
            Quiz quiz = SelectQuiz(quizzes);
            if (quiz == null)
            {
                Console.WriteLine("Quiz not found");
                return;
            }
            if (quiz.Questions.Count == 0)
            {
                Console.WriteLine("The Quiz has no questions");
                return;
            }

            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
            }

            Console.Write("Choose the question: ");

            int choice;
            try
            {
                choice = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Invalid input");
                return;
            }
            if (choice < 1 || choice > quiz.Questions.Count)
            {
                Console.WriteLine("Wrong choice");
                return;
            }

            Question newQuestion = CreateQuestion();

            if (newQuestion == null)
            {
                return;
            }

            quiz.Questions[choice - 1] = newQuestion;

            SaveQuizzes(quizzes);

            Console.WriteLine("Question edited");
        }

        static void DeleteQuestion(List<Quiz> quizzes)
        {
            Quiz quiz = SelectQuiz(quizzes);
            if (quiz == null)
            {
                Console.WriteLine("Quiz not found");
                return;
            }
            if (quiz.Questions.Count == 0)
            {
                Console.WriteLine("The Quiz has no questions");
                return;
            }

            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
            }

            Console.Write("Choose the question to delete: ");

            int choice;
            try
            {
                choice = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Invalid input");
                return;
            }
            if (choice < 1 || choice > quiz.Questions.Count)
            {
                Console.WriteLine("Wrong choice");
                return;
            }
            quiz.Questions.RemoveAt(choice - 1);
            SaveQuizzes(quizzes);
            Console.WriteLine("Question deleted");
        }
    }
}
