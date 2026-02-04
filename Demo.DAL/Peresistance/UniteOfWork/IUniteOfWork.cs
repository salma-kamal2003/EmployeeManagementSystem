using Demo.DAL.Peresistance.Repostires.Departments;
using Demo.DAL.Peresistance.Repostires.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.UniteOfWork
{
    public interface IUniteOfWork : IAsyncDisposable
    {
        public IEmployeeRepository EmployeeRepository { get; }

        public IDepartmentRepository DepartmentRepository  { get; }

        Task<int> CompleteAsync();
    }
}
