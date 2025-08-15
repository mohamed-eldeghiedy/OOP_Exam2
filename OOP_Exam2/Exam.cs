using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace OOP_Exam2
{
    public abstract class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();

        public Exam(int time, int numQ)
        {
            TimeOfExam = time;
            NumberOfQuestions = numQ;
        }

        public abstract void ShowExam();
    }

    
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numQ) : base(time, numQ) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n--- Practical Exam ---");
            Stopwatch sw = Stopwatch.StartNew();

            int score = 0;
            for (int i = 0; i < Questions.Count; i++)
            {
                Questions[i].ShowQuestion();
                Console.Write("Your answer: ");
                int userAns = int.Parse(Console.ReadLine());
                if (userAns == Questions[i].RightAnswerId)
                    score += Questions[i].Mark;

                Console.WriteLine($"Correct Answer: {Questions[i].RightAnswerId}\n");
            }

            sw.Stop();
            Console.WriteLine($"Your score: {score}");
            Console.WriteLine($"Time spent: {sw.Elapsed.Minutes}m {sw.Elapsed.Seconds}s");
        }
    }


    public class FinalExam : Exam
    {
        public FinalExam(int time, int numQ) : base(time, numQ) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n--- Final Exam ---");
            Stopwatch sw = Stopwatch.StartNew();

            int score = 0;
            for (int i = 0; i < Questions.Count; i++)
            {
                Questions[i].ShowQuestion();
                Console.Write("Your answer: ");
                int userAns = int.Parse(Console.ReadLine());
                if (userAns == Questions[i].RightAnswerId)
                    score += Questions[i].Mark;
            }

            sw.Stop();
            Console.WriteLine($"Your score: {score}");
            Console.WriteLine($"Time spent: {sw.Elapsed.Minutes}m {sw.Elapsed.Seconds}s");
        }
    }
}
