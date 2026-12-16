

namespace DO;

public record Answer(int AnswerId, int QuestionId, string AnswerContent)
{
   
    public Answer() : this(0, 0, "") { }
}
