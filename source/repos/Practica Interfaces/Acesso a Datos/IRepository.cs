using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acesso_a_Datos
{
    public interface IRepository <T>
    {
        void Save(T entity);

        void Update(T entity);

        void Delete(int id);

        T Search(int id);

        List<T> GetAll();


    }
}
