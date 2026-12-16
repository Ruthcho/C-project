
namespace DO;

public record Question(int IdQuestion, Enum? SubQuestion, string QuestionContent, int IsRightId)
{
    

    public Question():this(0,null,"", 0)
    {

    }
}
