using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examoop
{
    public class MCQ : Question
    {
        public MCQ(string header, string body, int mark, Answer[] answers, int rightAnswerId) : base(header, body, mark)
        {
            AnswerList = answers;
            RightAnswerId = rightAnswerId;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in AnswerList)
                Console.WriteLine($"{ans.AnswerId}. {ans.AnswerText}");
        }
    }
}
