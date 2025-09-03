using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examoop
{
    public class TrueOrFalse : Question
    {
        public TrueOrFalse(string header, string body, int mark,int rightAnswerI) : base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1,"True"),
                new Answer(2,"False")
            };
            RightAnswerId = rightAnswerI;

        }
        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var anser in AnswerList)
                Console.WriteLine($"{anser.AnswerId}. {anser.AnswerText}");
        }
    }
}
