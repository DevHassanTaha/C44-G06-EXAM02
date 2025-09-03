using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examoop
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("---Final Exam---");
            int totalGrade = 0;

            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine("-------------------");
                totalGrade += q.Mark;
            }

            Console.WriteLine($"Total Grade: {totalGrade}");
        }
    }
}
