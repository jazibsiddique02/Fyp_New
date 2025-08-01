using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll(Expression<Func<T,bool>>? filter=null,string? includeProperties = null);
        T Get(Expression<Func<T,bool>>? filter=null,string? includeProperties = null);  // Get using first or default method. example: _db.Categories.FirstOrDefault(x => x.id == id)
        void Add(T Entity);
        void Remove(T Entity);

        // Update method is not used here because logic of update for different models might be different from one another.


    }
}
