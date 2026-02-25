using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model;
using WebApplication1.Services.Interface;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public ValuesController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginModel model)
        {
            // Validate user (Example only)
            if (model.Username == "admin" && model.Password == "123")
            {
                var token = _jwtService.GenerateToken("1", model.Username, "Admin");

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized();
        }
    }
}
