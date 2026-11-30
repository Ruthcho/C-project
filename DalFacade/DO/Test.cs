using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO;

public record Test(Enum subj, DateTime date, int sumq)//ישות מבחן
{
    public int TestId; //מזהה מבחן
    public Enum SubjTest; //נושא המבחן
    public DateTime TestDate; //תאריך המבחן
    public int SumQuestions; //מספר השאלות

  
    public Test():this(null,DateTime.Now, 0)
    {

    }
}
