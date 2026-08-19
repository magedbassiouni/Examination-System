using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    public class Student
    {
        public void StudentMode(List<Question> questions)
        {
            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1. Practical");
            Console.WriteLine("2. Final");

            int examType = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Choose Level:");
            Console.WriteLine("1. Easy");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. Hard");

            int levelChoice = Convert.ToInt32(Console.ReadLine());

            Level selectedLevel = (Level)(levelChoice - 1);

            List<Question> selectedQuestions =
                questions.Where(q => q.Level == selectedLevel).ToList();

            if (selectedQuestions.Count == 0)
            {
                Console.WriteLine("No questions found for this level.");
                return;
            }

            if (examType == 1)
            {
                int half = (selectedQuestions.Count + 1) / 2;
                selectedQuestions = selectedQuestions.Take(half).ToList();
            }
            else if (examType != 2)
            {
                Console.WriteLine("Invalid exam type.");
                return;
            }

            int totalMarks = 0;
            int studentMarks = 0;

            foreach (Question question in selectedQuestions)
            {
                Console.WriteLine("\n------------------------");

                question.Display();

                Console.Write("Your Answer: ");
                string answer = Console.ReadLine();

                if (question.CheckAnswer(answer))
                {
                    studentMarks += question.Marks;
                    Console.WriteLine("Correct!");
                }
                else
                {
                    Console.WriteLine("Wrong!");
                }

                totalMarks += question.Marks;
            }

            Console.WriteLine("\n========================");
            Console.WriteLine($"Your Mark: {studentMarks}/{totalMarks}");
            Console.WriteLine("========================");
        }
    }
}
