using System;
using System.Collections.Generic;


namespace OOP_Exam2
{
    public class Answer : ICloneable
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public object Clone() => new Answer(AnswerId, AnswerText);

        public override string ToString() => $"{AnswerId}. {AnswerText}";
    }
}
