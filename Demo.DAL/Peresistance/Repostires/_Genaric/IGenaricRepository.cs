using Demo.DAL.Entities;
using Demo.DAL.Entities.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires._Genaric
{
    public interface IGenaricRepository <T> where T : ModelBase
    {
        Task<T?> GetAsync(int id);

        Task< IEnumerable<T>> GetAllAsync(bool WithAsNoTracking = true);

        IQueryable<T> GetIQueryable();

        IEnumerable<T> GetIEnumrable();

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity); 
    }
}
