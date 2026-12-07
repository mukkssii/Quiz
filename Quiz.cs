using System;
using System.Collections.Generic;
using System.Text;

namespace quiz
{
    internal class Quiz
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Question> Questions { get; set; }
        public Quiz()
        {
            Questions = new List<Question>();
        }
        public Quiz(int id, string name)
        {
            Id = id;
            Name = name;
            Questions = new List<Question>();
        }
    }
}
