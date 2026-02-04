using AutoMapper;
using Demo.BLL.Dtos.Department;
using Demo.BLL.Services.Departments;
using Demo.Pl.ViewModels.Departments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Threading.Tasks;

namespace Demo.Pl.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentServices _departmentServices;
        private readonly ILogger<DepartmentController> _logger;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;

        public DepartmentController(IDepartmentServices departmentServices,
            ILogger<DepartmentController> logger,
            IMapper mapper,
            IWebHostEnvironment environment)
        {
            _departmentServices = departmentServices;
            _logger = logger;
            _mapper = mapper;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //ViewData["Message"] = "Hello View Data";

            //ViewBag.Message = "Hello View Bag";

            var departments = await _departmentServices.GetAllDepartmentAsync();

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentViewModel departmentVM)
        {
            if (!ModelState.IsValid)
                return View(departmentVM);

            try
            {
                var CreatedDepartment = _mapper.Map<DepartmentViewModel , CreatedDepartmentDto>(departmentVM);

                //var CreatedDepartment = new CreatedDepartmentDto()
                //{
                //    Code = departmentVM.Code,
                //    Name = departmentVM.Name,
                //    Description = departmentVM.Description,
                //    CreationDate = departmentVM.CreationDate,
                //};

                var created = await _departmentServices.CreateDepartmentAsync(CreatedDepartment) > 0;



                if (created)
                {

                    TempData["Message"] = "Department is Created Successfuly";

                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    ModelState.AddModelError("", "Something went wrong");
                    return View(departmentVM);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating department");

                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError("", ex.Message);
                }
                else
                {
                    ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                }
                return View("Error", "Department is not Created");

            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var department = await _departmentServices.GetDepartmentByIdAsync(id.Value);

            if (department is null)
                return NotFound();

            return View(department);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var department = await _departmentServices.GetDepartmentByIdAsync(id.Value);

            if (department is null)
                return NotFound();

            var dDepartmentViewModel = _mapper.Map<DepartmentDetailsDto ,DepartmentViewModel>(department);  


            return View(dDepartmentViewModel);



            //return View(new DepartmentViewModel()
            //{
            //    Name = department.Name,
            //    Code = department.Code,
            //    Description = department.Description,
            //    CreationDate = department.CreationDate
            //});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, DepartmentViewModel departmentVM)
        {
            if (!ModelState.IsValid)
                return View(departmentVM);
            try
            {


                //var departmentToUpdate = new UpdatedDepartmentDto()
                //{
                //    Id = id,
                //    Name = departmentVM.Name,
                //    Code = departmentVM.Code,
                //    Description = departmentVM.Description,
                //    CreationDate = departmentVM.CreationDate
                //};

                var departmentToUpdate = _mapper.Map<DepartmentViewModel, UpdatedDepartmentDto>(departmentVM);

                departmentToUpdate.Id = id;

                var Updated = await _departmentServices.UpdatedDepartmentAsync(departmentToUpdate) > 0;

                if (Updated)
                {
                    TempData["Message"] = "Department is Updated Successfuly";


                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Something went wrong");
                

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating department");
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError("", ex.Message);
                }
                else
                {
                    ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                }

            }

            return View(departmentVM);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if(!id.HasValue)
                return BadRequest();

            var department = await _departmentServices.GetDepartmentByIdAsync(id.Value);

            if(department is null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var message = string.Empty;

            try
            {
                var deleted = await _departmentServices.DeleteDepartmentAsync(id);

                if(deleted)
                    return RedirectToAction(nameof(Index));

                message = "Something went wrong";
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error occurred while deleting department");
                message = _environment.IsDevelopment() ? ex.Message : "An unexpected error occurred. Please try again later.";
            }

            ModelState.AddModelError("", message);
            return RedirectToAction(nameof(Index));
        }
    }
}
