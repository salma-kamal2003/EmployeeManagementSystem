using Demo.BLL.Commons.Services.EmailSettings;
using Demo.DAL.Entities.Identity;
using Demo.Pl.ViewModels.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.Pl.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSettings _emailSettings;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
            IEmailSettings emailSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSettings = emailSettings;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var User = await _userManager.FindByEmailAsync(registerViewModel.UserName);

            if (User is { })
            {
                ModelState.AddModelError(nameof(registerViewModel.UserName), "User is already exist");

                return View(registerViewModel);
            }

            User = new ApplicationUser()
            {
                FirstName = registerViewModel.FirstName,
                LastName = registerViewModel.SecoundName,
                UserName = registerViewModel.UserName,
                Email = registerViewModel.Email,
                IsAgree = registerViewModel.IsAgree
            };

            var result = await _userManager.CreateAsync(User, registerViewModel.Password);

            if (result.Succeeded)
                return RedirectToAction("LogIn");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(registerViewModel);

        }


        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogIn(LogInViewModel logInViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var User = await _userManager.FindByEmailAsync(logInViewModel.Email);

            if (User is { })
            {

                var flag = await _userManager.CheckPasswordAsync(User, logInViewModel.Password);

                if (flag)
                {
                    var result = await _signInManager.PasswordSignInAsync(User, logInViewModel.Password, logInViewModel.RememberMe, false);

                    if (result.IsNotAllowed)
                        ModelState.AddModelError(string.Empty, "You are not allowed to log in");

                    if (result.IsLockedOut)
                        ModelState.AddModelError(string.Empty, "Your account is locked out");

                    if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                }


            }

            ModelState.AddModelError(string.Empty, "Invalid Login Attempt");

            return View(logInViewModel);


        }


        [HttpGet]
        public async new Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("LogIn");
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendResetPasswordUrl(ForgetPasswordViewModel forgetPasswordViewModel)
        {



            if (ModelState.IsValid)
            {
                var User = await _userManager.FindByEmailAsync(forgetPasswordViewModel.Email);
                if (User is not null)
                {
                    var token = _userManager.GeneratePasswordResetTokenAsync(User);

                    // https://localhost:7153/Account/Login?ReturnUrl=%2F

                    var resetPassword = Url.Action("ResetPassword", "Account", new { email = forgetPasswordViewModel.Email, token = token }, Request.Scheme);

                    var email = new Email()
                    {
                        To = forgetPasswordViewModel.Email,
                        Subject = "Reset Password",
                        Body = resetPassword ?? string.Empty
                    };

                    _emailSettings.SendEmail(email);

                    return RedirectToAction(nameof(CheckYourInboxl));
                }

                ModelState.AddModelError(string.Empty, "Invalid Email Address");
            }
            return View(forgetPasswordViewModel);
        }

        public IActionResult CheckYourInboxl()
        {
            return View();

        }

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var email = TempData["email"]as string;
                var token = TempData["token"]as string;

                var User = await _userManager.FindByEmailAsync(email!);

                if (User is not null)
                {

                    var result = await _userManager.ResetPasswordAsync(User, token , resetPasswordViewModel.Password);

                    if (result.Succeeded)
                        return RedirectToAction(nameof(LogIn));

                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                }

            }

            ModelState.AddModelError(string.Empty, "Invalid Email Address");

            return View(resetPasswordViewModel);
        }
    }
}
