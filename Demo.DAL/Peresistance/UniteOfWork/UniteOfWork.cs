using Demo.DAL.Peresistance.Data;
using Demo.DAL.Peresistance.Repostires.Departments;
using Demo.DAL.Peresistance.Repostires.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.UniteOfWork
{
    public class UniteOfWork : IUniteOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public IEmployeeRepository EmployeeRepository =>
                 new EmployeeRepository(_dbContext);
           
        public IDepartmentRepository DepartmentRepository => new DepartmentRepository(_dbContext);

        public UniteOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }


        public async ValueTask DisposeAsync()
        {
           await _dbContext.DisposeAsync();
        }
    }
}
