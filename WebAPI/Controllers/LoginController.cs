using Application.Common.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api")]

    public class LoginController : ControllerBase
    {
        private readonly ILoginService _service;

        public LoginController(ILoginService service)
        {
            _service = service;
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var response = await _service.ValidateUserAsync(username, password);
            return Ok(response);
        }
    }
}
