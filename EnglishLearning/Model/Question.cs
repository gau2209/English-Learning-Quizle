using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishLearning.Model
{
    public class Question
    {
        public int Id { get; set; }

        public string Content { get; set; }

        public string AnswerA { get; set; }

        public string AnswerB { get; set; }

        public string AnswerC { get; set; }

        public string AnswerD { get; set; }

        public string CorrectAnswer { get; set; }

        public DateTime CreatedDate { get; set; }
    }

    public class QuestionDTO
    {

        public string Content { get; set; }

        public string AnswerA { get; set; }

        public string AnswerB { get; set; }

        public string AnswerC { get; set; }

        public string AnswerD { get; set; }

        public string CorrectAnswer { get; set; }

        public DateTime CreatedDate { get; set; }
        public QuestionDTO ()
        { }
        public QuestionDTO (Question question)
        {
            Content = question.Content;
            AnswerA = question.AnswerA;
            AnswerB = question.AnswerB;
            AnswerC = question.AnswerC;
            AnswerD = question.AnswerD;
            CorrectAnswer = question.CorrectAnswer;
            CreatedDate = question.CreatedDate;
        }
    }
}
