

using BL.BlApi;
using System.Linq;
using static BL.BO.Tools;


namespace BL.BlImplementation;

internal class QuestionImplementation:IQuestion
{
   private DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.Question item)
    {
        try {
            item.AnswersList.Single(a => a.CorrectAns);
        }
        catch {
        
        }
        int Qid = _dal.Question.Create(item.ConvertToDOQuestion()),Aid;
        foreach (var item1 in item.AnswersList)
        {
            Aid = _dal.Answer.Create(item1.ConvertToDOAnswer());
            if (item1.CorrectAns)

                item.IsRightId=Aid;

        }
        _dal.Question.Update(item.ConvertToDOQuestion());
        return Qid;
           
  
    }

    public void Delete(int id)
    {
        List<BO.Answer> answer = Read(id).AnswersList;
        foreach (var item in answer)
        {
            _dal.Answer.Delete(item.AnswerId);
        }
       _dal.Question.Delete(id);
    }

    public BO.Question? Read(int id)
    {
       BO.Question q = _dal.Question.Read(id).ConvertToBOQuestion(); 
      List<DO.Answer> l=_dal.Answer.ReadAll(a=>a.AnswerId==id).ToList();
        q.AnswersList = (List<BO.Answer>)l.Select(a=>a.ConvertToBOAnswer());
        return q;

    }

    public BO.Question? Read(Func<DO.Question, bool> filter)
    {
       BO.Question question = _dal.Question.Read(filter).ConvertToBOQuestion();
        question.AnswersList = (List<BO.Answer>)_dal.Answer.ReadAll(a=>a.QuestionId == question.IdQuestion).Select(item=>item.ConvertToBOAnswer());
        return question;
    }

   

    public List<BO.Question?> ReadAll(Func<DO.Question, bool>? filter = null)
    {
        List<BO.Question?> questions=_dal.Question.ReadAll(filter).
            Select(q=>q.ConvertToBOQuestion()).ToList();
        foreach (BO.Question item in questions)
        {
          item.AnswersList = (List<BO.Answer>)_dal.Answer.ReadAll(a => a.QuestionId == item.IdQuestion).Select(item => item.ConvertToBOAnswer());
        }
        return questions;
    }

   

    public void Update(BO.Question item)
    {
        _dal.Question.Update(item.ConvertToDOQuestion());
       List<DO.Answer> l= item.AnswersList.Select(a=>a.ConvertToDOAnswer()).ToList();
        foreach (var item1 in l)
        {
            _dal.Answer.Update(item1);
        }
    }
}

