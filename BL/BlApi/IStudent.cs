using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BlApi
{
    public interface IStudent
    {
        int Create(BO.Student item); //Creates new entity object in DAL
        BO.Student? Read(int id); //Reads entity object by its ID 
        List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null); // stage 2
        void Update(BO.Student item); //Updates entity object
        void Delete(int id);
        BO.Student? Read(Func<BO.Student, bool> filter); // stage 2

        List<BO.Test> GetTestForStudent(int )
    }
}
