using System.ComponentModel.DataAnnotations;

namespace Demo.Pl.ViewModels.Departments
{
    public class DepartmentViewModel
    {
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Code is required !!")]
        public string Code { get; set; } = null!;
        public string? Description { get; set; }

        [Display(Name = "Date Of Creation")]
        public DateOnly CreationDate { get; set; }
    }
}
