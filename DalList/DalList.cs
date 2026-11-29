using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal;

internal sealed class DalList:IDal
{
    private DalList()
    {
            
    }
    private static readonly DalList instance = new DalList();
    public static DalList Instance { get { return instance; } }





   public IStudent Student => new StudentImplementation();
    
    public ITest Test => new TestImplementation();
    public IQuestion Question => new QuestionImplementation();
    public IQuestionsstudent Questionsstudent => new QuestiosstudentImplementation();
    public IAnswer Answer => new AnswerImplementation();
}
