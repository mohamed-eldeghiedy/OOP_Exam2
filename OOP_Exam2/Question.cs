using System;
using System.Collections.Generic;


namespace OOP_Exam2
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int RightAnswerId { get; set; }

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public abstract void ShowQuestion();

        public object Clone()
        {
            Question copy = (Question)this.MemberwiseClone();
            copy.AnswerList = (Answer[])AnswerList.Clone();
            return copy;
        }

        public int CompareTo(Question other) => Mark.CompareTo(other.Mark);

        public override string ToString()
        {
            return $"{Header}\n{Body} (Mark: {Mark})";
        }
    }

    public class MCQQuestion : Question
    {
        public MCQQuestion(string body, int mark)
            : base("MCQ Question", body, mark) { }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in AnswerList)
                Console.WriteLine(ans);
        }
    }

   
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, int mark)
            : base("True/False Question", body, mark) { }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("1. True\n2. False");
        }
    }
}
