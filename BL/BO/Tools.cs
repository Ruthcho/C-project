

namespace BL.BO;

internal static class Tools
{
    public static string ToStringProperties<T>(this T obj)
    {
        if (obj == null)
            return "null";

        string result = $"{obj.GetType().Name}\n";
        var properties = obj.GetType().GetProperties();

        foreach (var property in properties)
        {
            try
            {
                var value = property.GetValue(obj);
                var displayValue = value == null ? "null" : value.ToString();
                result += $"  {property.Name}: {displayValue}\n";
            }
            catch
            {
                result += $"  {property.Name}: [error reading value]\n";
            }
        }

        return result;
    }
    public static BO.Question ConvertToBOQuestion(this DO.Question doQuestion)
    {

        return new BO.Question(doQuestion.SubQuestion,
            doQuestion.QuestionContent,
            doQuestion.IsRightId, null);
    }
    public static DO.Question ConvertToDOQuestion(this BO.Question boQuestion)
    {
        return new DO.Question(boQuestion.IdQuestion,
            boQuestion.SubQuestion,
            boQuestion.QuestionContent,
            boQuestion.IsRightId);
    }
    public static DO.Answer ConvertToDOAnswer(this BO.Answer boAnswer)
    {
        return new DO.Answer(boAnswer.AnswerId, 0, boAnswer.AnswerContent);
    }

    public static BO.Answer ConvertToBOAnswer(this DO.Answer doAnswer)
    {
        return new BO.Answer(doAnswer.QuestionId,
            doAnswer.AnswerId, 
            doAnswer.AnswerContent);
    }
    public static BO.QuestionsStudent ConvertToBOQuesStudent(DO.Questionsstudent doQuestion)
    {
        return new BO.QuestionsStudent(doQuestion.questionId, doQuestion.choosenAnswer);
    }
    public static DO.Questionsstudent ConvertToDOQuesStudent(BO.QuestionsStudent boQuestion)
    {
        return new DO.Questionsstudent(0, 0, boQuestion.QuestionId, boQuestion.choosenAnswer, 0);
    }
    public static BO.Student ConvertToBOStudent(DO.Student doStudent)
    {
        return new BO.Student(doStudent.id, doStudent.name, doStudent.testId, doStudent.mark, null);
    }
    public static DO.Student ConvertToDOStudent(BO.Student boStudent)
    {
        return new DO.Student(0, boStudent.Id, boStudent.name, boStudent.testId, boStudent.mark);
    }
    public static BO.Test ConvertToBOTest(DO.Test doTest)
    {
        return new BO.Test(doTest.subj, doTest.date, doTest.sumq);
    }
    public static DO.Test ConvertToDOTest(BO.Test boTest)
    {
        return new DO.Test(boTest.SubjTest,boTest.TestDate,boTest.SumQuestions);
    }
    }