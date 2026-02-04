using Demo.BLL.Dtos.Department;
using Demo.BLL.Dtos.Employee;
using Demo.DAL.Entities.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Employees
{
    public interface IEmployeeServices
    {
        Task<IEnumerable<EmployeeDto>> GetEmployeeAsync(string search);

        Task<EmployeeDetailsDto?> GetEmployeeByIdAsync(int id);

        Task<int> CreatedEmployeeAsync(CreatedEmploteeDto employeeDto);

        Task<int> UpdateEmployeeAsync(UpdatedEmployeeDto employeeDto);

        Task<bool> DeleteEmployeeAsync(int id);


    }
}
