using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Examination_System
{
    public class MultipleChoiceQuestion : Question
    
    {
        private List <string> CorrectAnswers{ get; set; }
        public List<string> Choices;

        public MultipleChoiceQuestion(List <string> correctAnswers, List<string> choices, string header, int marks, Level level)
            : base(header, marks, level)
        {
            CorrectAnswers = correctAnswers;
            Choices = choices;
        }
        public override void Display()
        {
            Console.WriteLine(Header);

            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            }
        }

        public override bool CheckAnswer(string answer)
        {
            List<string> studentAnswers = answer.Split(',').ToList();

            if (studentAnswers.Count != CorrectAnswers.Count)
            {
                return false;
            }

            foreach (string studentAnswer in studentAnswers)
            {
                if (!CorrectAnswers.Contains(studentAnswer))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
