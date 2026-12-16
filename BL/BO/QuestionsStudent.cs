

namespace BL.BO;

public class QuestionsStudent
{
    public int QuestionId { get; set; }
    public int choosenAnswer { get; set; }
    public QuestionsStudent(int qid, int ans)
    {
        this.QuestionId = qid;
        this.choosenAnswer = ans;
    }
    public override string ToString() => this.ToStringProperties();
}
