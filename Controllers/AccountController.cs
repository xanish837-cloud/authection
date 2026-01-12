using capitalshopsMVC.Entity;
using capitalshopsMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_SHOP.Data;

namespace capitalshopsMVC.Controllers
{
    public class AccountController : Controller
    {
        private ShopDbContext _context;
        private UserManager<User> _userManager;
        private SignInManager<User> _signInManager;

        public AccountController(ShopDbContext context, UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterEntity registerEntity)
        {
            if (!ModelState.IsValid) return View(registerEntity);
            User user = new User
            {
                Email = registerEntity.Email,
                UserName = registerEntity.UserName,
                FullName = registerEntity.FullName
            };

            var result = await _userManager.CreateAsync(user, registerEntity.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(registerEntity);
            }
            await _signInManager.SignInAsync(user, true);
            return RedirectToAction("Index", "Home");

        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginEntity loginEntity) {

            User existUser = await _userManager.FindByEmailAsync(loginEntity.Email);

            if (existUser == null) return View(loginEntity);

            var result = await _signInManager.PasswordSignInAsync(existUser, loginEntity.Password,true,true);

            if (!result.Succeeded) {
                return View(loginEntity);
            }

            return RedirectToAction("index", "home");
        }


        public async Task<IActionResult> Logout() {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
