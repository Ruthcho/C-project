using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BlApi
{
    public interface ITest
    {
        int Create(BO.Test item); //Creates new entity object in DAL
        BO.Test? Read(int id); //Reads entity object by its ID 
        List<BO.Test?> ReadAll(Func<BO.Test, bool>? filter = null); // stage 2
        void Update(BO.Test item); //Updates entity object
        void Delete(int id);
        BO.Test? Read(Func<BO.Test, bool> filter); // stage 2
    }
}
