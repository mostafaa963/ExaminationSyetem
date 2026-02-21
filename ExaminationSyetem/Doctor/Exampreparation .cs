using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSyetem.Doctor
{
    internal class Exampreparation
    {
        public int ID { get; set; }
        List<QuestionBank> questionBanks;
        public Exampreparation()
        {
            questionBanks = [];
        }
        public void SetQuestion(QuestionBank obj) {
            if (obj is QuestionBank question_) {
                bool Exist = questionBanks.Exists(q=>q.Question==obj.Question);
                if (!Exist)
                {
                    questionBanks.Add(question_);
                    string path = @"D:\Exam";
                    Directory.CreateDirectory(path);
                    if(!File.Exists(@"D:\Exam\Question.txt"))
                        using (File.CreateText(path + @"\Question.txt")) { }
                    //Console.WriteLine(path);
                    path =@"D:\Exam\Question.txt";
                    Console.Write("save in ");
                    Console.WriteLine(path);
                    using (StreamWriter question = new StreamWriter(path, true))
                    {
                        question.WriteLine(question_.Question);
                    }
                    //string path = Directory.GetCurrentDirectory();
                    //Directory.CreateDirectory(Directory.GetCurrentDirectory());
                }
                else
                    Console.WriteLine("Question is Exist already...");
            }
        }
        public List<QuestionBank> GetQuestion() => questionBanks;


        //public void Print()
        //{
        //    questionBanks.ForEach(q => Console.WriteLine(q.Question));
        //}
    }
}
