using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Demo.Pl.ViewModels.Identity
{
    public class RegisterViewModel
    {
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        [Display(Name = "Secound Name")]
        public string SecoundName { get; set; } = null!;

        public string UserName { get; set; } = null!;

        [EmailAddress]
        public string Email { get; set; } = null!;

        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name ="Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmedPassword { get; set; } = null!;

        public bool IsAgree { get; set; }
    }
}
