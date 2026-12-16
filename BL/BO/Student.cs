


namespace BL.BO;

public class Student
{
    public int Id { get; set; }
    public string? name{get; set; }
    public int testId { get; set; }
    public int mark { get; set; }
    public List<DO.Questionsstudent> questionsstudents;
    public Student(int id, string name, int testId, int mark, List<DO.Questionsstudent> questionsstudents)
    {
        this.Id = id;
        this.name = name;
        this.testId = testId;
        this.mark = mark;
        this.questionsstudents = questionsstudents;
    }

    public override string ToString() => this.ToStringProperties();

}
