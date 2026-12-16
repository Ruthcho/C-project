

namespace BL.BO;


public class Test //ישות מבחן
{
    public int TestId { get; set; } //מזהה מבחן
    public Enum SubjTest { get; set; } //נושא המבחן
    public DateTime TestDate { get; set; } //תאריך המבחן
    public int SumQuestions { get; set; } //מספר השאלות

    public Test(Enum subj, DateTime date, int sumq)
    {
        this.SubjTest = subj;
        this.TestDate = date;
        this.SumQuestions = sumq;
    }
    public override string ToString() => this.ToStringProperties();

}
