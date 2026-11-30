using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO;

public record Question(int IdQuestion, Enum? SubQuestion, string QuestionContent, int IsRightId)
{
  public  int IdQuestion;
    public Enum? SubQuestion;
    public string QuestionContent;
    public int IsRightId;

   

    public Question():this(0,null,"", 0)
    {

    }
}
