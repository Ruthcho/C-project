



using BL.BlApi;
using BL.BO;

namespace BL.BlImplementation;

internal class StudentImplementation:IStudent
{
     private DalApi.IDal _dal = DalApi.Factory.Get;

    public void CheckTest(Student student)
    {
        throw new NotImplementedException();
    }

    public int Create(Student item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public List<Test> GetTestForStudent(int id)
    {
        throw new NotImplementedException();
    }

    public Student? Read(int id)
    {
        throw new NotImplementedException();
    }

    public Student? Read(Func<Student, bool> filter)
    {
        throw new NotImplementedException();
    }

    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        throw new NotImplementedException();
    }

    public List<Question> StartTest(Student student)
    {
        throw new NotImplementedException();
    }

    public void Update(Student item)
    {
        throw new NotImplementedException();
    }
}
