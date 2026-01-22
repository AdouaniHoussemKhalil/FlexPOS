using FlexPOS.Core.Entites;
using FlexPOS.Data.Database;
using FlexPOS.Data.Repos.Interfaces;
using SQLite;
using System.Linq.Expressions;

namespace FlexPOS.Data.Repos.SQLite
{
    public abstract class Repo<T> : IRepo<T> where T : class, IEntity, new()
    {
        protected readonly SQLiteConnection _sQLiteConnection;
        public Repo(AppDatabase appDatabase)
        {
            _sQLiteConnection = appDatabase.Connection;
        }
        public void Add(T entity)
        {
            _sQLiteConnection.Insert(entity);
        }


        public T? GetFirstOrDefault(Func<T, bool> predicate)
        {
            return _sQLiteConnection.Table<T>().FirstOrDefault(predicate);
        }

        public IEnumerable<T> GetAll()
        {
            return _sQLiteConnection.Table<T>().ToList();
        }

        public void Update(T entity)
        {
            _sQLiteConnection.Update(entity);
        }

        public void Delete(T entity)
        {
           _sQLiteConnection.Delete(entity);
        }

        public IEnumerable<T> Filter(Func<T, bool> predicate)
        {
            return _sQLiteConnection.Table<T>().Where(predicate).ToList();
        }
    }
}
