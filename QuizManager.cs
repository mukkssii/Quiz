using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace quiz
{
    internal class QuizManager
    {
        private List<Quiz> _quizzes;
        private List<QuizResult> _results;

        private string _quizzesFile = "quizzes.json";
        private string _resultsFile = "results.json";

        public QuizManager()
        {
            _quizzes = new List<Quiz>();
            _results = new List<QuizResult>();
            if (File.Exists(_quizzesFile))
            {
                _quizzes = JsonSerializer.Deserialize<List<Quiz>>(
                    File.ReadAllText(_quizzesFile)) ?? new List<Quiz>();
            }
            if (File.Exists(_resultsFile))
            {
                _results = JsonSerializer.Deserialize<List<QuizResult>>(
                    File.ReadAllText(_resultsFile)) ?? new List<QuizResult>();
            }
        }

        public List<Quiz> GetQuizzes()
        {
            return _quizzes;
        }

        public void SaveQuizzes()
        {
            File.WriteAllText(_quizzesFile, JsonSerializer.Serialize(_quizzes));
        }

        void SaveResults()
        {
            File.WriteAllText(_resultsFile, JsonSerializer.Serialize(_results));
        }

        public void StartQuiz(User user)
        {
            if (_quizzes.Count == 0)
            {
                Console.WriteLine("No quizzes found");
                return;
            }

            Console.WriteLine("\n===== Quizzes =====");
            for (int i = 0; i < _quizzes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_quizzes[i].Name}");
            }
            Console.WriteLine($"{_quizzes.Count + 1}. Mixed Quiz");
            Console.Write("Choose: ");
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
            Quiz selectedQuiz; 
            if (choice == _quizzes.Count + 1)
            {
                List<Question> mixedQuestions = _quizzes.SelectMany(q => q.Questions).OrderBy(q => Guid.NewGuid()).Take(12).ToList();
                // changed from 20 to 12 for convenience
                if (mixedQuestions.Count < 12)
                {
                    Console.WriteLine("Not enough question for a quiz");
                    return;
                }
                selectedQuiz = new Quiz(0, "Mixed Quiz");
                selectedQuiz.Questions = mixedQuestions;
            }
            else if (choice >= 1 && choice <= _quizzes.Count)
            {
                Quiz originalQuiz = _quizzes[choice - 1];
                if (originalQuiz.Questions.Count < 12)
                {
                    Console.WriteLine("Less than 12 questions!");
                    return;
                }
                selectedQuiz = new Quiz(originalQuiz.Id, originalQuiz.Name);
                selectedQuiz.Questions = originalQuiz.Questions.OrderBy(q => Guid.NewGuid()).Take(12).ToList();
            }
            else
            {
                Console.WriteLine("Invalid input!"); 
                return;
            }

            int correctAnswers = 0;

            for (int i = 0; i < 12; i++)
            {
                Question question = selectedQuiz.Questions[i];
                Console.WriteLine($"\nQuestion {i + 1}/12:");
                Console.WriteLine(question.Text);
                for (int j = 0; j < question.Answers.Count; j++)
                {
                    Console.WriteLine($"{j + 1}. {question.Answers[j]}");
                }
                Console.WriteLine("Enter correct answers' nhumbers with a space in between (if needed):");
                Console.Write("Answer: ");
                string input = Console.ReadLine();
                List<int> userAnswers = new List<int>();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    foreach (string value in input.Split(' '))
                    {
                        try
                        {
                            int answer = int.Parse(value);
                            if (answer >= 1 && answer <= question.Answers.Count)
                            {
                                userAnswers.Add(answer - 1);
                            }
                        }
                        catch
                        {
                        }
                    }
                }
                userAnswers = userAnswers.Distinct().ToList();
                if (userAnswers.Count == question.CorrectAnswers.Count && userAnswers.All(a => question.CorrectAnswers.Contains(a)))
                {
                    correctAnswers++;
                }
            }
            Console.WriteLine("\n===== Results =====");
            Console.WriteLine($"Correct Answers: {correctAnswers}/12");
            QuizResult result = new QuizResult(user.Username, selectedQuiz.Id, selectedQuiz.Name, correctAnswers, DateTime.Now);
            _results.Add(result);
            SaveResults();
            List<QuizResult> ranking = _results.Where(r => r.QuizId == selectedQuiz.Id).OrderByDescending(r => r.CorrectAnswers).ThenBy(r => r.Date).ToList();
            int position = ranking.FindIndex(r => r.Username == user.Username && r.Date == result.Date) + 1;
            Console.WriteLine($"Your position in the ranking: {position}");
        }

        public void ShowHistory(User user)
        {
            Console.WriteLine("\n===== My Results =====");
            List<QuizResult> userResults = _results.Where(r => r.Username == user.Username).OrderByDescending(r => r.Date).ToList();
            if (userResults.Count == 0)
            {
                Console.WriteLine("No results yet");
                return;
            }
            foreach (QuizResult result in userResults)
            {
                Console.WriteLine($"{result.QuizName} | {result.CorrectAnswers}/12 | {result.Date}");
            }
        }

        public void ShowTop20()
        {
            Console.WriteLine("\n=== Choose Qiuz ===");
            for (int i = 0; i < _quizzes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_quizzes[i].Name}");
            }
            Console.WriteLine($"{_quizzes.Count + 1}. Mixed Quiz");
            Console.Write("Choose: ");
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
            int quizId;
            string quizName;
            if (choice >= 1 && choice <= _quizzes.Count)
            {
                quizId = _quizzes[choice - 1].Id;
                quizName = _quizzes[choice - 1].Name;
            }
            else if (choice == _quizzes.Count + 1)
            {
                quizId = 0;
                quizName = "Mixed Quiz";
            }
            else
            {
                Console.WriteLine("Invalid choice");
                return;
            }
            List<QuizResult> ranking = _results.Where(r => r.QuizId == quizId).OrderByDescending(r => r.CorrectAnswers).ThenBy(r => r.Date).Take(20).ToList();
            Console.WriteLine($"\n=== Top 20: {quizName} ===");
            if (ranking.Count == 0)
            {
                Console.WriteLine("No results yet");
                return;
            }
            for (int i = 0; i < ranking.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {ranking[i].Username} - {ranking[i].CorrectAnswers}/12");
            }
        }
    }
}
