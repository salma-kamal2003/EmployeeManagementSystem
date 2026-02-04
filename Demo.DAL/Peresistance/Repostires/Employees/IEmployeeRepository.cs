using Demo.DAL.Entities.Employees;
using Demo.DAL.Peresistance.Repostires._Genaric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires.Employees
{
    public interface IEmployeeRepository : IGenaricRepository<Employee>
    {
       
    }
}
