using Demo.BLL.Commons.Services.Attachments;
using Demo.BLL.Dtos.Employee;
using Demo.DAL.Entities.Employees;
using Demo.DAL.Peresistance.Repostires.Employees;
using Demo.DAL.Peresistance.UniteOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Employees
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly IUniteOfWork _unitofWork;
        private readonly IAttachmentServices _attachmentServices;

        public EmployeeServices(IUniteOfWork unitofWork, IAttachmentServices attachmentServices)
        {
            _unitofWork = unitofWork;
            _attachmentServices = attachmentServices;
        }


        public async Task<int> CreatedEmployeeAsync(CreatedEmploteeDto employeeDto)
        {
            var employee = new Employee()
            {
                Name = employeeDto.Name,
                Age = employeeDto.Age,
                Address = employeeDto.Address,
                Salary = employeeDto.Salary,
                IsActive = employeeDto.IsActive,
                PhoneNumber = employeeDto.PhoneNumber,
                Email = employeeDto.Email,
                HiringDate = employeeDto.HiringDate,
                Gender = employeeDto.Gender,
                EmployeeType = employeeDto.EmployeeType,
                DepartmentId = employeeDto.DepartmentId,
                CreatedBy = 1,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow,
            };


            if (employeeDto.Image is not null)
                employee.Image = await _attachmentServices.UploadAsync(employeeDto.Image, "images");

            _unitofWork.EmployeeRepository.Add(employee);
            return await _unitofWork.CompleteAsync();
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {

            var employeeRepo =  _unitofWork.EmployeeRepository;
            var employee = await employeeRepo.GetAsync(id);

            if (employee is { })
                employeeRepo.Delete(employee);

            return await _unitofWork.CompleteAsync() > 0;

        }

        public async Task<IEnumerable<EmployeeDto>> GetEmployeeAsync(string search)
        {
            var employees = await
                _unitofWork.EmployeeRepository
                .GetIQueryable()
                .Where(e => !e.IsDeleted && (string.IsNullOrEmpty(search) || e.Name.ToLower().Contains(search.ToLower())))
                .Include(E => E.Department)
                .Select(employee => new EmployeeDto
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Salary = employee.Salary,
                    IsActive = employee.IsActive,
                    Age = employee.Age,
                    Email = employee.Email,
                    Gender =
                    employee.Gender.ToString(),
                    EmployeeType = employee.EmployeeType.ToString(),
                    Department = employee.Department.Name,
                    Image = employee.Image,
                }).ToListAsync();


            return employees;
        }

        public async Task<EmployeeDetailsDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _unitofWork.EmployeeRepository
                                      .GetAsync(id);

            if (employee is { })
                return new EmployeeDetailsDto()
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Age = employee.Age,
                    Address = employee.Address,
                    Salary = employee.Salary,
                    IsActive = employee.IsActive,
                    PhoneNumber = employee.PhoneNumber,
                    Email = employee.Email,
                    HiringDate = employee.HiringDate,
                    Gender = employee.Gender,
                    EmployeeType = employee.EmployeeType,
                    Department = employee.Department?.Name ?? "",
                    Image = employee.Image,
                };

            return  null;
        }

        public async Task<int> UpdateEmployeeAsync(UpdatedEmployeeDto employeeDto)
        {
            var employee = new Employee()
            {
                Id = employeeDto.Id,
                Name = employeeDto.Name,
                Age = employeeDto.Age,
                Address = employeeDto.Address,
                Salary = employeeDto.Salary,
                IsActive = employeeDto.IsActive,
                PhoneNumber = employeeDto.PhoneNumber,
                Email = employeeDto.Email,
                HiringDate = employeeDto.HiringDate,
                Gender = employeeDto.Gender,
                EmployeeType = employeeDto.EmployeeType,
                DepartmentId = employeeDto.DepartmentId,
                CreatedBy = 1,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow,
            };

            _unitofWork.EmployeeRepository.Update(employee);
            return await _unitofWork.CompleteAsync();
        }
    }
}
