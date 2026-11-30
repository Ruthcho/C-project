using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BO
{
   public class Answer
    {
        public int AnswerId;
        public int QuestionId;
        public string AnswerContent;
        public bool CorrectAns;

        public Answer(int Qid, string content)
        {
            this.QuestionId = Qid;
            this.AnswerContent = content;
        }

        
       
    }
}
