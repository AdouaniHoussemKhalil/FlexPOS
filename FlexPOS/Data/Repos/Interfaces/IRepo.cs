using FlexPOS.Core.Entites;
using System.Linq.Expressions;

namespace FlexPOS.Data.Repos.Interfaces
{
    public interface IRepo<T> where T: class, IEntity, new()
    {
        void Add(T entity);
        T? GetFirstOrDefault(Func<T, bool> predicate);
        IEnumerable<T> GetAll();
        IEnumerable<T> Filter(Func<T, bool> predicate);
        void Update(T entity);
        void Delete(T entity);

    }
}
