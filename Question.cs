using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examoop
{
    public abstract class Question : IComparable<Question> 
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int RightAnswerId { get; set; }
        public abstract void ShowQuestion();

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public override string ToString()
        {
            return $"{Header}: {Body} (Marks: {Mark})";
        }

        public int CompareTo(Question? other)
        {
            return this.Mark.CompareTo(other.Mark);
        }
    }
}
