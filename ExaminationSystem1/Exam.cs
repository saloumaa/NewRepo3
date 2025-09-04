using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem1
{
    class Exam
    {
        public QuestionBank QuestionBank { get; set; }
        public int StudentScore { get; private set; }

        public Exam(QuestionBank questionBank)
        {
            QuestionBank = questionBank;
            StudentScore = 0;
        }
        public void StartExam()
        {
            Console.WriteLine("=== Exam Start ===");

            foreach (var question in QuestionBank.Questions)
            {
                Console.WriteLine(question.DisplayQuestion());
                Console.Write("Answer: ");
                var answer = Console.ReadLine();

                if (question.CheckAnswer(answer))
                {
                    StudentScore += question.Marks;
                    Console.WriteLine("✓ Correct answer\n");
                }
                else
                {
                    Console.WriteLine("✗ Wrong answer\n");
                }
            }
            Console.WriteLine($"Final Score: {StudentScore}/{QuestionBank.TotalMarks()}");
            Console.WriteLine("=== Exam End ===");
        }
    }
}