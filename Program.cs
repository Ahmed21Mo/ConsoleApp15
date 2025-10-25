using System;
using System.Collections.Generic;

class Question
{
    public string Type { get; set; }
    public string Text { get; set; }
    public string[] Options { get; set; }
    public int[] Correct { get; set; }

    public Question(string type, string text, string[] options, int[] correct)
    {
        Type = type;
        Text = text;
        Options = options;
        Correct = correct;
    }
}

class ExamSystem
{
    List<Question> questions = new List<Question>();

    public void DoctorMode()
    {
        Console.Clear();
        Console.Write("Doctor name: ");
        string name = Console.ReadLine();

        Console.Write("Doctor ID: ");
        string id = Console.ReadLine();

        Console.WriteLine($"\nWelcome Dr. {name} (ID: {id})");
        Console.Write("How many questions? ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nQuestion {i + 1}:");
            Console.WriteLine("1- True/False");
            Console.WriteLine("2- Choose One");
            Console.WriteLine("3- Multiple Choice");
            Console.Write("Type: ");
            string typeChoice = Console.ReadLine();

            string type = typeChoice == "1" ? "True/False" :
                          typeChoice == "2" ? "Choose One" : "Multiple";

            Console.Write("Enter the question: ");
            string text = Console.ReadLine();

            string[] options;
            int[] correct;

            if (type == "True/False")
            {
                options = new string[] { "True", "False" };
                Console.Write("Answer (1=True, 2=False): ");
                correct = new int[] { int.Parse(Console.ReadLine()) };
            }
            else
            {
                options = new string[4];
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Option {j + 1}: ");
                    options[j] = Console.ReadLine();
                }

                if (type == "Choose One")
                {
                    Console.Write("Correct option (1-4): ");
                    correct = new int[] { int.Parse(Console.ReadLine()) };
                }
                else
                {
                    Console.Write("Correct options (example: 1 3): ");
                    string[] input = Console.ReadLine().Split(' ');
                    correct = Array.ConvertAll(input, int.Parse);
                }
            }

            questions.Add(new Question(type, text, options, correct));
        }

        Console.WriteLine("\nQuestions added!");
        Console.ReadKey();
    }

    public void StudentMode()
    {
        Console.Clear();
        Console.Write("Student name: ");
        string name = Console.ReadLine();

        Console.Write("Student ID: ");
        string id = Console.ReadLine();

        if (questions.Count == 0)
        {
            Console.WriteLine("\nNo questions added yet.");
            Console.ReadKey();
            return;
        }

        int score = 0;
        Console.WriteLine($"\nWelcome {name} (ID: {id})");
        Console.WriteLine("\n=== Exam Started ===");

        foreach (var q in questions)
        {
            Console.WriteLine($"\n[{q.Type}] {q.Text}");
            for (int i = 0; i < q.Options.Length; i++)
                Console.WriteLine($"{i + 1}. {q.Options[i]}");

            Console.Write("Your answer: ");
            string[] input = Console.ReadLine().Split(' ');
            int[] ans = Array.ConvertAll(input, int.Parse);

            bool correct = ans.Length == q.Correct.Length;
            foreach (var a in ans)
                if (Array.IndexOf(q.Correct, a) == -1)
                    correct = false;

            if (correct) score++;
        }

        Console.WriteLine($"\nYour score is {score}/{questions.Count}");
        Console.ReadKey();
    }
}

class Program
{
    static void Main()
    {
        ExamSystem exam = new ExamSystem();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== EXAM SYSTEM ===");
            Console.WriteLine("1- Doctor Mode");
            Console.WriteLine("2- Student Mode");
            Console.WriteLine("3- Exit");
            Console.Write("Choose: ");
            string ch = Console.ReadLine();

            if (ch == "1") exam.DoctorMode();
            else if (ch == "2") exam.StudentMode();
            else if (ch == "3") break;
            else
            {
                Console.WriteLine("Wrong choice!");
                Console.ReadKey();
            }
        }
    }
}
