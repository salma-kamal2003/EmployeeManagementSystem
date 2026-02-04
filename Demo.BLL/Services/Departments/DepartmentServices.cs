using Demo.BLL.Dtos.Department;
using Demo.DAL.Entities.Departments;
using Demo.DAL.Peresistance.Repostires.Departments;
using Demo.DAL.Peresistance.UniteOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Departments
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly IUniteOfWork _unitofWork;

        public DepartmentServices(IUniteOfWork unitofWork)
        {
            _unitofWork = unitofWork;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentAsync()
        {
            var departments = await _unitofWork.DepartmentRepository
                .GetIQueryable()
                .Where(department => !department.IsDeleted)
                .Select(department => new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                CreationDate = department.CreationDate
            }).AsNoTracking().ToListAsync();
            return  departments;
        }

        public async Task<DepartmentDetailsDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await _unitofWork.DepartmentRepository.GetAsync(id);

            if (department is { })
                return new DepartmentDetailsDto()
                {
                    Id = department.Id,
                    Code = department.Code,
                    Name = department.Name,
                    Description = department.Description,
                    CreationDate = department.CreationDate,
                    CreatedBy = department.CreatedBy,
                    CreatedOn = department.CreatedOn,
                    LastModifiedBy = department.LastModifiedBy,
                    LastModifiedOn = department.LastModifiedOn
                };
            return null;
        }

        public async Task<int> CreateDepartmentAsync(CreatedDepartmentDto departmentDto)
        {
            var department = new Department()
            {
                Code = departmentDto.Code,
                Name = departmentDto.Name,
                Description = departmentDto.Description,
                CreationDate = departmentDto.CreationDate,
                CreatedBy = 1,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow
                
            };
            _unitofWork.DepartmentRepository.Add(department);

            return await _unitofWork.CompleteAsync();
        }
        
        public async Task<int> UpdatedDepartmentAsync(UpdatedDepartmentDto departmentDto)
        {
            var department = new Department()
            {
                Id = departmentDto.Id,
                Code = departmentDto.Code,
                Name = departmentDto.Name,
                Description = departmentDto.Description,
                CreationDate = departmentDto.CreationDate,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow
            };
            _unitofWork.DepartmentRepository.Update(department);
            return await _unitofWork.CompleteAsync();
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var DepartmentRepo = _unitofWork.DepartmentRepository;
            var department = await DepartmentRepo.GetAsync(id);

            if (department is { })
                DepartmentRepo.Delete(department) ;

            return await _unitofWork.CompleteAsync() > 0 ;
        }

    }
}
