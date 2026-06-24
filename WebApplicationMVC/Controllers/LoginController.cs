using Application.Common.Model;
using Application.Common.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly IInsuredApiService _apiService;

        public LoginController(IInsuredApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _apiService.ValidLoginAsync(model.Username , model.Password);

            if (response.Success)
            {
                return RedirectToAction("Index", "Insured");
            }

            TempData["Error"] = response.Message;
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Logout()
        {
            return RedirectToAction("Index", "Login");
        }

    }
}
