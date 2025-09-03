using Examoop;
using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose exam type:");
        Console.WriteLine("1. Final Exam");
        Console.WriteLine("2. Practical Exam");
        Console.Write("Enter choice (1 or 2): ");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
        {
            Console.WriteLine("Invalid choice! Please enter 1 for Final Exam or 2 for Practical Exam.");
            Console.Write("Enter choice: ");
        }

        Console.Write("Enter subject name: ");
        string? subjectName = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(subjectName))
        {
            Console.WriteLine("Subject name cannot be empty. Please enter a valid subject name.");
            Console.Write("Enter subject name: ");
            subjectName = Console.ReadLine();
        }

        Console.Write("Enter exam time in minutes: ");
        int examTimeMinutes;
        while (!int.TryParse(Console.ReadLine(), out examTimeMinutes) || examTimeMinutes <= 0)
        {
            Console.WriteLine("Invalid time. Please enter a positive integer for exam time.");
            Console.Write("Enter exam time in minutes: ");
        }

        Console.Write("Enter number of questions: ");
        int numQuestions;
        while (!int.TryParse(Console.ReadLine(), out numQuestions) || numQuestions <= 0)
        {
            Console.WriteLine("Invalid number. Please enter a positive integer for number of questions.");
            Console.Write("Enter number of questions: ");
        }
        Console.Clear();
        Subject subject = new Subject(1, subjectName);
        

        int totalMarks = 0;
        List<int> userAnswers = new List<int>();
        List<Question> questionsList;

        if (choice == 1)
        {
            FinalExam finalExam = new FinalExam(examTimeMinutes, numQuestions);
            for (int i = 0; i < numQuestions; i++)
            {
                Console.Write($"Header for question {i + 1}: ");
                string header = Console.ReadLine()!;
                Console.Write($"Body for question {i + 1}: ");
                string body = Console.ReadLine()!;
                Console.Write($"Marks for question {i + 1}: ");
                int mark;
                while (!int.TryParse(Console.ReadLine(), out mark) || mark <= 0)
                {
                    Console.WriteLine("Invalid marks. Please enter a positive integer for marks.");
                }

                Console.Write("Question type (1: MCQ, 2: True/False): ");
                int qType;
                while (!int.TryParse(Console.ReadLine(), out qType) || (qType != 1 && qType != 2))
                {
                    Console.WriteLine("Invalid type! Please enter 1 for MCQ or 2 for True/False.");
                    Console.Write("Question type (1: MCQ, 2: True/False): ");
                }

                if (qType == 1)
                {
                    Console.Write("Enter number of answers: ");
                    int numAnswers = int.Parse(Console.ReadLine()!);
                    Answer[] answers = new Answer[numAnswers];
                    for (int j = 0; j < numAnswers; j++)
                    {
                        Console.Write($"Answer {j + 1}: ");
                        answers[j] = new Answer(j + 1, Console.ReadLine()!);
                    }
                    Console.Write("Correct answer id: ");
                    int rightId = int.Parse(Console.ReadLine()!);
                    finalExam.Questions.Add(new MCQ(header, body, mark, answers, rightId));
                }
                else
                {
                    Console.Write("Correct answer id (1: True, 2: False): ");
                    int rightId = int.Parse(Console.ReadLine()!);
                    finalExam.Questions.Add(new TrueOrFalse(header, body, mark, rightId));
                }
                Console.Clear();
            }

            subject.CreateExam(finalExam);
            questionsList = finalExam.Questions;
        }
        else
        {
            Practical practicalExam = new Practical(examTimeMinutes, numQuestions);
            for (int i = 0; i < numQuestions; i++)
            {
                Console.Write($"Header for question {i + 1}: ");
                string header = Console.ReadLine()!;
                Console.Write($"Body for question {i + 1}: ");
                string body = Console.ReadLine()!;
                Console.Write($"Marks for question {i + 1}: ");
                int mark;
                while (!int.TryParse(Console.ReadLine(), out  mark) || mark <= 0)
                {
                    Console.WriteLine("Invalid marks. Please enter a positive integer for marks.");
                }

                Console.Write("Enter number of answers (MCQ only): ");
                int numAnswers = int.Parse(Console.ReadLine()!);
                Answer[] answers = new Answer[numAnswers];
                for (int j = 0; j < numAnswers; j++)
                {
                    Console.Write($"Answer {j + 1}: ");
                    answers[j] = new Answer(j + 1, Console.ReadLine()!);
                }
                Console.Write("Correct answer id: ");
                int rightId = int.Parse(Console.ReadLine()!);
                practicalExam.Questions.Add(new MCQ(header, body, mark, answers, rightId));
            }

            subject.CreateExam(practicalExam);
            questionsList = practicalExam.Questions;
        }

        Console.Clear();
        questionsList.Sort();
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < questionsList.Count; i++)
        {
            var q = questionsList[i];
            Console.WriteLine($"Question {i + 1}: {q.Body}");
            if (q is MCQ mcq)
            {
                foreach (var ans in mcq.AnswerList)
                {
                    Console.WriteLine($"{ans.AnswerId} => {ans.AnswerText}");
                }
            }
            else if (q is TrueOrFalse)
            {
                Console.WriteLine("1 => True");
                Console.WriteLine("2 => False");
            }

            Console.Write("Your Answer: ");
            int userAns = int.Parse(Console.ReadLine()!);
            userAnswers.Add(userAns);

            if (userAns == q.RightAnswerId) totalMarks += q.Mark;
            Console.WriteLine("-------------------");
        }

        stopwatch.Stop();
        Console.Clear();

        questionsList.Sort();
        for (int i = 0; i < questionsList.Count; i++)
        {
            var q = questionsList[i];
            Console.WriteLine($"Question {i + 1}: {q.Body}    Mark( {q.Mark} )");
            Console.WriteLine($"Your Answer => {userAnswers[i]}");
            Console.WriteLine($"Correct Answer => {q.RightAnswerId}");
            Console.WriteLine("-------------------");
        }

        Console.WriteLine($"Your Grade is {totalMarks} from {questionsList.Sum(q => q.Mark)}");
        Console.WriteLine($"Time = {stopwatch.Elapsed}");
        Console.WriteLine($"Time limit: {examTimeMinutes} minutes");
        Console.WriteLine("Thank you");
    }
}


