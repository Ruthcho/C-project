
namespace BL.BO;

public class Question
{
    public int IdQuestion{get; set; }
    public Enum? SubQuestion { get; set; }
    public string QuestionContent { get; set; }
    public int IsRightId{ get; set; }
    public List<BO.Answer> AnswersList { get; set; }

    public Question(Enum subj, string content, int isRight, List<BO.Answer> answersList)
    {
        this.SubQuestion = subj;
        this.QuestionContent = content;
        this.IsRightId = isRight;
        AnswersList = answersList;
    }
    public override string ToString() => this.ToStringProperties();

}
