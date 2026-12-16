

namespace DO;

public record Test(Enum subj, DateTime date, int sumq)//ישות מבחן
{
    

  
    public Test():this(null,DateTime.Now, 0)
    {

    }
}
