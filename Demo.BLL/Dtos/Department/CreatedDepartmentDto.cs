using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Dtos.Department
{
    public class CreatedDepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        [Required(ErrorMessage ="Code is required")]
        public string Code { get; set; } = null!;
        public string? Description { get; set; }

        [Display(Name = "Date Of Creation")]
        public DateOnly CreationDate { get; set; }
    }
}
