using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    public class TrueFalseQuestion : Question
    {
        private bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string header,int marks,Level level,bool correctAnswer) :
            base(header, marks, level)
        {
            CorrectAnswer = correctAnswer;
        }

        public override void Display()
        {
            Console.WriteLine(Header);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False"); 
        }

        public override bool CheckAnswer(string answer)
        {
            bool studentAnswer = bool.Parse(answer);

            if (CorrectAnswer == studentAnswer)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
