using ExaminationSyetem.Doctor;
using ExaminationSyetem.Student;
using System;
using System.Collections.Immutable;
using System.Security.Cryptography.X509Certificates;
using System.Text.Unicode;

namespace ExaminationSyetem
{
    internal class Program
    {
        static string GetQuestion()
        {
            Console.WriteLine("Enter the type of Question if choices[0],writen[1],true or false[2]");
            Console.Write(">> ");
            int type_ = Convert.ToInt32(Console.ReadLine());
            string Question = string.Empty;
            Console.WriteLine("Enter Question ?");
            Console.Write(">> ");
            if (type_ == 0)
            {
                int count = 2;
                while (count > 0)
                {
                    if (count == 1)
                        Console.Write("Enter the choices \"format like A-choce1 B-choce1 C-choce1 D-choce1\": ");
                    Question += Console.ReadLine();
                    count--;
                }
                return Question;
            }
            else if (type_ == 1)
            {
                Question = Console.ReadLine() ?? string.Empty;
                return Question;

            }
            else
            {
                Question = Console.ReadLine() ?? string.Empty;
                Console.WriteLine($"if the Question is  true or false Answer should be T(true) or F(false) ");
                return Question;
            }

        }
        static void Main(string[] args)
        {
            //Determine whether the individual is a student, a doctor, or something else
            Exampreparation n = new Exampreparation();
            while (true)
            {
                Console.WriteLine($"Please enter [0] if you are a student, or enter [1] if you are a doctor");
                Console.WriteLine("if you want Exit Enter [2]");
                Console.Write(">> ");
                byte choice = Convert.ToByte(Console.ReadLine());
                if (choice == 1)
                {
                    Console.WriteLine("How many Question you want Add");
                    Console.Write(">> ");
                    int count = Convert.ToInt32(Console.ReadLine());
                    while (count >= 1)
                    {
                        Console.Write("Enter the ID of Question>> ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        string Question = GetQuestion();
                        Console.WriteLine("Enter the Answer of Question");
                        Console.Write(">> ");
                        string Answer = Console.ReadLine() ?? string.Empty;
                        Console.WriteLine("Enter the Question Level");
                        Console.Write(">> ");
                        string questLevel = Console.ReadLine() ?? string.Empty;
                        Console.WriteLine("Enter the Mark of Question");
                        Console.Write(">> ");
                        int mark = Convert.ToInt32(Console.ReadLine());
                        QuestionBank newQuestion = new QuestionBank(id, Question, questLevel, mark, Answer);
                        n.SetQuestion(newQuestion);
                        count--;
                    }

                }
                else if (choice == 0)
                {
                    Console.WriteLine("if you Ready Enter Start The Exam");
                    Console.Write(" start ");
                    Console.ReadKey();
                    Console.Write("Enter you Name>> ");
                    string name = Console.ReadLine() ?? string.Empty;
                    Console.Write("Enter the Id>> ");
                    string id = Console.ReadLine() ?? string.Empty;
                    Exam newExam = new Exam(id, name);
                    newExam.StartExam(n.GetQuestion());
                    //Console.WriteLine(newExam);
                }
                else if (choice == 2)
                    break;
            }
            //while (true)
            //{
            //    QuestionBank p;
            //    Exampreparation B = new Exampreparation();
            //    Console.WriteLine("Enter q if you want insert Question");
            //    Console.WriteLine("Enter p if you want print all question");
            //    Console.WriteLine("enter any thining if you want quit");
            //    string choices = "";
            //    Console.Write(">> ");
            //    choices = Console.ReadLine()??string.Empty;
            //    if (choices == "q")
            //    {
            //        var question = GetLine();
            //        //Console.WriteLine(question);
            //        p = new QuestionBank(1, question, "easy", 2, "programer");
            //        B.SetQuestion(p);
            //    }
            //    else if (choices == "p")
            //        B.Print();
            //    else
            //        break;
            //}



            //string path = @"D:\Exam\";
            ////path = Path.Combine(@"Exam\");
            //Directory.CreateDirectory(path);
            //File.CreateText(path+".txt");
            ////using (StreamWriter sw = new StreamWriter(path)) { 

            ////}
            //Console.WriteLine("Hello, World!");
            //StreamReader read_ = new StreamReader(@"D:\\test.txt");
            //var n=read_.ReadToEnd().Split("=").ToList();
            //var m=n.ToList();
            //Console.WriteLine("=------------------------------------------=");
            //m.ForEach(x => Console.WriteLine(x));
            //Console.WriteLine("=------------------------------------------=");
            //Console.WriteLine(n.Capacity);
            //for (int i = 0; i < 3; i++) {
            //    int random = Random.Shared.Next(0, n.Count-i);
            //    Console.WriteLine(n[random]);
            //    //using (File.Create(@"D:\\new folder\\Question1.txt"))
            //    //{ }
            //    using(StreamWriter Question1 = new StreamWriter(@"D:\new folder\Question1.txt", true))
            //   a {
            //        Question1.WriteLine(n[random]);
            //    }
            //    n.RemoveAt(random);
            //}
            ////Directory.CreateDirectory(@"D:\\new folder ");
            ////var file_name = Directory.GetFiles(@"D:\\new folder ");
            ////Console.WriteLine( new FileInfo(file_name[0]).Name);
            //Console.WriteLine("=---------------------------------=");
            ////foreach(string item in file_name)
            ////    Console.Write(item +" ");
            Console.ReadKey();
        }
    }
}

