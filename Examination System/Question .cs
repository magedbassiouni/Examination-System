using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    public abstract class Question
    {
        protected Question(string header, int marks, Level level)
        {
            Header = header;
            Marks = marks;
            Level = level;
        }

        public string Header { get; set; }
        public int Marks { get; set; }
        public Level Level { get; set; }

      

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);

    }
}
