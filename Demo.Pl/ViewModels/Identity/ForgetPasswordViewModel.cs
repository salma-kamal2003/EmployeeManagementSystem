using System.ComponentModel.DataAnnotations;

namespace Demo.Pl.ViewModels.Identity
{
    public class ForgetPasswordViewModel
    {
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
