using System;
using System.Collections.Generic;

namespace examen_c_2
{
    public class User
    {
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
    }

    public class Quiz
    {
        public string Id { get; set; } = null!;
        public string Title { get; set; } = null!;
        public List<Question> Questions { get; set; } = new List<Question>();
    }

    public class Question
    {
        public string Text { get; set; } = null!;
        public List<Answer> Answers { get; set; } = new List<Answer>();
    }

    public class Answer
    {
        public string Text { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }

    public class Result
    {
        public string UserLogin { get; set; } = null!;
        public string QuizId { get; set; } = null!;
        public string QuizTitle { get; set; } = null!;
        public DateTime Date { get; set; }
        public int Score { get; set; }
        public int QuestionsCount { get; set; }
    }
}
