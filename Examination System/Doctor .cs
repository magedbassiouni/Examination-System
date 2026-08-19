using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    public class Doctor
    {
        public List<Question> Questions { get; set; }

        public Doctor()
        {
            Questions = new List<Question>();
        }

        public Doctor(List<Question> questions)
        {
            Questions = questions;
        }

        public void DoctorMode()
        {
            Console.Write("Enter number of questions to add: ");
            int numberOfQuestions = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine("\nSelect type:");
                Console.WriteLine("1. True/False");
                Console.WriteLine("2. Choose One");
                Console.WriteLine("3. Multiple Choice");

                int type = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter level (Easy, Medium, Hard): ");
                string level = Console.ReadLine();
                Level questionLevel = Enum.Parse<Level>(level);

                Console.Write("Enter question header: ");
                string header = Console.ReadLine();

                Console.Write("Enter marks: ");
                int marks = Convert.ToInt32(Console.ReadLine());

                Question question = null;

                switch (type)
                {
                    case 1:
                        Console.Write("Enter correct answer (True/False): ");
                        bool correctAnswer = Convert.ToBoolean(Console.ReadLine());

                        question = new TrueFalseQuestion(
                            header,
                            marks,
                            questionLevel,
                            correctAnswer
                        );
                        break;

                    case 2:
                        Console.Write("Enter number of choices: ");
                        int choiceCount = Convert.ToInt32(Console.ReadLine());

                        List<string> choices = new List<string>();

                        for (int j = 0; j < choiceCount; j++)
                        {
                            Console.Write($"Enter choice {j + 1}: ");
                            choices.Add(Console.ReadLine());
                        }

                        Console.Write("Enter correct answer: ");
                        string chooseOneAnswer = Console.ReadLine();

                        question = new ChooseOneQuestion(
                            header,
                            marks,
                            questionLevel,
                            choices,
                            chooseOneAnswer
                        );
                        break;

                    case 3: 
                        Console.Write("Enter number of choices: ");
                        int multipleChoiceCount = Convert.ToInt32(Console.ReadLine());

                        List<string> multipleChoices = new List<string>();

                        for (int j = 0; j < multipleChoiceCount; j++)
                        {
                            Console.Write($"Enter choice {j + 1}: ");
                            multipleChoices.Add(Console.ReadLine());
                        }

                        Console.Write("Enter number of correct answers: ");
                        int correctCount = Convert.ToInt32(Console.ReadLine());

                        List<string> correctAnswers = new List<string>();

                        for (int j = 0; j < correctCount; j++)
                        {
                            Console.Write($"Enter correct answer {j + 1}: ");
                            correctAnswers.Add(Console.ReadLine());
                        }

                        question = new MultipleChoiceQuestion(
                            correctAnswers,
                            multipleChoices,
                            header,
                            marks,
                            questionLevel
                        );
                        break;

                    default:
                        Console.WriteLine("Invalid question type.");
                        i--;
                        continue;
                }

                Questions.Add(question);
            }
        }
    }
}
