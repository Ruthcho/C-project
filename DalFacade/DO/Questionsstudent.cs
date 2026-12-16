using System;
using DO;
 namespace DO;
public record Questionsstudent(int studentId, int testId, int questionId, int choosenAnswer, int QuestudentId)
{


	public Questionsstudent():this(0,0,0,0,0) { }
}
