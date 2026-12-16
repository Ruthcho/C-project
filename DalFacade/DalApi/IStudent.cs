using DO;

namespace DalApi
{
    public interface IStudent:ICrud<Student>
    {
        public int GetCode(int StudentId, int TestId)
        {
            return 1;

        }
    }
}
