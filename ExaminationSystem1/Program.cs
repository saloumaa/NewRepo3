namespace ExaminationSystem1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Doctor! Question entry will begin now.");
            Console.WriteLine("How many questions do you want to add ?");
            int numberOfQuestions = Convert.ToInt32(Console.ReadLine());
            QuestionBank myBank = new QuestionBank();
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"\nEnter question number {i + 1}:");
                Console.WriteLine("Choose the question type:");
                Console.WriteLine("1. True/False");
                Console.WriteLine("2. ChooseOne choice");
                Console.WriteLine("3. Multiple choice");
                Console.Write("Your choice: ");
                int Choice = Convert.ToInt32(Console.ReadLine());
                Console.Write("Question Text: ");
                string body = Console.ReadLine();
                Console.Write("Question Score: ");
                int marks = Convert.ToInt32(Console.ReadLine());
                Console.Write("Question type(Easy / Hard) : ");
                string Difficulty = Console.ReadLine();
                Question question = default;
                string header;
                switch (Choice)
                {
                    case 1:
                        header = "True/False Question";
                        Console.Write("Enter the correct answer (true / false): ");
                        bool correctAnswer = bool.Parse(Console.ReadLine());
                        question = new TrueFalse(correctAnswer, header, body, marks, Difficulty);
                        break;
                    case 2:
                        header = "(Choose One question)";
                        Console.Write("How many choices do you want to add? ");
                        int numberOfChoices = Convert.ToInt32(Console.ReadLine());
                        List<string> options = new List<string>();
                        for (int j = 0; j < numberOfChoices; j++)
                        {
                            Console.Write($"Choice {j + 1}: ");
                            options.Add(Console.ReadLine());
                        }
                        Console.Write("Correct answer number: ");
                        int correctOptionIndex = Convert.ToInt32(Console.ReadLine()) - 1;
                        question = new ChooseOne(options, correctOptionIndex, header, body, marks, Difficulty);
                        break;
                   
                    case 3:
                        header = "(Multiple Choice question)";
                        Console.Write("How many choices do you want to add? ");
                        int numberOfChoicesMulti = Convert.ToInt32(Console.ReadLine());
                        List<string> multiOptions = new List<string>();
                        for (int x = 0; x < numberOfChoicesMulti; x++)
                        {
                            Console.Write($"Choice {x + 1}: ");
                            multiOptions.Add(Console.ReadLine());
                        }
                        Console.WriteLine("Correct answer numbers (space separated):");
                        string[] correctIndices = Console.ReadLine().Split(' ');
                        List<int> correctAnswers = correctIndices
                                                    .Select(int.Parse)
                                                    .Select(x => x - 1)
                                                    .ToList();
                        question = new MultipleChoice(multiOptions, correctAnswers, header, body, marks, Difficulty);
                        break;
                }
                if (question != null)
                {
                    myBank.AddQuestion(question);
                    Console.WriteLine("The question has been added successfully");
                }
            }
            Console.WriteLine("\nAll questions entered successfully!");
            Console.WriteLine("The exam will start now...\n");

            Exam exam = new Exam(myBank);
            exam.StartExam();
        }
    }
}

