namespace DO;

public record Student(int code, int id, string name, int testId, int mark)
{
	
		

	public Student(): this(0,0,"",0,0)
	{
	}
}
