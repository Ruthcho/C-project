

namespace BL.BO;

public class Answer
{
    public int AnswerId { get; set; }
    public int QuestionId{ get; set; }
    public string AnswerContent{ get; set; }
    public bool CorrectAns{ get; set; }

    public Answer(int Qid,  int AId, string content)
    {

        this.QuestionId = Qid;
        this.AnswerContent = content;
        this.AnswerId = AId;

    }

    public override string ToString() => this.ToStringProperties();



}
