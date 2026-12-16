

using BL.BlApi;
using BL.BO;

namespace BL.BlImplementation;

internal class TestImplementation:ITest
{
     private DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(Test item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public Test? Read(int id)
    {
        throw new NotImplementedException();
    }

    public Test? Read(Func<Test, bool> filter)
    {
        throw new NotImplementedException();
    }

    public List<Test?> ReadAll(Func<Test, bool>? filter = null)
    {
        throw new NotImplementedException();
    }

    public void Update(Test item)
    {
        throw new NotImplementedException();
    }
}
