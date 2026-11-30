using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BO
{
    public class Question
    {
        public int IdQuestion;
        public Enum? SubQuestion;
        public string QuestionContent;
        public int IsRightId;
        public List<DO.Answer> AnswersList;

        public Question(Enum subj, string content, int isRight, List<DO.Answer> answersList)
        {
            this.SubQuestion = subj;
            this.QuestionContent = content;
            this.IsRightId = isRight;
            AnswersList = answersList;
        }

       
    }

}
