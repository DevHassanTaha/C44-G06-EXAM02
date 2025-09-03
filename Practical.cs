using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examoop
{
    public class Practical : Exam
    {
        public Practical(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("---Practical Exam---");
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine($"Correct Answer: {q.RightAnswerId}");
                Console.WriteLine("-------------------");
            }
        }
        
    }
}
