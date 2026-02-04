using Demo.DAL.Entities.Departments;
using Demo.DAL.Peresistance.Data;
using Demo.DAL.Peresistance.Repostires._Genaric;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Repostires.Departments
{
    public class DepartmentRepository : GenaricRepository<Department> , IDepartmentRepository
    {
        
        public DepartmentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {

        }

        
    }
}
