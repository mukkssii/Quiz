using System;
using System.Collections.Generic;
using System.Text;

namespace quiz
{
    internal class Question
    {
        public string Text { get; set; }
        public List<string> Answers { get; set; }
        public List<int> CorrectAnswers { get; set; }
        public Question()
        {
            Answers = new List<string>();
            CorrectAnswers = new List<int>();
        }
        public Question(string text, List<string> answers, List<int> correctAnswers)
        {
            Text = text;
            Answers = answers;
            CorrectAnswers = correctAnswers;
        }
    }
}
