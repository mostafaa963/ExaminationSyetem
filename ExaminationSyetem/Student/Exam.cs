using ExaminationSyetem.Doctor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ExaminationSyetem.Student
{
    internal class Exam
    {
        public Exam(string iD, string nameStudent)
        {
            ID = iD;
            NameStudent = nameStudent;

        }

        // Question Exam  Must be Constant
        const int  Number_Question= 3;
        public string ID { get; set; } = null!;
        public string NameStudent { get; set; } = null!;
        int ExamScore { get; set; }

        public void StartExam(List<QuestionBank> listQuestion)
        {
            if (!(listQuestion.Count == 0))
            {
                Console.WriteLine($"Time: {DateTime.Now}");
                Console.WriteLine($"Name: {NameStudent}");
                int count = Number_Question;
                while (count >= 1)
                {
                    //int max_ = listQuestion.Count;
                    int random =  Random.Shared.Next(0, listQuestion.Count);
                    Print($"{listQuestion[random].Question}\n");
                    Console.Write(">> ");
                    string Answer = Console.ReadLine() ?? string.Empty;
                    if (Answer == listQuestion[random].QuestionAnswer)
                        ExamScore += listQuestion[random].QuestionMarke;
                    else
                    {
                        Console.WriteLine("wrong Answer ");
                        Console.WriteLine($"Answer is:{listQuestion[random].QuestionAnswer}");
                    }
                    //to save Exam 
                    string path = @"D:\Exam\QuestionExam.txt";
                    if (!File.Exists(@"D:\Exam\QuestionExam.txt"))
                        using (File.CreateText(path)) { }
                    //using (){} to selif close file 
                    using(StreamWriter Examsave=new StreamWriter(path,true))
                    {
                        Examsave.WriteLine(listQuestion[random].Question);
                        Examsave.WriteLine(listQuestion[random].QuestionAnswer);
                        Examsave.WriteLine($"your Answer is {Answer} ");
                    }
                    listQuestion.RemoveAt(random);
                    count--;
                }
                Console.WriteLine(this);
            }
            else
            {
                Console.WriteLine("the Exam is not Avalibler Right Now ");
            }

        }
        public override string  ToString() {
            return $"Name: {NameStudent},Score is: {ExamScore}";
        }
        void Print(string massage)
        {
            foreach (var char_ in massage)
            {
                Console.Write(char_);
                Task.WaitAll(Task.Delay(60));
            }
        }
    }
}
