using Demo.DAL.Entities;
using Demo.DAL.Entities.Employees;
using Demo.DAL.Peresistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires._Genaric
{
    public class GenaricRepository<T> : IGenaricRepository<T> where T :ModelBase
    {
        protected readonly ApplicationDbContext _dbContext;

        public GenaricRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<T>> GetAllAsync(bool WithAsNoTracking = true)
        {
            if (WithAsNoTracking)
                return await _dbContext.Set<T>().AsNoTracking().ToListAsync();

            return await _dbContext.Set<T>().ToListAsync();
        }

        public async Task<T?> GetAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public IQueryable<T> GetIQueryable()
        {
            return _dbContext.Set<T>();
        }

        public IEnumerable<T> GetIEnumrable()
        {
            return _dbContext.Set<T>();
        }

        public void Add(T entity) => _dbContext.Set<T>().Add(entity);
        

        public void Update(T entity) =>
            _dbContext.Set<T>().Update(entity);
        

        public void Delete(T entity)
        {
           entity.IsDeleted = true;
            _dbContext.Set<T>().Update(entity);
        }

        
    }
}
