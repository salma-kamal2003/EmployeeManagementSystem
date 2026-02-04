using Demo.DAL.Entities.Employees;
using Demo.DAL.Peresistance.Data;
using Demo.DAL.Peresistance.Repostires._Genaric;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires.Employees
{
    public class EmployeeRepository : GenaricRepository<Employee>, IEmployeeRepository
    {
        
        public EmployeeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

    }
}
