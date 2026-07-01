using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishLearning.Model
{
    public class UserAnswer
    {
        public Question Question { get; set; }

        public string SelectedAnswer { get; set; }

        public bool IsCorrect
        {
            get
            {
                return Question != null && SelectedAnswer == Question.CorrectAnswer;
            }
        }
    }
}
