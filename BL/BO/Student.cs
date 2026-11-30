using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BL.BO
{
    public class Student
    {
        public int Id;
        public string? name;
        public int testId;
        public int mark;
        public List<DO.Questionsstudent> questionsstudents;
        public Student(int id, string name, int testId, int mark, List<DO.Questionsstudent> questionsstudents)
        {
            this.Id = id;
            this.name = name;
            this.testId = testId;
            this.mark = mark;
            this.questionsstudents = questionsstudents;
        }


        
    }

}
