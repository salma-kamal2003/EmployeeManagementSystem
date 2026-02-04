using Demo.BLL.Dtos.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Departments
{
    public interface IDepartmentServices
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentAsync();
        Task< DepartmentDetailsDto? >GetDepartmentByIdAsync(int id);

        Task<int> CreateDepartmentAsync(CreatedDepartmentDto departmentDto);

        Task<int> UpdatedDepartmentAsync(UpdatedDepartmentDto departmentDto);

        Task<bool> DeleteDepartmentAsync(int id);
    }
}
