using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem1
{
    public class QuestionBank
    {
        public List<Question> Questions { get; set; }

        public QuestionBank()
        {
            Questions = new List<Question>();
        }

        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }

        public int TotalMarks()
        {
            return Questions.Sum(q => q.Marks);
        }
    }
}
