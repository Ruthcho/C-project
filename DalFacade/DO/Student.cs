using System;

public record Student(int code, int id, string name, int testId, int mark)
{
	public int code;
	public int Id;
	public string? name;
    public int testId;
	public int mark;
	
		

	public Student(): this(0,0,"",0,0)
	{
	}
}
