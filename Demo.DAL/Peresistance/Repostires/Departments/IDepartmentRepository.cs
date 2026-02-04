using Demo.DAL.Entities.Departments;
using Demo.DAL.Peresistance.Repostires._Genaric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires.Departments
{
    public interface IDepartmentRepository : IGenaricRepository<Department>
    {
        
    }
}
