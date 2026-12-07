using System;
using System.Collections.Generic;
using System.Text;

namespace quiz
{
    internal class QuizResult
    {
        public string Username { get; set; }
        public int QuizId { get; set; }
        public string QuizName { get; set; }
        public int CorrectAnswers { get; set; }
        public DateTime Date { get; set; }
        public QuizResult()
        {

        }
        public QuizResult(string username, int quizId, string quizName, int correctAnswers, DateTime date)
        {
            Username = username;
            QuizId = quizId;
            QuizName = quizName;
            CorrectAnswers = correctAnswers;
            Date = date;
        }
    }
}
