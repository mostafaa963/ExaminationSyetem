using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSyetem.Doctor
{
    internal class QuestionBank
    {
        public int ID { get; set; }
        public QuestionBank(int id, string question, string questionLevel, int questionMarke, string questionAnswer)
        {
            ID = id;
            Question = question;
            QuestionLevel = questionLevel;
            QuestionMarke = questionMarke;
            QuestionAnswer = questionAnswer;
        }

        public string Question { get; set; } = string.Empty;
        public string QuestionLevel { get; set; } = null!;
        public int QuestionMarke { get; set; }
        public string QuestionAnswer { get; set; } = null!;
        //public TypeQuestion QuestionType { get; set; }


    }

}
