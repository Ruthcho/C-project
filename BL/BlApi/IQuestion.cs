using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BlApi
{
   public interface IQuestion
    {
        int Create(BO.Question item); //Creates new entity object in DAL
        BO.Question? Read(int id); //Reads entity object by its ID 
        List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null); // stage 2
        void Update(BO.Question item); //Updates entity object
        void Delete(int id);
        BO.Question? Read(Func<BO.Question, bool> filter); // stage 2
    }
}
