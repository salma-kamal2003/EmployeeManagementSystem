using Demo.BLL.Commons.Services.Attachments; // تأكدي من صحة النيم-سبيس لخدمة الملفات
using Demo.BLL.Dtos.Department;
using Demo.BLL.Dtos.Employee;
using Demo.BLL.Services.Departments;
using Demo.BLL.Services.Employees;
using Demo.DAL.Entities.Employees;
using Demo.Pl.ViewModels.Departments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.Pl.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeServices;
        private readonly ILogger<EmployeeController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly IAttachmentServices _attachmentServices; // تم الإضافة

        public EmployeeController(
            IEmployeeServices employeeServices,
            ILogger<EmployeeController> logger,
            IWebHostEnvironment environment,
            IAttachmentServices attachmentServices) // تم الإضافة هنا
        {
            _employeeServices = employeeServices;
            _logger = logger;
            _environment = environment;
            _attachmentServices = attachmentServices; // تم الإضافة هنا
        }

        [HttpGet]
        public async Task<IActionResult> Index(string search)
        {
            var employee = await _employeeServices.GetEmployeeAsync(search);
            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatedEmploteeDto employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            try
            {
                // إذا كان الموظف الجديد له صورة، نرفعها أولاً
                if (employee.Image is not null)
                {
                    employee.ImageName = await _attachmentServices.UploadAsync(employee.Image, "images");
                }

                var result = await _employeeServices.CreatedEmployeeAsync(employee);

                if (result > 0)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Something went wrong");
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating employee");
                ModelState.AddModelError("", _environment.IsDevelopment() ? ex.Message : "An error occurred.");
                return View(employee);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var employee = await _employeeServices.GetEmployeeByIdAsync(id.Value);

            if (employee is null)
                return NotFound();

            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var employee = await _employeeServices.GetEmployeeByIdAsync(id.Value);

            if (employee is null)
                return NotFound();

            // تصحيح: يجب تمرير الـ Id واسم الصورة القديم
            return View(new UpdatedEmployeeDto()
            {
                Id = employee.Id, // مهم جداً
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                HiringDate = employee.HiringDate,
                Gender = employee.Gender,
                EmployeeType = employee.EmployeeType,
                //DepartmentId = employee.DepartmentId,
                ImageName = employee.Image // لنقل اسم الصورة الحالية للـ Hidden Input
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatedEmployeeDto employeetVM)
        {
            if (id != employeetVM.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(employeetVM);

            try
            {
                // إذا قام المستخدم برفع ملف صورة جديد
                if (employeetVM.Image is not null)
                {
                    // نرفع الصورة الجديدة ونحدث اسم الملف في الـ DTO
                    employeetVM.ImageName = await _attachmentServices.UploadAsync(employeetVM.Image, "images");
                }
                // ملاحظة: لو مرفعش صورة، الـ ImageName هتيجي بقيمتها القديمة من الـ hidden input

                var Updated = await _employeeServices.UpdateEmployeeAsync(employeetVM) > 0;

                if (Updated)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Something went wrong");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating employee");
                ModelState.AddModelError("", _environment.IsDevelopment() ? ex.Message : "An unexpected error occurred.");
            }

            return View(employeetVM);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var employee = await _employeeServices.GetEmployeeByIdAsync(id.Value);

            if (employee is null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var deleted = await _employeeServices.DeleteEmployeeAsync(id);

                if (deleted)
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting employee");
            }

            return RedirectToAction(nameof(Index));
        }
    }
}