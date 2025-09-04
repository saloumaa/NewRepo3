using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem1
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public string Difficulty { get; set; }
        protected Question(string header, string body, int marks, string difficulty)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Difficulty = difficulty;
        }

        public abstract string DisplayQuestion();
        public abstract bool CheckAnswer(string answer);
    }
    public class TrueFalse : Question
    {
        public bool CorrectAnswer { get; set; }
        public TrueFalse(bool correctAnswer, string header, string body, int marks, string difficulty) : base(header, body, marks, difficulty)
        {
            CorrectAnswer = correctAnswer;
        }
        public override string DisplayQuestion() => $"(True/False) {Body}\n";

        public override bool CheckAnswer(string answer)
        {
            bool studentAnswer = answer.ToLower() == "true";
            return studentAnswer == CorrectAnswer;
        }
    }
    public class ChooseOne : Question
    {
        public List<string> Options { get; set; }
        public int CorrectOptionIndex { get; set; }
        public ChooseOne(List<string> options, int correctOptionIndex, string header, string body, int marks, string difficulty) : base(header, body, marks, difficulty)
        {
            Options = options;
            CorrectOptionIndex = correctOptionIndex;
        }
        public override string DisplayQuestion()
        {
            string text = $"(Choose One: ) {Body}\n";
            for (int i = 0; i < Options.Count; i++)
                text += $"{i + 1}. {Options[i]}\n";
            return text;
        }
        public override bool CheckAnswer(string answer)
        {
            if (int.TryParse(answer, out int chosenIndex))
            {
                return chosenIndex - 1 == CorrectOptionIndex;
            }
            return false;
        }
    }
    public class MultipleChoice : Question
    {
        public List<string> multiOptions { get; set; }
        public List<int> CorrectOptionIndices { get; set; }

        public MultipleChoice(List<string> options, List<int> correctIndices, string header, string body, int marks, string difficulty) : base(header, body, marks, difficulty)
        {
            multiOptions = options;
            CorrectOptionIndices = correctIndices;
        }
        public override string DisplayQuestion()
        {
            string text = $"(Multiple Choice (space separated) : ) {Body}\n";
            for (int i = 0; i < multiOptions.Count; i++)
                text += $"{i + 1}. {multiOptions[i]}\n";
            return text;
        }
        public override bool CheckAnswer(string answer)
        {
            try
            {
                var userAnswers = answer.Split(' ')
                                      .Select(a => int.Parse(a.Trim()) - 1)
                                      .OrderBy(a => a)
                                      .ToList();

                var correctAnswers = CorrectOptionIndices.OrderBy(a => a).ToList();

                return userAnswers.SequenceEqual(correctAnswers);
            }
            catch
            {
                return false;
            }
        }
    }

}
