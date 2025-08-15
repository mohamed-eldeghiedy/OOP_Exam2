using System;
using System.Collections.Generic;
using System.Diagnostics;


namespace OOP_Exam2
{
    class Program
    {
        static void Main()
        {
            Console.Write("Please enter the type of exam (1 for practical, 2 for final): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Please enter time of exam (30-180 min): ");
            int time = int.Parse(Console.ReadLine());

            Console.Write("Please enter number of questions: ");
            int numQuestions = int.Parse(Console.ReadLine());

            Exam exam;
            if (examType == 1)
                exam = new PracticalExam(time, numQuestions);
            else
                exam = new FinalExam(time, numQuestions);

            for (int i = 0; i < numQuestions; i++)
            {
                int QuestionType;

                if (examType == 1) 
                {
                    QuestionType = 1;
                    Console.WriteLine("Practical Exam allows only MCQ questions.");
                }
                else
                {
                    Console.Write("Enter type of question (1 for MCQ, 2 for True/False): ");
                    QuestionType = int.Parse(Console.ReadLine());
                }

                Console.Write("Please enter Question body: ");
                string body = Console.ReadLine();

                Console.Write("Please enter question mark: ");
                int mark = int.Parse(Console.ReadLine());

                if (QuestionType == 1) 
                {
                    MCQQuestion mcq = new MCQQuestion(body, mark);
                    mcq.AnswerList = new Answer[3];
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write($"Please enter choice {j + 1}: ");
                        mcq.AnswerList[j] = new Answer(j + 1, Console.ReadLine());
                    }
                    Console.Write("Please enter the right answer ID: ");
                    mcq.RightAnswerId = int.Parse(Console.ReadLine());
                    exam.Questions.Add(mcq);
                }
                else 
                {
                    TrueFalseQuestion tfq = new TrueFalseQuestion(body, mark);
                    tfq.AnswerList = new Answer[]
                    {
                    new Answer(1, "True"),
                    new Answer(2, "False")
                    };
                    Console.Write("Please enter the right answer ID (1 for True, 2 for False): ");
                    tfq.RightAnswerId = int.Parse(Console.ReadLine());
                    exam.Questions.Add(tfq);
                }

                if (i < numQuestions - 1)
                {
                    Console.Write("Do you want to add another question? (y/n): ");
                    if (Console.ReadLine().ToLower() != "y")
                        break;
                }
            }

            Console.Write("Do you want to start exam? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                exam.ShowExam();
            }
        }

    }
}
